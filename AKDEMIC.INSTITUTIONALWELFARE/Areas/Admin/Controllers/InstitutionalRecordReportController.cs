using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using static AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstittutionalRecordReportViewModels.InstitutionalRecordReportViewModel;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE + "," + ConstantHelpers.ROLES.ADMIN_SOCIAL_WORKER )]
    [Area("Admin")]
    [Route("admin/reporte-ficha-socioeconomica")]
    public class InstitutionalRecordReportController : BaseController
    {
        private readonly IConverter _dinkConverter;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IInstitutionalWelfareRecordService _recordService;
        private readonly IInstitutionalWelfareSectionService _recordSectionService;
        private readonly IInstitutionalWelfareQuestionService _questionService;
        private readonly IInstitutionalWelfareAnswerByStudentService _answerByStudentService;
        private readonly IInstitutionalRecordCategorizationByStudentService _institutionalRecordCategorizationByStudentService;
        private readonly IStudentService _studentService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public InstitutionalRecordReportController(
            IConverter dinkConverter,
            IInstitutionalWelfareRecordService recordService,
            IInstitutionalWelfareSectionService recordSectionService,
            IInstitutionalWelfareQuestionService questionService,
            IInstitutionalWelfareAnswerByStudentService answerByStudentService,
            IInstitutionalRecordCategorizationByStudentService institutionalRecordCategorizationByStudentService,
            IStudentService studentService,
            IWebHostEnvironment environment,
            IOptions<CloudStorageCredentials> storageCredentials,
            IViewRenderService viewRenderService,
            ITermService termService,
            IDataTablesService datatableService) : base(termService, datatableService)
        {
            _recordService = recordService;
            _recordSectionService = recordSectionService;
            _studentService = studentService;
            _questionService = questionService;
            _answerByStudentService = answerByStudentService;
            _institutionalRecordCategorizationByStudentService = institutionalRecordCategorizationByStudentService;
            _hostingEnvironment = environment;
            _storageCredentials = storageCredentials;
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
        }
        /// <summary>
        /// Obtiene la vista inicial del reporte de ficha socioeconomica
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene las respuestas de la encuesta
        /// </summary>
        /// <param name="id">Identificador de la encuesta</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("respuestas/{id}")]
        public IActionResult AnswersByInstitutionalWelfareRecord(Guid id)
        {
            return View(id);
        }

        /// <summary>
        /// Obtiene las respuestas de las preguntas de la Encuesta
        /// </summary>
        /// <param name="id">Identificador de la encuesta</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="sisfohClasification">Indicador de la clasificación del sisfoh</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("reporte/{id}/{termId}")]
        public async Task<IActionResult> _GetNumerQuestions(Guid id, Guid termId, byte? sisfohClasification = 0, Guid? categorizationLevelId = null, Guid? careerId = null)
        {
            byte? sisfohClasificationVal = null;
            if (sisfohClasification.HasValue && sisfohClasification != 0)
                sisfohClasificationVal = sisfohClasification;

            var sections = await _recordSectionService.GetInstitutionalWelfareSectionsByRecordId(id, sisfohClasificationVal, categorizationLevelId, careerId);
            var result = sections
                    .Select(x => new ReportSeccionViewModel
                    {
                        Title = x.Title,
                        Reportes = x.InstitutionalWelfareQuestions
                            .Select(y => new ReportByQuestionViewModel
                            {
                                Name = y.Description,
                                Type = y.Type,
                                Alternatives = y.InstitutionalWelfareAnswers
                                    .Select(z => new AlternativeViewModel
                                    {
                                        Description = z.Description,
                                        Count = 0
                                    }).ToList(),
                                Answers = y.Type == AKDEMIC.INSTITUTIONALWELFARE.Helpers.ConstantHelpers.INPUT_TYPE.TEXT ?
                                y.InstitutionalWelfareAnswerByStudents.Where(p => p.TermId == termId).Select(z => z.AnswerDescription).ToList()
                                : y.InstitutionalWelfareAnswerByStudents.Where(p => p.TermId == termId).Select(z => z.InstitutionalWelfareAnswer.Description).ToList()
                            }).ToList()
                    }).ToList();

            return PartialView(result);
        }

        /// <summary>
        /// Obtiene una lista de los encuestados
        /// </summary>
        /// <param name="id">Identificador de la encuesta</param>
        /// <param name="termId">Identificador del periodo Académico</param>
        /// <param name="sisfohClasification">Indicador de la clasificación del sisfoh</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("general/reporte/{id}/encuestados")]
        public async Task<IActionResult> GetSurveyUserReport(Guid id, Guid termId, byte? sisfohClasification = 0, Guid? categorizationLevelId = null, Guid? careerId = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            byte? sisfohClasificationVal = null;
            if (sisfohClasification.HasValue && sisfohClasification != 0)
                sisfohClasificationVal = sisfohClasification;

            var result = await _studentService.GetStudentsByInstitutionalRecordGeneralDatatable(sentParameters, id, termId, sisfohClasificationVal, categorizationLevelId, careerId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el archivo del sisfoh 
        /// </summary>
        /// <param name="id">Identificador del registro de archivo de sisfoh</param>
        /// <returns>Retorna una archivo</returns>
        [HttpGet("general/reporte/descarga-documento-sisfoh/{id}")]
        public async Task<IActionResult> DownloadSisfohDocument(Guid id)
        {
            var institutionalRecordCategorizationByStudent = await _institutionalRecordCategorizationByStudentService.Get(id);
            //if (!string.IsNullOrEmpty(institutionalRecordCategorizationByStudent.SisfohConstancy))
            //{
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                var test = institutionalRecordCategorizationByStudent.SisfohConstancy.Split('/').Last();
                await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.SISFOH_DOCUMENTS, test);

                // Download file
                var fileName = $"Documento sisfoh{Path.GetExtension(test)}";

                var text = $"attachment;filename=\"{fileName}\"";

                HttpContext.Response.Headers["Content-Disposition"] = text;
                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                mem.Position = 0;
                return File(mem.ToArray(), "application/octet-stream", fileName);
            }
            //}
        }

        /// <summary>
        /// Obtiene el reporte de categorización del estudiante
        /// </summary>
        /// <param name="id">Identificador del registro del bienestar estudiantil</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="sisfohClasification">Calificacion del sisfoh</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-reporte-alumno")]
        public async Task<IActionResult> GetStudentReport(Guid id, Guid termId, byte? sisfohClasification = 0, Guid? categorizationLevelId = null, Guid? careerId = null)
        {
            byte? sisfohClasificationVal = null;
            if (sisfohClasification.HasValue && sisfohClasification != 0)
                sisfohClasificationVal = sisfohClasification;
            var result = await _institutionalRecordCategorizationByStudentService.GetStudentReport(id, termId, sisfohClasificationVal, categorizationLevelId, careerId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene un reporte en formato excel de la encuesta de bienestar institucional
        /// </summary>
        /// <param name="recordId">Identificador del registro de la encuesta</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un reporte en formato excel</returns>
        [HttpGet("{recordId}/{termId}/reporte-excel")]
        public async Task<IActionResult> Excel(Guid recordId, Guid termId)
        {
            var record = await _recordService.Get(recordId);

            if (record == null) return BadRequest();

            var dt = new DataTable
            {
                TableName = "Reporte"
            };
            //Datos de alumno
            dt.Columns.Add("Usuario");
            dt.Columns.Add("NombreCompleto");
            //Respuestas de los participantes a la encuesta
            var questionFromRecord = await _questionService.GetQuestionForExcelByRecord(recordId);
            var studentAnswers = await _answerByStudentService.GetUserAnswersByRecord(recordId, termId);
            foreach (var question in questionFromRecord)
            {
                dt.Columns.Add(question.Question);
            }

            foreach (var surveyUser in studentAnswers)
            {
                DataRow dr = dt.NewRow();
                dr["Usuario"] = surveyUser.UserName;
                dr["NombreCompleto"] = surveyUser.FullName;
                foreach (var question in questionFromRecord)
                {
                    var answer = string.Join(", ", surveyUser.AnswersQuestions.Where(x => x.QuestionId == question.QuestionId).Select(x => x.Answer).ToList());
                    dr[question.Question] = answer;
                }
                dt.Rows.Add(dr);
            }

            dt.AcceptChanges();

            string fileName = $"{record.Name}.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Obtiene un reporte de los estudiantes y su Categorización y clasificación SISFOH
        /// </summary>
        /// <param name="id">Identificador del registro de la categorizacion del estudiante</param>
        /// <param name="termId">Identificador del period académico</param>
        /// <param name="sisfohClasification">Clasificacion del sisfoh</param>
        /// <returns>Retorna un reporte en formato Excel</returns>
        [HttpGet("{id}/{termId}/reporte-excel-2/{sisfohClasification}")]
        public async Task<IActionResult> ExcelDatatable(Guid id, Guid termId, byte sisfohClasification)
        {
            var result = await _studentService.GetStudentsByInstitutionalRecordGeneralData(id, termId, sisfohClasification);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };
            //Datos de alumno
            dt.Columns.Add("Estudiante");
            dt.Columns.Add("Código");
            dt.Columns.Add("Correo");
            dt.Columns.Add("Categorización");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Clasificación SISFOH");

            foreach (var student in result)
                dt.Rows.Add(
                    student.User,
                    student.UserName,
                    student.Email,
                    student.CategorizationName,
                    student.CareerName,
                    student.SisfohClasification);

            dt.AcceptChanges();

            string fileName = $"Listado de estudiantes.xlsx";
            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Alumnos", img);
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("descargar-pdf-detalle/{recordId}/{studentId}/{termId}")]
        public async Task<IActionResult> DownloadPDFDetail(Guid studentId, Guid recordId, Guid termId)
        {
            var term = await _termService.Get(termId);
            var record = await _recordService.GetWithIncludes(recordId);
            var sections = await _recordSectionService.GetInstitutionalWelfareSectionsByRecordId(recordId);
            var student = await _studentService.GetWithIncludes(studentId);
            var recategorization = await _institutionalRecordCategorizationByStudentService.GetByStudentAndRecord(record.Id, studentId);
            var result = new InstitutionalWelfareReport
            {
                FullName = student.User.FullName,
                User = student.User.UserName,
                Faculty = student.Career.Name,
                ProfessionalSchool = student.Career.Faculty.Name,
                TermName = term.Name,
                RecategorizationName = recategorization.CategorizationLevel.Name,
                Sections = sections
                    .Select(y => new ReportSeccionViewModel
                    {
                        Title = y.Title,
                        Reportes = y.InstitutionalWelfareQuestions
                            .Select(y => new ReportByQuestionViewModel
                            {
                                Name = y.Description,
                                Type = y.Type,
                                Alternatives = y.InstitutionalWelfareAnswers
                                    .Select(z => new AlternativeViewModel
                                    {
                                        Description = z.Description,
                                        Count = 0
                                    }).ToList(),
                                QuestionScore = y.Score,
                                Score = y.Type == AKDEMIC.INSTITUTIONALWELFARE.Helpers.ConstantHelpers.INPUT_TYPE.TEXT ? y.InstitutionalWelfareAnswerByStudents.Where(c => c.StudentId == studentId && c.TermId == termId).Select(z => z.Score).FirstOrDefault() :
                                y.InstitutionalWelfareAnswerByStudents.Where(c => c.StudentId == studentId && c.TermId == termId).Select(z => z.InstitutionalWelfareAnswer.Score).FirstOrDefault()
                                ,
                                AnswerDirectly = y.Type == AKDEMIC.INSTITUTIONALWELFARE.Helpers.ConstantHelpers.INPUT_TYPE.TEXT ?
                                y.InstitutionalWelfareAnswerByStudents.Where(c => c.StudentId == studentId && c.TermId == termId).Select(z => z.AnswerDescription).FirstOrDefault()
                                : y.InstitutionalWelfareAnswerByStudents.Where(c => c.StudentId == studentId && c.TermId == termId).Select(z => z.InstitutionalWelfareAnswer.Description).FirstOrDefault(),

                            }).ToList()
                    }).ToList()

            };


            var viewToString = await _viewRenderService.RenderToStringAsync($"/Areas/Admin/Views/InstitutionalWelfareSurvey/Report/reportStudentAnswersScore.cshtml", result);


            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = {
                        FontName ="Arial",
                        FontSize = 9,
                        Center = "Página [page]/[toPage]"
                    }

            };

            var globalSettings = new DinkToPdf.GlobalSettings();


            globalSettings.ColorMode = DinkToPdf.ColorMode.Color;
            globalSettings.Orientation = DinkToPdf.Orientation.Portrait;
            globalSettings.PaperSize = DinkToPdf.PaperKind.A4;
            globalSettings.Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 };


            var pdf = new DinkToPdf.HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "ficha_socioeconomica.pdf");
        }
    }
}
