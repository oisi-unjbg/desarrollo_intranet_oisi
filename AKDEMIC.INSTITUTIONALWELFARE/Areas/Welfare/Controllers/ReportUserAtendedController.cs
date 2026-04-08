using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.ReportUserAtendedViewModels;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;

namespace AKDEMIC.INTRANET.Areas.Welfare.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE + "," + ConstantHelpers.ROLES.PSYCHOLOGY)]
    [Area("Welfare")]
    [Route("welfare/reporte-usuarios-atendidos")]
    public class ReportUserAtendedController : BaseController
    {
        public ReportUserAtendedController(AkdemicContext context) : base(context) { }

        /// <summary>
        /// Obtiene la vista inicial de los reportes atendidos
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene el reporte de los usuarios atendidos por meses para la especialidad Psicologia
        /// </summary>
        /// <param name="currentyear">Año</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("reporte-por-mes-segun-anio/{currentyear}/get")]
        public async Task<IActionResult> GetAllUsersAttended(int currentyear = 0)
        {
            if (currentyear == 0)
                return BadRequest("Ingrese un año válido");

            var result = await _context.MedicalAppointments
                .Where(x => x.Doctor.UserRoles.Any(y => y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY) &&
                    x.Attended && x.StartTimeMedicalCare.Year == currentyear)
                .GroupBy(x => new { month = x.StartTimeMedicalCare.Month })
                .Select(g => new Entry
                {
                    Month = g.Key.month,
                    Total = g.Count(),
                }).ToListAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el reporte de los usuarios totales atendidos por meses para la especialidad Psicologia
        /// </summary>
        /// <param name="currentyear">Año</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("lista-de-usuarios-por-mes-segun-anio/{currentyear}")]
        public async Task<IActionResult> GetStudentsforIMC(int currentyear)
        {
            var result = await _context.MedicalAppointments
                .Where(x => x.Doctor.UserRoles.Any(y => y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY) &&
                        x.Attended && x.StartTimeMedicalCare.Year == currentyear)
                .Select(x => new
                {
                    x.User.FullName,
                    x.User.UserName,
                    x.User.Email,
                    MonthDescription = ConstantHelpers.MONTHS.VALUES.ContainsKey(x.StartTimeMedicalCare.Date.Month) ?
                        ConstantHelpers.MONTHS.VALUES[x.StartTimeMedicalCare.Date.Month] : "-"
                })
                .ToListAsync();

 
            return Ok(result);
        }
    }
}
