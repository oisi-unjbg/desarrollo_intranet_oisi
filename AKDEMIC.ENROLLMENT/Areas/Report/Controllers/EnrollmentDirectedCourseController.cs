using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.EnrollmentDirectedCourseViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Model;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles = 
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.VICERRECTOR)]
    [Area("Report")]
    [Route("reporte/matricula-curso-dirigido")]
    public class EnrollmentDirectedCourseController : BaseController
    {
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly ITermService _termService;
        private readonly ICareerService _careerService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IConfigurationService _configurationService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public EnrollmentDirectedCourseController(IDataTablesService dataTablesService,
            IViewRenderService viewRenderService,
            IConverter dinkConverter,
            IWebHostEnvironment hostingEnvironment,
            ITermService termService,
            ICareerService careerService,
            IStudentSectionService studentSectionService,
            IConfigurationService configurationService,
            IOptions<CloudStorageCredentials> storageCredentials) : base(dataTablesService)
        {
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _hostingEnvironment = hostingEnvironment;
            _termService = termService;
            _careerService = careerService;
            _studentSectionService = studentSectionService;
            _configurationService = configurationService;
            _storageCredentials = storageCredentials;
        }
        /// <summary>
        /// Vista inicial del reporte de cursos dirigidos con alumnos matriculados
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de cursos dirigidos con la cantidad de matriculados indicando un plan de estudios
        /// </summary>
        /// <param name="curriculums">Planes de estudio a filtrar</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Vista parcial con las lista de cursos dirigidos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetEnrollmentDirectedCourse(string curriculums, Guid termId, Guid careerId)
        {
            var selectedCurriculums = JsonConvert.DeserializeObject<List<Guid>>(curriculums);
            var listnewModel = new List<EnrollmentDirectedCourseDataViewModel>();
            foreach (var item in selectedCurriculums)
            {
                var newModel = await GetEnrollmentDirectedCourseData(item, termId, careerId);
                listnewModel.Add(newModel);
            }

            listnewModel = listnewModel.OrderBy(x => x.Curriculum).ToList();

            return PartialView("/Areas/Report/Views/EnrollmentDirectedCourse/Partials/_EnrollmentDirectedCourseTable.cshtml", listnewModel);
        }
        /// <summary>
        /// Método privado para obtener la información de los cursos por plan de estudios
        /// </summary>
        /// <param name="curriculums">Planes de estudio</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Objeto con la información de los cursos por plan</returns>
        private async Task<EnrollmentDirectedCourseDataViewModel> GetEnrollmentDirectedCourseData(Guid curriculums, Guid termId, Guid careerId)
        {
            //var test = _studentSectionService.
            var result = await _studentSectionService.GetEnrollmentDirectedCourseData(termId, careerId, curriculums);

            var students = result.StudentEnrollmentDirectedCourse
                            .Select(x => new DirectedCourseDataViewModel
                            {
                                AcademicYear = x.AcademicYear,
                                CourseCode = x.CourseCode,
                                CourseName = x.CourseName,
                                StudentDirectedCount = x.StudentDirectedCount
                            }).ToList();


            students = students.OrderBy(x => x.AcademicYear).ThenBy(x => x.CourseCode).ThenBy(x => x.CourseName).ToList();

            var newModel = new EnrollmentDirectedCourseDataViewModel
            {
                StudentEnrollmentDirectedCourse = students,
                Curriculum = result.CurriculumCode
            };
            return newModel;
        }
        /// <summary>
        /// Genera el reporte de cursos dirigidos matriculados por planes de estudio en formato PDF
        /// </summary>
        /// <param name="curriculums">Planes de estudio a filtrar</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("get/pdf")]
        public async Task<IActionResult> GetEnrollmentDirectedCoursePDF(string curriculums, Guid termId, Guid careerId)
        {
            var selectedCurriculums = JsonConvert.DeserializeObject<List<Guid>>(curriculums);
            var details = new List<EnrollmentDirectedCourseDataViewModel>();
            foreach (var item in selectedCurriculums)
            {
                var data = await GetEnrollmentDirectedCourseData(item, termId, careerId);
                details.Add(data);
            }

            var auxterm = await _termService.Get(termId);
            var career = (await _careerService.GetCareerFacultyById(careerId)).FirstOrDefault();

            var detailsOrd = details.OrderBy(x => x.Curriculum).ToList();

            var model = new EnrollmentDirectedCourseDataReportViewModel
            {
                Details = detailsOrd,
                Term = auxterm.Name,
                Faculty = career.Faculty.Name,
                Career = career.Name
            };

            var logoConfiguration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_LOGO_PATH);
            if (!string.IsNullOrEmpty(logoConfiguration))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION, logoConfiguration);

                    var extension = Path.GetExtension(logoConfiguration);
                    extension = extension.Replace(".", "");
                    model.Logo = $"data:image/{extension};base64,{Convert.ToBase64String(mem.ToArray())}";
                }
            }
            else
                model.Logo = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            model.SubheaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUBHEADER_TEXT);
            model.HeaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_HEADER_TEXT);
            model.SuperiorText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUPERIOR_TEXT);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE Dirigidos por Curso"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/EnrollmentDirectedCourse/Partials/EnrollmentDirectedCoursePDF.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = {
                        FontName = "Arial",
                        FontSize = 9,
                        Line = false,
                        Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                        Center = "",
                        Right = "Pag: [page]/[toPage]"
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }
    }
}
