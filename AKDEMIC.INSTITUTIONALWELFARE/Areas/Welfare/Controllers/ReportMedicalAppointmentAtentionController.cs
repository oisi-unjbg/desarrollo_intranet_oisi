using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE + "," + ConstantHelpers.ROLES.PSYCHOLOGY)]
    [Area("Welfare")]
    [Route("welfare/reporte_citas_medicas")]
    public class ReportMedicalAppointmentAtentionController : BaseController
    {
        public ReportMedicalAppointmentAtentionController(AkdemicContext context) : base(context) { }

        /// <summary>
        /// Obtiene la vista inicial del reporte de citas medicas
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene las citas medicas del doctor
        /// </summary>
        /// <param name="did">Identificador del doctor</param>
        /// <param name="month">Mes</param>
        /// <param name="year">Año</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{did}/{month}/{year}/todas")]
        public IActionResult GetMedicalAppointmentAtentions(string did, int month, int year)
        {

            var query = _context.MedicalAppointments.Where(x => x.DoctorId == did).AsEnumerable();
            if(month <= 0 || year <= 0)
            {
                var result = query.GroupBy(x => new { x.Attended }).Select(x => new
                {
                    atendidos = x.Count(s => x.Key.Attended == true),
                    pendientes = x.Count(s => x.Key.Attended == false)

                }).ToArray();
                return Ok(result);
            }
            else
            {
                var result = query.Where(x=>x.StartTimeMedicalCare.Date.Month == month && x.StartTimeMedicalCare.Date.Year == year).GroupBy(x => new { x.Attended }).Select(x => new
                {
                    atendidos = x.Count(s => x.Key.Attended == true),
                    pendientes = x.Count(s => x.Key.Attended == false)

                }).ToArray();
                return Ok(result);
            }
        }

        /// <summary>
        /// Obtiene la lista de citas medicas atendidas según los filtros
        /// </summary>
        /// <param name="did">Identificador del doctor</param>
        /// <param name="month">Mes</param>
        /// <param name="year">Año</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{did}/{month}/{year}/atendidos")]
        public async Task<IActionResult> Attendeds(string did, int month, int year)
        {
            var query = _context.MedicalAppointments.Where(x => x.DoctorId == did)
                .AsQueryable();

            if (month > 0)
                query = query.Where(x => x.StartTimeMedicalCare.Date.Month == month);

            if (year > 0)
                query = query.Where(x => x.StartTimeMedicalCare.Date.Year == year);

            var result = await query
                .Select(x => new
                {
                    fullname = x.User.FullName,
                    code = x.User.UserName,
                    email = x.User.Email,
                    date = x.StartTimeMedicalCare.ToLocalDateFormat(),
                    dateFormat = x.StartTimeMedicalCare,
                    status = x.Attended
                }).OrderByDescending(x => x.dateFormat)
                .ToListAsync();

            return Ok(result);
        }
    }
}
