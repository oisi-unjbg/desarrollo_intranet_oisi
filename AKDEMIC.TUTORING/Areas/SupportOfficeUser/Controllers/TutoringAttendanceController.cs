using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.SupportOfficeUser.ViewModels.TutoringAttendanceViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Areas.SupportOfficeUser.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPPORT_OFFICE_USER)]
    [Area("SupportOfficeUser")]
    [Route("oficina-apoyo/atenciones")]
    public class TutoringAttendanceController : BaseController
    {
        private readonly ISupportOfficeUserService _supportOfficeUserService;
        private readonly ITutorTutoringStudentService _tutorTutoringStudentService;
        private readonly ITutoringAttendanceService _tutoringAttendanceService;
        private readonly ITutoringAttendanceProblemService _tutoringAttendanceProblemService;
        private readonly IHistoryReferredTutoringStudentService _historyReferredTutoringStudentService;
        private readonly ISupportOfficeService _supportOfficeService;
        private IHostingEnvironment _hostingEnvironment;

        public TutoringAttendanceController(IUserService userService,
            ISupportOfficeUserService supportOfficeUserService,
            ITutoringAttendanceService tutoringAttendanceService,
            ITermService termService,
            ITutoringAttendanceProblemService tutoringAttendanceProblemService,
            IDataTablesService dataTablesService,
            ITutorTutoringStudentService tutorTutoringStudentService,
            IHistoryReferredTutoringStudentService historyReferredTutoringStudentService,
            ISupportOfficeService supportOfficeService,
            IHostingEnvironment hostingEnvironment) : base(termService, userService, dataTablesService)
        {
            _tutoringAttendanceProblemService = tutoringAttendanceProblemService;
            _supportOfficeUserService = supportOfficeUserService;
            _tutoringAttendanceService = tutoringAttendanceService;
            _tutorTutoringStudentService = tutorTutoringStudentService;
            _historyReferredTutoringStudentService = historyReferredTutoringStudentService;
            _supportOfficeService = supportOfficeService;
            _hostingEnvironment = hostingEnvironment;
        }

        /// <summary>
        /// Obtiene la vista inicial de las atenciones de la oficina de apoyo
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene todos los tutorados atendidos por la oficina de apoyo logeada según los filtros
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll(Guid? termId, Guid? careerId, string search = null)
        {
            var sentParameters = GetDatatableSentParameters();
            var user = await GetCurrentUserAsync();
            var supportOfficeUser = await _supportOfficeUserService.Get(user.Id);
            var result = await _tutoringAttendanceService.GetTutoringAttendancesDatatable(sentParameters, search, supportOfficeUser.SupportOfficeId, null, null, termId, careerId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene un reporte de todos los tutorados atendidos por el usuario de soporte logeado según los fitros
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un archivo en formato Excel</returns>
        [HttpGet("get-excel")]
        public async Task<IActionResult> GetAllExportExcel(Guid? termId, Guid? careerId = null, string search = null)
        {
            var user = await GetCurrentUserAsync();
            var supportOfficeUser = await _supportOfficeUserService.Get(user.Id);

            var result = await _tutoringAttendanceService.GetTutoringAttendances(supportOfficeUser.SupportOfficeId, termId, careerId, search);

            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();

            ENTITIES.Models.Enrollment.Term? term = null;
            if (termId.HasValue)
                term = await _termService.Get(termId.Value);
            else
                term = await _termService.GetActiveTerm();

            var model = new TutoringAttendanceExcelViewModel()
            {
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month].ToLower(),
                Year = $"{normalizedDate.Year}",
                Term = term.Name,
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),
                Result = result.Select(x => new StudentAttendance
                {
                    NameStudent = x.TutoringStudent.Student.User.FullName,
                    Dni = x.TutoringStudent.Student.User.Dni,
                    UserName = x.TutoringStudent.Student.User.UserName,
                    Career = x.TutoringStudent.Student.Career.Name,
                    CurrentAcademicYear = x.TutoringStudent.Student.CurrentAcademicYear,
                    Datetime = x.ParsedCreatedAt
                }).OrderBy(x => x.NameStudent).ToList()
            };

            var dt = new System.Data.DataTable
            {
                TableName = "Atenciones a Tutorados"
            };

            dt.Columns.Add("Nombre");
            dt.Columns.Add("DNI");
            dt.Columns.Add("Usuario");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Ciclo");
            dt.Columns.Add("Fecha");

            foreach (var item in model.Result)
            {
                dt.Rows.Add(item.NameStudent, item.Dni, item.UserName, item.Career,
                    item.CurrentAcademicYear, item.Datetime);
            }

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            var fileName = $"Atenciones a Tutorados.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Atenciones a Tutorados {term.Name}", img);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Obtiene la informacion del tutorado atendido 
        /// </summary>
        /// <param name="id">Identificador de la atención del tutorado</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> Get(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se encontró una atención con el Id '{id}'");
            var tutoringAttendance = await _tutoringAttendanceService.GetInformation(id);
            return Ok(tutoringAttendance);
        }

        /// <summary>
        /// Agrega una nueva atención del tutorado
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros de la atención del tutorado</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> Create([Bind(Prefix = "Add")]TutoringAttendanceViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            //var exists = await _tutorTutoringStudentService.AnyByTutorIdAndTutoringStudentId(model.TutorId, model.TutoringStudentId);
            //if (!exists)
            //    return BadRequest($"No existe un tutor de Id '{model.TutorId}' relacionado con un tutorado de Id '{model.TutoringStudentId}.'");
            var user = await GetCurrentUserAsync();
            var supportOfficeUser = await _supportOfficeUserService.Get(user.Id);
            var term = await GetActiveTerm();
            var tutoringAttendance = new TutoringAttendance
            {
                Observation = model.Observation,
                TutoringStudentStudentId = model.TutoringStudentId,
                TutorId = model.TutorId,
                CreatedAt = DateTime.UtcNow,
                SupportOfficeId = supportOfficeUser.SupportOfficeId,
                SupportOfficeUserId = supportOfficeUser.UserId,
                TutoringStudentTermId = term.Id,
                TermId = term.Id
            };
            await _tutoringAttendanceService.Insert(tutoringAttendance);
            return Ok();
        }

        /// <summary>
        /// Edita una atención del tutorado
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros de la atención del tutorado</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> Edit([Bind(Prefix = "Edit")]TutoringAttendanceViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!model.Id.HasValue || model.Id == Guid.Empty)
                return BadRequest($"No se encontró una atención con el Id '{model.Id}'");
            //var exists = await _tutorTutoringStudentService.AnyByTutorIdAndTutoringStudentId(model.TutorId, model.TutoringStudentId);
            //if (!exists)
            //    return BadRequest($"No existe un tutor de Id '{model.TutorId}' relacionado con un tutorado de Id '{model.TutoringStudentId}.'");
            var tutoringAttendance = await _tutoringAttendanceService.Get(model.Id.Value);
            if (tutoringAttendance == null)
                return BadRequest($"No se encontró una atención con el Id '{model.Id}'");
            tutoringAttendance.Observation = model.Observation;
            tutoringAttendance.TutorId = model.TutorId;
            tutoringAttendance.TutoringStudentStudentId = model.TutoringStudentId;
            await _tutoringAttendanceService.Update(tutoringAttendance);
            return Ok();
        }

        /// <summary>
        /// Elimina la atención de un tutorado
        /// </summary>
        /// <param name="id">Identificador de la atención del tutorado</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se encontró una atención con el Id '{id}'.");
            await _tutoringAttendanceService.DeleteById(id);
            return Ok();
        }

        /// <summary>
        /// Obtiene una lista de los problemas registrados en una atención del tutorado
        /// </summary>
        /// <param name="id">Identificador de la atención del tutorado</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("{id}/problemas/get")]
        public async Task<IActionResult> GetProblems(Guid id)
        {
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringAttendanceProblemService.GetTutoringAttendanceProblemsDatatable(sentParameters, null, id);
            var newData = result.Data.Select(x => new
            {
                id = x.Id,
                code = x.TutoringProblem.Code,
                category = ConstantHelpers.TUTORING.PROBLEM_CATEGORIES.VALUES[x.TutoringProblem.Category],
                description = x.TutoringProblem.Description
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
        /// Agrega un nuevo problema a la atención del tutorado
        /// </summary>
        /// <param name="id">Identificador de la atención del tutorado</param>
        /// <param name="model">Modelo que contiene el problema de la atención del tutorado</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("{id}/problemas/crear/post")]
        public async Task<IActionResult> CreateProblem(Guid id, TutoringAttendanceProblemViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (model.TutoringAttendanceId == Guid.Empty)
                return BadRequest($"No se encontró una atención con Id '{model.TutoringAttendanceId}'.");
            if (await _tutoringAttendanceProblemService.AnyByTutoringAttendanceIdAndProblemId(model.TutoringAttendanceId, model.TutoringProblemId))
                return BadRequest($"El problema ya se ha registrado para la sesión.");
            var tutoringAttendanceProblem = new TutoringAttendanceProblem
            {
                TutoringAttendanceId = model.TutoringAttendanceId,
                TutoringProblemId = model.TutoringProblemId
            };
            await _tutoringAttendanceProblemService.Insert(tutoringAttendanceProblem);
            return Ok();
        }

        /// <summary>
        /// Elimina el problema de la atención del tutorado
        /// </summary>
        /// <param name="id">Identificador de la atención del tutorado</param>
        /// <param name="problemId">Identificador del problema</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("{id}/problemas/eliminar/post")]
        public async Task<IActionResult> DeleteProblem(Guid id, Guid problemId)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (problemId == Guid.Empty)
                return BadRequest($"No se encontró una problema de tutoría con Id '{problemId}'.");
            await _tutoringAttendanceProblemService.DeleteById(problemId);
            return Ok();
        }

        /// <summary>
        /// Obtiene el identificador de la oficina del soporte de la atención del tutorado referido
        /// </summary>
        /// <param name="id">Identificador de la atención al tutorado</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/referido/get")]
        public async Task<IActionResult> GetReferred(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se pudo encontrar la atención a tutorado con el Id '{id}'.");
            var tutoringAttendance = await _tutoringAttendanceService.Get(id);
            if (tutoringAttendance == null)
                return BadRequest($"No se pudo encontrar una atención a tutorado con el Id '{id}'.");

            return Ok(new
            {
                supportOfficeId = tutoringAttendance?.SupportOfficeId
            });
        }

        /// <summary>
        /// Refiere a un tutorado de desde una oficina de apoyo
        /// </summary>
        /// <param name="id">Identificador de la atención del tutorado</param>
        /// <param name="supportOfficeId">Identifciador de la oficina de apoyo</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("{id}/referido/post")]
        public async Task<IActionResult> Set(Guid id, Guid supportOfficeId)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se pudo encontrar la atención a tutorado con el Id '{id}'.");
            var tutoringAttendance = await _tutoringAttendanceService.Get(id);
            if (tutoringAttendance == null)
                return BadRequest($"No se pudo encontrar una atención a tutorado con el Id '{id}'.");

            var user = await GetCurrentUserAsync();
            var supportOfficeName = await _supportOfficeService.Get(supportOfficeId);
            var supporOfficeAttend = await _supportOfficeUserService.GetByUser(user.Id);
            tutoringAttendance.SupportOfficeId = supportOfficeId;
            tutoringAttendance.UpdatedAt = DateTime.UtcNow;
            await _tutoringAttendanceService.Update(tutoringAttendance);

            var history = new HistoryReferredTutoringStudent()
            {
                TutoringAttendanceId = tutoringAttendance.Id,
                NameAttend = user.FullName,
                Rol = supporOfficeAttend.SupportOffice.Name,
                SendTime = DateTime.UtcNow,
                SupportOfficeName = supportOfficeName.Name
            };

            await _historyReferredTutoringStudentService.InsertHistoryReferredTutoringStudent(history);

            return Ok();
        }
    }
}
