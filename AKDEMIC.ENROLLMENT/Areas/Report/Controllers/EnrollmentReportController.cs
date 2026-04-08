using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," +
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.ACADEMIC_RECORD + "," +
        ConstantHelpers.ROLES.REPORT_QUERIES + "," +
        ConstantHelpers.ROLES.DEAN + "," +
        ConstantHelpers.ROLES.ADMINISTRATIVE_ASSISTANT + "," +
        ConstantHelpers.ROLES.VICERRECTOR
        )]
    [Area("Report")]
    [Route("reportes")]
    public class EnrollmentReportController : BaseController
    {
        private readonly IConfigurationService _configurationService;
        public EnrollmentReportController(IConfigurationService configurationService)
        {
            _configurationService = configurationService;
        }
        /// <summary>
        /// Retorna la vista de reportes consolidados del sistema, aquí se mostrarán los links a diferentes reportes
        /// </summary>
        /// <returns>Vista de reportes consolidados</returns>
        [HttpGet("consolidados")]
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la vista de reportes detallados del sistema. Se muestran los links a los diferentes reportes detallados
        /// </summary>
        /// <returns>Vista de reportes detallados</returns>
        [HttpGet("detallados")]
        public async Task<IActionResult> Detailed()
        {
            var showPostPaymentReport = false;

            var enrollmentPaymentMethod = byte.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));
            if (enrollmentPaymentMethod == 2)
                showPostPaymentReport = true;

            ViewData["showPostPaymentReport"] = showPostPaymentReport;

            return View();
        }
    }
}
