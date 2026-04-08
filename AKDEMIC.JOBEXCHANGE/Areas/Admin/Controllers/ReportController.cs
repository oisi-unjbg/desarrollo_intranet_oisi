using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ReportViewModel;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Generals.Templates.Student;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;


namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/reportes")]
    public class ReportController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IStudentService _studentService;

        public ReportController(
            IDataTablesService dataTablesService,
            IStudentService studentService,
            UserManager<ApplicationUser> _userManager,
            IUserService userService,
            ITermService termService,
            ICoordinatorCareerService coordinatorCareerService
        ) : base(_userManager, userService, termService, coordinatorCareerService)
        {
            _dataTablesService = dataTablesService;
            _studentService = studentService;
        }

        /// <summary>
        /// Obtiene la vista inicial del reporte de accesos al sistema
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR + "," + CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_RECORD + "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
        [HttpGet("reporte-accesos-sistema")]
        public ActionResult AccessSystemReport()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de los usuarios que han logeado al sistema con su primer logeo y ultimo logeo
        /// </summary>
        /// <param name="roleType">Indicador del rol para ver si es egresado</param>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha de fin</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR + "," + CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_RECORD + "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
        [HttpGet("reporte-accesos-sistema-listado")]
        public async Task<ActionResult> AccessSystemReportDatatable(byte roleType, string startDate = null, string endDate = null, string search = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetUserLoginStudentsDatatable(sentParameters, ConstantHelpers.SYSTEMS.JOBEXCHANGE, roleType, startDate, endDate, search);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista inicial del reporte de bachiller titulados con formato de sunedu
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR + "," + CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_RECORD + "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
        [HttpGet("reporte-bachiller-titulo-sunedu")]
        public async Task<ActionResult> ReportBachelorTitleSunedu()
        {
            var verification = await VerifyCoordinatorUser();
            CuantityReportTemplate result = new CuantityReportTemplate();
            if (verification.Item1)
                result = await _studentService.ReportBachelorTitleSunedu(verification.Item1, verification.Item2);
            else
                result = await _studentService.ReportBachelorTitleSunedu(verification.Item1, null);

            CuantityReportViewModel model = new CuantityReportViewModel
            {
                Bachiller = new CuantityReportViewModel.Table
                {
                    Content = result.Bachiller.Content,
                    Footer = result.Bachiller.Footer,
                    Header = result.Bachiller.Header
                },
                Titulo = new CuantityReportViewModel.Table
                {
                    Content = result.Titulo.Content,
                    Footer = result.Titulo.Footer,
                    Header = result.Titulo.Header
                }
            };

            return View(model);
        }


        [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
        [HttpGet("repote-promedio-semestres-plan")]
        public IActionResult StudentAverageTimeToGraduate()
        {
            return View();
        }


        [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
        [HttpGet("repote-promedio-semestres-plan/datatable")]
        public async Task<IActionResult> StudentAverageTimeToGraduate(Guid termId, Guid? careerId = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetAverageTimeToFinishByCareerAndTermDatatable(sentParameters, termId, careerId);
            return Ok(result);
        }
    }
}
