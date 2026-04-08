using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Tutoring.Models.AttendedTutoringStudent;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Tutoring.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.PSYCHOLOGY)]
    [Area("Tutoring")]
    [Route("tutoria/tutorados-referidos-atendidos")]
    public class AttendedTutoringStudentController : BaseController
    {
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly ITutoringSessionStudentService _tutoringSessionStudentService;
        private readonly IConfigurationService _configurationService;
        private readonly ISupportOfficeUserService _supportOfficeUserService;
        private IHostingEnvironment _hostingEnvironment;
        private readonly ITermService _termService;

        public AttendedTutoringStudentController(
            ITutoringStudentService tutoringStudentService,
            ISupportOfficeUserService supportOfficeUserService,
            ITutoringSessionStudentService tutoringSessionStudentService,
            IDataTablesService dataTablesService,
            IUserService userService,
            IConfigurationService configurationService,
            IHostingEnvironment hostingEnvironment,
            ITermService termService) : base(userService, dataTablesService)
        {
            _tutoringStudentService = tutoringStudentService;
            _supportOfficeUserService = supportOfficeUserService;
            _tutoringSessionStudentService = tutoringSessionStudentService;
            _configurationService = configurationService;
            _hostingEnvironment = hostingEnvironment;
            _termService = termService;
        }

        /// <summary>
        /// Obtiene la vista inicial de los tutorados referidos atendidos
        /// </summary>
        /// <returns>Retorna uan vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene una lista de las sessiones de tutorias de los estudiantes según los filtros
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="careerId">Identificador de la Escuela Profesional</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll(Guid? termId, Guid? careerId = null, string search = null)
        {
            var configuration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Tutoring.PSYCHOLOGY_SUPPORT_OFFICE);
            var supportOffice = Guid.TryParse(configuration, out var supportofficeId);

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutoringSessionStudentService.GetTutoringSessionStudentsDatatable(sentParameters, search, supportofficeId, careerId, termId, null, true);
            var newData = result.Data.Select(x => new
            {
                id = x.Id,
                sessionId = x.TutoringSessionId,
                studentId = x.TutoringStudentStudentId,
                name = x.TutoringStudent.Student.User.FullName,
                currentAcademicYear = x.TutoringStudent.Student.CurrentAcademicYear,
                dni = x.TutoringStudent.Student.User.Dni,
                userName = x.TutoringStudent.Student.User.UserName,
                campus = x.TutoringStudent.Student.Campus.Name,
                career = x.TutoringStudent.Student.Career.Name,
                admissionTerm = x.TutoringStudent.Student.AdmissionTerm.Name,
                session = $"{x.TutoringSession.StartTime.ToLocalDateFormat()} {x.TutoringSession.StartTime.ToLocalTimeFormat()} - {x.TutoringSession.EndTime.ToLocalTimeFormat()}",
                location = $"{x.TutoringSession.Classroom.Description} | {x.TutoringSession.Classroom.Building.Name} | {x.TutoringSession.Classroom.Building.Campus.Name}",
                tutor = $"{x.TutoringSession.Tutor.User.RawFullName} - {ConstantHelpers.TUTORING.TUTOR_TYPE.VALUES[x.TutoringSession.Tutor.Type]}",
                datetime = x.SendTime?.ToLocalDateTimeFormat() ?? "---"
            }).ToList();
            var newResult = new DataTablesStructs.ReturnedData<object>
            {
                Data = newData,
                DrawCounter = result.DrawCounter,
                RecordsTotal = result.RecordsTotal,
                RecordsFiltered = result.RecordsFiltered
            };
            return Ok(newResult);
        }

        /// <summary>
        /// Obtiene un reporte en excel de los tutorados atendidos
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="careerId">Identificador de la Escuela Profesional</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un archivo en excel</returns>
        [HttpGet("get-excel")]
        public async Task<IActionResult> GetAllExportExcel(Guid? termId, Guid? careerId = null, string search = null)
        {
            var configuration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Tutoring.PSYCHOLOGY_SUPPORT_OFFICE);
            var supportOffice = Guid.TryParse(configuration, out var supportofficeId);

            var result = await _tutoringSessionStudentService.GetTutoringSessionStudents(supportofficeId, search, careerId, termId);

            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();

            ENTITIES.Models.Enrollment.Term? term = null;
            if (termId.HasValue)
                term = await _termService.Get(termId.Value);
            else
                term = await _termService.GetActiveTerm();

            var model = new AttendedTutoringStudentViewModel()
            {
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month].ToLower(),
                Year = $"{normalizedDate.Year}",
                Term = term.Name,
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),
                Result = result.Select(x => new StudentViewModel
                {
                    Id = x.Id,
                    SessionId = x.TutoringSessionId,
                    StudentId = x.TutoringStudentStudentId,
                    NameStudent = x.TutoringStudent.Student.User.FullName,
                    CurrentAcademicYear = x.TutoringStudent.Student.CurrentAcademicYear,
                    Dni = x.TutoringStudent.Student.User.Dni,
                    UserName = x.TutoringStudent.Student.User.UserName,
                    Campus = x.TutoringStudent.Student.Campus.Name,
                    Career = x.TutoringStudent.Student.Career.Name,
                    AdmissionTerm = x.TutoringStudent.Student.AdmissionTerm.Name,
                    Session = $"{x.TutoringSession.StartTime.ToLocalDateFormat()} {x.TutoringSession.StartTime.ToLocalTimeFormat()} - {x.TutoringSession.EndTime.ToLocalTimeFormat()}",
                    location = $"{x.TutoringSession.Classroom.Description} | {x.TutoringSession.Classroom.Building.Name} | {x.TutoringSession.Classroom.Building.Campus.Name}",
                    TutorName = $"{x.TutoringSession.Tutor.User.RawFullName} - {ConstantHelpers.TUTORING.TUTOR_TYPE.VALUES[x.TutoringSession.Tutor.Type]}",
                    DateTime = x.SendTime?.ToLocalDateTimeFormat() ?? "---"
                }).OrderBy(x => x.NameStudent).ToList()
            };

            var dt = new System.Data.DataTable
            {
                TableName = "Tutorados Referidos Atendidos"
            };

            dt.Columns.Add("Nombre");
            dt.Columns.Add("DNI");
            dt.Columns.Add("Usuario");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Ciclo");
            dt.Columns.Add("H. Sesión");
            dt.Columns.Add("Tutor");
            dt.Columns.Add("Referido el");

            foreach (var item in model.Result)
            {
                dt.Rows.Add(item.NameStudent, item.Dni, item.UserName, item.Career,
                    item.CurrentAcademicYear, item.Session, item.TutorName, item.DateTime);
            }

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            var fileName = $"Tutorados Referidos Atendidos.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Tutorados Referidos Atendidos {term.Name}", img);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Obtiene la informacion de la session de tutoria para el estudiante
        /// </summary>
        /// <param name="tutoringSessionId">Identificador de la session de tutoria</param>
        /// <param name="tutoringStudentId">Identificador del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{tutoringSessionId}/{tutoringStudentId}/get")]
        public async Task<IActionResult> Get(Guid tutoringSessionId, Guid tutoringStudentId)
        {
            var tutoringSessionStudent = await _tutoringSessionStudentService.GetByTutoringSessionIdAndTutoringStudentId(tutoringSessionId, tutoringStudentId);
            if (tutoringSessionStudent == null)
                return BadRequest($"Estudiante por sesión de tutoría no encontrado.");
            return Ok(new
            {
                id = tutoringSessionStudent.Id,
                name = tutoringSessionStudent.TutoringStudent.Student.User.FullName,
                dni = tutoringSessionStudent.TutoringStudent.Student.User.Dni,
                userName = tutoringSessionStudent.TutoringStudent.Student.User.UserName,
                campus = tutoringSessionStudent.TutoringStudent.Student.Campus?.Name ?? "---",
                career = tutoringSessionStudent.TutoringStudent.Student.Career?.Name ?? "---",
                admissionTerm = tutoringSessionStudent.TutoringStudent.Student.AdmissionTerm?.Name,
                session = $"{tutoringSessionStudent.TutoringSession.StartTime.ToLocalDateFormat()} {tutoringSessionStudent.TutoringSession.StartTime.ToLocalTimeFormat()} - {tutoringSessionStudent.TutoringSession.EndTime.ToLocalTimeFormat()}",
                location = $"{tutoringSessionStudent.TutoringSession.Classroom.Description} | {tutoringSessionStudent.TutoringSession.Classroom.Building.Name} | {tutoringSessionStudent.TutoringSession.Classroom.Building.Campus.Name}",
                tutor = tutoringSessionStudent.TutoringSession.Tutor.User.RawFullName,
                observation = tutoringSessionStudent.Observation
            });
        }
    }
}
