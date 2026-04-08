using AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.Report;
using AKDEMIC.ACADEMICEXCHANGE.Controllers;
using AKDEMIC.ACADEMICEXCHANGE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin/reportes")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_EXCHANGE_ADMIN)]
    public class ReportController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IPostulationService _postulationService;
        private readonly IUserService _userService;
        private readonly IStudentService _studentService;
        private readonly IAcademicAgreementService _academicAgreementService;
        private readonly ITermService _termService;

        public ReportController(IDataTablesService dataTablesService,
            IPostulationService postulationService,
            IUserService userService,
            IStudentService studentService,
            IAcademicAgreementService academicAgreementService,
            ITermService termService)
        {
            _dataTablesService = dataTablesService;
            _postulationService = postulationService;
            _userService = userService;
            _studentService = studentService;
            _academicAgreementService = academicAgreementService;
            _termService = termService;
        }

        [HttpGet("reporte-postulantes")]
        public IActionResult PostulantsReport()
        {
            return View();
        }

        [HttpGet("get-reporte-postulantes")]
        public async Task<IActionResult> GetPostulantsReport(Guid? academicAgreementId, string search)
        {
            //return Ok();
            var parameters = _dataTablesService.GetSentParameters();
            var data = await _postulationService.GetPostulationsDatatable(parameters, academicAgreementId, null, search);
            return Ok(data);
        }

        [HttpGet("get-detalles-alumno")]
        public async Task<IActionResult> GetStudentDetails(string userId)
        {
            var user = await _userService.GetUserById(userId);
            var student = await _studentService.GetStudentByUser(userId);
            var result = new
            {
                user.FullName,
                user.Email,
                user.UserName,
                user.Dni,
                user.PhoneNumber,
                faculty = student.Career.Faculty.Name,

                career = student.Career.Name
            };

            return Ok(result);
        }

        [HttpGet("respuestas/{academicAgreementId}/{questionnaireByUserId}")]
        public IActionResult QuestionnaireAnswers(Guid academicAgreementId, Guid questionnaireByUserId)
        {
            var model = new RespondQuestionnaireViewModel
            {
                QuestionnaireByUserId = questionnaireByUserId,
                AcademicAgreementId = academicAgreementId
            };
            return View(model);
        }

        [HttpGet("get-postulantes-chart")]
        public async Task<IActionResult> GetPostulantsChart()
        {
            var result = await _postulationService.GetPostulantsByscholarship();
            return Ok(result);
        }

        [HttpGet("reporte-admitidos")]
        public IActionResult AdmittedReport()
        {
            return View("Admitted");
        }

        [HttpGet("get-reporte-admitidos")]
        public async Task<IActionResult> GetAdmittedReport(Guid? academicAgreementId, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var data = await _postulationService.GetAdmittedDatatable(parameters, academicAgreementId, null, search);
            return Ok(data);
        }
        [HttpGet("get-admitidos-chart")]
        public async Task<IActionResult> GetAdmittedChart()
        {
            var result = await _postulationService.GetAdmittedByscholarship();
            return Ok(result);
        }
        /****/

        [HttpGet("reporte-programas")]
        public IActionResult ProgramsReport()
        {
            return View();
        }

        [HttpGet("get-postulantes-prog-chart")]
        public async Task<IActionResult> GetPostulantsProgramsChart()
        {
            var result = (await _postulationService.GetPostulantsByProgram());

            return Ok(result);
        }

        [HttpGet("get-admitidos-prog-chart")]
        public async Task<IActionResult> GetAdmittedProgramsChart()
        {
            var result = (await _postulationService.GetAdmittedByProgram());
            return Ok(result);
        }
        /****/

        [HttpGet("reporte-periodo")]
        public IActionResult TermReport()
        {
            return View();
        }

        [HttpGet("get-term-chart")]
        public async Task<IActionResult> GetTermChart(Guid termId)
        {
            var result = (await _postulationService.GetReportByTerm(termId));

            return Ok(result);
        }

        [HttpGet("periodos/get")]
        public async Task<IActionResult> GetTerms()
        {
            var terms = await _termService.GetTermsSelect2ClientSide();
            var activeTerm = _termService.GetActiveTerm();
            return Ok(new { items = terms, selected = activeTerm?.Id });
        }

        ///PRUEBAAAAS
        [HttpGet("reporte-por-carrera")]
        public IActionResult ReportByCareer()
            => View();
        
        [HttpGet("get-reporte-por-carrera-chart")]
        public async Task<IActionResult> ReportByCareerChart()
            => Ok(await _postulationService.GetReportByCareerChart());

        [HttpGet("reporte-convenios")]
        public IActionResult ReportAcademicAgreement()
            => View();

        [HttpGet("reporte-convenios-activos")]
        public async Task<IActionResult> ReportAcademicAgreementActive()
        {
            var parameters = _dataTablesService.GetSentParameters();
            var datatable = await _academicAgreementService.GetAcademicAgreementDataTable(parameters, Guid.Empty, Helpers.ConstantHelpers.Status.CURRENT, string.Empty, null, string.Empty);
            return Ok(datatable);
        }

        [HttpGet("reporte-convenios-inactivos")]
        public async Task<IActionResult> ReportAcademicAgreementInactive()
        {
            var parameters = _dataTablesService.GetSentParameters();
            var datatable = await _academicAgreementService.GetAcademicAgreementDataTable(parameters, Guid.Empty, Helpers.ConstantHelpers.Status.EXPIRED, string.Empty, null, string.Empty);
            return Ok(datatable);
        }

        [HttpGet("reporte-convenios-chart")]
        public async Task<IActionResult> ReportAcademicAgreementActiveInactiveChart()
        {
            //var result = await _academicAgreementService.GetAcademicAgreementActiveAndInactiveChart();
            //return Ok(result);
            return Ok();
        }

        
        [HttpGet("reporte-accesos-sistema")]
        public ActionResult AccessSystemReport()
        {
            return View();
        }

        
        [HttpGet("reporte-accesos-sistema-listado")]
        public async Task<ActionResult> AccessSystemReportDatatable(byte roleType, string startDate = null, string endDate = null, string search = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetUserLoginStudentsDatatable(sentParameters, ConstantHelpers.SYSTEMS.ACADEMIC_EXCHANGE, roleType, startDate, endDate, search);
            return Ok(result);
        }

    }
}
