using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE + "," + ConstantHelpers.ROLES.NUTRITION)]
    [Area("Welfare")]
    [Route("welfare/reporte_circunferencia_brazo")]
    public class ReportArmsbySexController : BaseController
    {
        public ReportArmsbySexController(AkdemicContext context) : base(context) { }

        /// <summary>
        /// Obtiene la vista inicial del reporte de circunferencia del brazo
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Obtiene el reporte del registro por sexo del estudiante según los filtros
        /// </summary>
        /// <param name="n_minimo">Circunferencia del antebrazo minimo</param>
        /// <param name="n_maximo">Circunferencia del antebrazo maximo</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{n_minimo}/{n_maximo}")]
        public async Task<IActionResult> GetReportArms(decimal? n_minimo, decimal? n_maximo)
        {

            var query = _context.NutritionalRecords.AsNoTracking();

            if (n_minimo.HasValue && n_minimo != -1)
                query = query.Where(x => x.MediumArmCircumference >= n_minimo);

            if (n_maximo.HasValue && n_maximo != -1)
                query = query.Where(x => x.MediumArmCircumference <= n_maximo);

            var model = await query
                .Select(x => new 
                {
                    x.MedicalAppointment.UserId,
                    x.MedicalAppointment.User.Sex,
                })
                .ToListAsync();

            if (model.Any())
            {
                var result = model
                .GroupBy(x => new { x.Sex })
                .Select(x => new
                {
                    Man = x.Count(s => x.Key.Sex == ConstantHelpers.SEX.MALE),
                    Woman = x.Count(s => x.Key.Sex == ConstantHelpers.SEX.FEMALE)

                }).First();
                return Ok(result);
            }
            else
            {
                var data = new
                {
                    Man = 0,
                    Woman = 0
                };
                return Ok(data);
            }
        }

        /// <summary>
        /// Obtiene el detalle del reporte del registro por sexo del estudiante según los filtros
        /// </summary>
        /// <param name="n_minimo">Circunferencia del antebrazo minimo</param>
        /// <param name="n_maximo">Circunferencia del antebrazo maximo</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("detalle/{n_minimo}/{n_maximo}")]
        public async Task<IActionResult> GetReportArmsDetails(decimal? n_minimo, decimal? n_maximo)
        {
            var query = _context.NutritionalRecords.AsNoTracking();

            if (n_minimo.HasValue && n_minimo != -1)
                query = query.Where(x => x.MediumArmCircumference >= n_minimo);

            if (n_maximo.HasValue && n_maximo != -1)
                query = query.Where(x => x.MediumArmCircumference <= n_maximo);

            var result = await query
                .Where(x => x.CurrentStatus == true)
                .Select(x => new
                {
                    username = x.MedicalAppointment.User.UserName,
                    fullname = x.MedicalAppointment.User.FullName,
                    email = x.MedicalAppointment.User.Email,
                    //facultyname = x.MedicalAppointment.Student.Career.Faculty.Name,
                    sex = ConstantHelpers.SEX.VALUES.ContainsKey(x.MedicalAppointment.User.Sex) ?
                        ConstantHelpers.SEX.VALUES[x.MedicalAppointment.User.Sex] : "-"

                }).ToListAsync();

            return Ok(result);
        }
    }
}
