using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.AcademicProgramViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Model;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.VICERRECTOR)]
    [Area("Report")]
    [Route("reporte/programa-academico")]
    public class AcademicProgramController : BaseController
    {
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly ITermService _termService;
        private readonly AkdemicContext _context;
        private readonly IConfigurationService _configurationService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public AcademicProgramController(
            UserManager<ApplicationUser> userManager, AkdemicContext context,
            IDataTablesService dataTablesService,
            ITermService termService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IConfigurationService configurationService,
            IOptions<CloudStorageCredentials> storageCredentials
            ) : base(userManager, dataTablesService)
        {
            _termService = termService;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _context = context;
            _configurationService = configurationService;
            _storageCredentials = storageCredentials;
        }
        /// <summary>
        /// Vista inicial del reporte de matriculados por programa académico
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de programas académicos y sus matriculados según los filtros del usuario
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="academicProgramId">Id del programa académico</param>
        /// <param name="curriculumId">Id del plan de estudios</param>
        /// <param name="searchValue">Término a filtrar</param>
        /// <returns>Lista de programas</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetDatatable(Guid termId, Guid? facultyId, Guid? careerId, Guid? academicProgramId, Guid? curriculumId, string searchValue)
        {
            var term = await _termService.Get(termId);

            var sentParameters = _dataTablesService.GetSentParameters();

            var qry = _context.Students
                .Where(x => x.StudentSections.Any(z => z.Section.CourseTerm.TermId == termId) && x.AcademicProgramId.HasValue)
                .AsNoTracking();

            if (facultyId.HasValue) qry = qry.Where(x => x.Career.FacultyId == facultyId);
            if (careerId.HasValue) qry = qry.Where(x => x.CareerId == careerId);
            if (academicProgramId.HasValue) qry = qry.Where(x => x.AcademicProgramId == academicProgramId);
            if (curriculumId.HasValue) qry = qry.Where(x => x.CurriculumId == curriculumId);

            var students = await qry
                .Select(x => new
                {
                    x.AcademicProgramId,
                    x.AcademicProgram.Code,
                    x.AcademicProgram.Name,
                    Faculty = x.Career.Faculty.Name,
                    Career = x.Career.Name,
                    x.CurriculumId,
                    Curriculum = x.Curriculum.Code
                }).ToListAsync();

            var programs = students
                .GroupBy(x => new { x.AcademicProgramId, x.Code, x.Name, x.Career, x.Faculty, x.CurriculumId, x.Curriculum })
                .Select(x => new
                {
                    id = x.Key.AcademicProgramId,
                    name = $"{x.Key.Code} - {x.Key.Name}".ToUpper(),
                    career = x.Key.Career,
                    faculty = x.Key.Faculty,
                    students = x.Count(),
                    curriculumId = x.Key.CurriculumId,
                    curriculum = x.Key.Curriculum,
                    group = $"{x.Key.Career.ToUpper()} - PLAN {x.Key.Curriculum.ToUpper()}"
                }).ToList();

            programs = programs.OrderBy(x => x.career).ThenBy(x => x.curriculum).ThenBy(x => x.name).ToList();

            var recordsFiltered = programs.Count();

            var result = new DataTablesStructs.ReturnedData<object>
            {
                Data = programs,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsFiltered
            };

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de estudiantes relacionados al programa académico seleccionado
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="academicProgramId">Id del programa seleccionado</param>
        /// <param name="curriculumId">Id del plan de estudios</param>
        /// <returns>Lista de estudiantes</returns>
        [HttpGet("estudiantes/get")]
        public async Task<IActionResult> GetStudentsDatatable(Guid termId, Guid academicProgramId, Guid curriculumId)
        {
            var term = await _termService.Get(termId);

            var sentParameters = _dataTablesService.GetSentParameters();

            Expression<Func<ENTITIES.Models.Generals.Student, dynamic>> orderByPredicate = null;

            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = (x) => x.User.UserName;
                    break;
                case "1":
                    orderByPredicate = (x) => x.User.FullName;
                    break;
                default:
                    orderByPredicate = (x) => x.User.FullName;
                    break;
            }

            var query = _context.Students
                .Where(x => x.StudentSections.Any(z => z.Section.CourseTerm.TermId == termId) && x.AcademicProgramId == academicProgramId && x.CurriculumId == curriculumId)
                .AsNoTracking();

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .Select(x => new
                {
                    id = x.Id,
                    code = x.User.UserName,
                    name = x.User.FullName,
                }).ToListAsync();

            var recordsTotal = data.Count;

            var result = new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsFiltered
            };

            return Ok(result);
        }
        /// <summary>
        /// Método para generar el reporte en formato PDF de matriculados por programa académico
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="academicProgramId">Id del programa académico</param>
        /// <param name="curriculumId">Id del plan de estudios</param>
        /// <param name="searchValue">Término a filtrar en nombres</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte-pdf")]
        public async Task<IActionResult> ReportPDF(Guid termId, Guid? facultyId, Guid? careerId, Guid? academicProgramId, Guid? curriculumId, string searchValue)
        {
            var term = await _termService.Get(termId);

            var qry = _context.Students
                .Where(x => x.StudentSections.Any(z => z.Section.CourseTerm.TermId == termId) && x.AcademicProgramId.HasValue)
                .AsNoTracking();

            if (facultyId.HasValue) qry = qry.Where(x => x.Career.FacultyId == facultyId);
            if (careerId.HasValue) qry = qry.Where(x => x.CareerId == careerId);
            if (academicProgramId.HasValue) qry = qry.Where(x => x.Id == academicProgramId);
            if (curriculumId.HasValue) qry = qry.Where(x => x.CurriculumId == curriculumId);
            //if (!string.IsNullOrEmpty(searchValue)) qry = qry.Where(x => x.Code.ToUpper().Contains(searchValue.ToUpper()) || x.Name.ToUpper().Contains(searchValue.ToUpper()));

            var students = await qry
              .Select(x => new
              {
                  x.AcademicProgramId,
                  x.AcademicProgram.Code,
                  x.AcademicProgram.Name,
                  Faculty = x.Career.Faculty.Name,
                  Career = x.Career.Name,
                  Curriculum = x.Curriculum.Code
              }).ToListAsync();

            var programs = students
                .GroupBy(x => new { x.AcademicProgramId, x.Code, x.Name, x.Career, x.Faculty, x.Curriculum })
                .Select(x => new
                {
                    id = x.Key.AcademicProgramId,
                    name = $"{x.Key.Code} - {x.Key.Name}".ToUpper(),
                    career = x.Key.Career,
                    faculty = x.Key.Faculty,
                    students = x.Count(),
                    curriculum = x.Key.Curriculum,
                    group = $"{x.Key.Career.ToUpper()} - PLAN {x.Key.Curriculum.ToUpper()}"
                }).ToList();

            var curriculums = programs
                .GroupBy(x => new { x.career, x.curriculum })
                .Select(x => new CurriculumViewModel
                {
                    Career = x.Key.career,
                    Curriculum = x.Key.curriculum,
                    AcademicPrograms = x
                    .Select(y => new AcademicProgramViewModel
                    {
                        Name = y.name,
                        Count = y.students
                    }).OrderBy(y => y.Name).ToList()
                })
                .OrderBy(x => x.Career)
                .ThenBy(x => x.Curriculum)
                .ToList();

            var model = new ReportViewModel
            {
                Term = term.Name,
                Curriculums = curriculums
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
                DocumentTitle = $"REPORTE DE MATRICULADOS POR PROGRAMA"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/AcademicProgram/ReportPDF.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);
            var filename = $"{globalSettings.DocumentTitle}.pdf";

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", filename);
        }
    }
}
