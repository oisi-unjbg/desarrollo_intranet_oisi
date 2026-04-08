using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Topic.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.INFIRMARY + "," + ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Topic")]
    [Route("topico/reportes")]
    public class MedicalReportController : BaseController
    {
        public MedicalReportController (AkdemicContext context, UserManager<ApplicationUser> userManager) : base(context, userManager) 
        {

        }

        /// <summary>
        /// Obtiene la vista inicial de reportes para topico
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene las consultas de topico
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-datos")]
        public async Task<object> GetReport()
        {
            var result = await _context.TopicConsults
                .Select(x => new
                {
                    Name = !String.IsNullOrEmpty (x.MedicalDiagnosis.Description) ? x.MedicalDiagnosis.Description : "Sin diagnóstico médico" 
                })
                .GroupBy(x => new { x.Name })
                .Select(x => new {
                    x.Key.Name,
                    counter = x.Count()
                })
                .ToListAsync();

            return result;
        }
    }
}
