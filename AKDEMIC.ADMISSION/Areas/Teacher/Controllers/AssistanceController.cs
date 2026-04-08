using AKDEMIC.ADMISSION.Areas.Teacher.ViewModels.AssistanceViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf.Contracts;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Teacher.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Teacher")]
    [Route("profesor/asistencia-examen")]
    public class AssistanceController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IAdmissionExamClassroomPostulantService _admissionExamClassroomPostulantService;
        private readonly IAdmissionExamClassroomService _admissionExamClassroomService;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly AkdemicContext _context;

        public AssistanceController(
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment environment,
            IConfigurationService configurationService,
            UserManager<ApplicationUser> userManager,
            AkdemicContext context,
            IAdmissionExamClassroomPostulantService admissionExamClassroomPostulantService,
            IAdmissionExamClassroomService admissionExamClassroomService,
            IOptions<CloudStorageCredentials> storageCredentials
            ) : base(userManager, configurationService)
        {
            _storageCredentials = storageCredentials;
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _hostingEnvironment = environment;
            _context = context;
            _admissionExamClassroomPostulantService = admissionExamClassroomPostulantService;
            _admissionExamClassroomService = admissionExamClassroomService;
        }

        /// <summary>
        /// obtiene la vista inicial de la asistencia del examen
        /// </summary>
        /// <returns>Retorna una vista inicial</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene los salones del examen de admision por docente logeado
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetClassrooms(Guid? admissionTermId)
        {
            var userId = _userManager.GetUserId(User);
            var paginationParameter = GetDataTablePaginationParameter();

            var query = (await _admissionExamClassroomService.GetListByTeacherId(userId, admissionTermId))
                .Select(x => new
                {
                    id = x.Id,
                    exam = $"{x.AdmissionExam.Code}-{x.AdmissionExam.Name}",
                    date = $"{x.AdmissionExam.DateEvaluation:dd/MM/yyyy}",
                    classroom = $"{x.Classroom.Building.Name} - {x.Classroom.Description} - {x.Classroom.Code}",
                    campus = x.Classroom.Building.Campus.Name
                });

            var filterRecordsAsync = query.Count();

            switch (paginationParameter.SortField)
            {
                default:
                    query = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? query.OrderByDescending(q => q.exam) : query.OrderBy(q => q.exam);
                    break;
            }

            var pagedList = query.Skip(paginationParameter.CurrentNumber).Take(paginationParameter.RecordsPerPage).ToList();

            var filterRecords = filterRecordsAsync;

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle del examen de admission del aula especificado
        /// </summary>
        /// <param name="id">Identificador del salon de examen de admission</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("detalle/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var x = await _admissionExamClassroomService.GetWithClassroomBuildingAndCampus(id);
            var model = new DetailViewModel
            {
                Id = x.Id,
                Exam = $"{x.AdmissionExam.Code}-{x.AdmissionExam.Name}",
                Date = $"{x.AdmissionExam.DateEvaluation:dd/MM/yyyy}",
                Classroom = $"{x.Classroom.Building.Name}-{x.Classroom.Description}",
                Campus = x.Classroom.Building.Campus.Name
            };

            return View(model);
        }

        /// <summary>
        /// obtiene la lista de postulantes del salon de examen de admision
        /// </summary>
        /// <param name="id">Identificador del salon de examen de admission</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("detalle/{id}/postulantes/get")]
        public async Task<IActionResult> _PostulantList(Guid id)
        {
            var folderForUserImages = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES);
            var folderForUserImagesPath = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES_PATH);
            var folderForUserImagesExtension = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES_EXTENSION);

            var list = await _admissionExamClassroomPostulantService.GetClassroomPostulants(id);
            var postulants = list
                .Select(x => new PostulantViewModel
                {
                    Id = x.Id,
                    Document = x.Postulant.Document,
                    Name = x.Postulant.FullName,
                    Picture = string.IsNullOrEmpty(x.Postulant.Picture) ? $"/images/demo/user.png" : GeneralHelpers.GetImageForStringPartialView(_storageCredentials, x.Postulant.Picture).Result,
                    Career = x.Postulant.Career.Name,
                    Attended = x.Attended
                }).ToList();

            return PartialView(postulants);
        }

        /// <summary>
        /// Graba la asistencia de los postulantes al salon de examen de admision
        /// </summary>
        /// <param name="id">Identificador del salon de examen de admission</param>
        /// <param name="PostulantId">Lista de postulantes</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("detalle/{id}/postulantes/post")]
        public async Task<IActionResult> Detail(Guid id, List<Guid> PostulantId)
        {
            var classroomPostulants = await _admissionExamClassroomPostulantService.GetClassroomPostulants(id);

            classroomPostulants.ForEach(x => x.Attended = false);

            foreach (var item in PostulantId)
            {
                var classroomPostulant = classroomPostulants.FirstOrDefault(x => x.Id == item);

                classroomPostulant.Attended = true;
                await _admissionExamClassroomPostulantService.Update(classroomPostulant);
            }

            return Ok();
        }

        /// <summary>
        /// Obtiene el reporte de los postulantes que asistieron al salon de examen de admision
        /// </summary>
        /// <param name="id">Identificador del salon de examen de admission</param>
        /// <returns>Retorna el reporte en archivo PDF</returns>
        [HttpGet("detalle/{id}/postulantes/asistencia/pdf")]
        public async Task<IActionResult> AdmissionExamAssistancePdf(Guid id)
        {
            var folderForUserImages = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES);
            var folderForUserImagesPath = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES_PATH);
            var folderForUserImagesExtension = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES_EXTENSION);

            var postulants = (await _admissionExamClassroomPostulantService.GetClassroomPostulants(id))
                .OrderBy(x => x.Postulant.FullName)
                .Select(x => new PostulantViewModel
                {
                    Document = x.Postulant.Document,
                    Name = x.Postulant.FullName,
                    Career = x.Postulant.Career.Name,
                    Picture = x.Postulant.Picture
                }).ToList();

            foreach (var item in postulants)
            {
                var newpicture = string.IsNullOrEmpty(item.Picture) ?
                    Path.Combine(_hostingEnvironment.WebRootPath, $@"images/demo/user.png") :
                    await GeneralHelpers.GetImageForStringPartialView(_storageCredentials, item.Picture, folderForUserImagesPath, bool.Parse(folderForUserImages));
                item.Picture = newpicture;
            }

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{GeneralHelpers.GetTheme()}/logo-report.png");
            var classroomx = await _admissionExamClassroomService.GetWithClassroomBuildingAndCampus(id);
            var details = new DetailViewModel
            {
                Id = classroomx.Id,
                Exam = $"{classroomx.AdmissionExam.Code}-{classroomx.AdmissionExam.Name}",
                Date = $"{classroomx.AdmissionExam.DateEvaluation:dd/MM/yyyy}",
                Classroom = $"{classroomx.Classroom.Building.Name}-{classroomx.Classroom.Code}",
                Campus = classroomx.Classroom.Building.Campus.Name,
            };

            var model = new AdmissionExamAssistancePdfViewModel
            {
                Details = details,
                Logo = img,
                Postulants = postulants
            };

            //return View("/Areas/Teacher/Views/Assistance/AdmissionExamAssistancePdf.cshtml", model);
            var globalSettings = new DinkToPdf.GlobalSettings
            {
                //ColorMode = DinkToPdf.ColorMode.Grayscale,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 5, Right = 5 },
                DocumentTitle = $"{classroomx.AdmissionExam.Code} {classroomx.Classroom.Code} - Asistencia de Postulantes"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Teacher/Views/Assistance/AdmissionExamAssistancePdf.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                //HeaderSettings = { FontName = "Arial", FontSize = 9, Right = "Page [page] of [toPage]", Line = true },
                FooterSettings = { FontName = "Arial", FontSize = 9, Line = false, Right = "Pag. [page] de [toPage]" }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", $"{globalSettings.DocumentTitle}.pdf");
        }

        [HttpPost("detalle/{id}/cargar-asistencia-excel")]
        public async Task<IActionResult> UploadAssistanceExcel(Guid id, IFormFile file)
        {
            var classroomPostulants = await _admissionExamClassroomPostulantService.GetClassroomPostulants(id);
            classroomPostulants.ForEach(x => x.Attended = false);

            var currentRow = 2;
            using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;
                foreach (Sheet s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;
                    foreach (Row row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        try
                        {
                            var cells = row.Elements<Cell>();

                            var dniPostulant = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                            var assitance = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));

                            var entity = classroomPostulants.Where(x => x.Postulant.Document == dniPostulant.ToLower().Trim()).FirstOrDefault();
                            entity.Attended = assitance.ToLower().Trim() == "si";
                        }
                        catch (Exception ex)
                        {
                            currentRow++;
                            continue;
                        }

                        currentRow++;
                    }
                }
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

    }
}
