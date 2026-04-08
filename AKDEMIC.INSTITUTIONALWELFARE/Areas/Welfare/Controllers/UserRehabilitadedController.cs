using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE + "," + ConstantHelpers.ROLES.PSYCHOLOGY)]
    [Area("Welfare")]
    [Route("welfare/reporte-usuarios-rehabilitados")]
    public class UserRehabilitadedController : BaseController
    {
        public UserRehabilitadedController(
            AkdemicContext context,
            UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService) : base(context, userManager, dataTablesService)
        {
        }

        /// <summary>
        /// Obtiene la vista inicial del reporte de usuarios rehabilitados
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la informacion para el grafico del reporte de los registros psicologicos
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("chart")]
        public async Task<IActionResult> GetChartReport()
        {
            var userId = _userManager.GetUserId(User);

            var query = _context.PsychologicalRecords
                .Where(x => x.MedicalAppointment.Attended)
                .OrderByDescending(x => x.MedicalAppointment.StartTimeMedicalCare)
                .AsQueryable();

            if (User.IsInRole(ConstantHelpers.ROLES.PSYCHOLOGY))
            {
                query = query.Where(x => x.MedicalAppointment.DoctorId == userId);
            }

            var data = await query
                .Select(x => new
                {
                    x.MedicalAppointment.UserId,
                    x.MedicalAppointment.StartTimeMedicalCare,
                    isrehabilitaded = x.Isrehabilitated
                })
                .ToListAsync();

            var group = data
                .OrderByDescending(x => x.StartTimeMedicalCare)
                .GroupBy(x => x.UserId)
                .Select(x => new
                {
                    isrehabilitaded = x.Select(y => y.isrehabilitaded).FirstOrDefault()
                })
                .ToList();


            var rehabilitated = group
                .Count(y => y.isrehabilitaded);
            var notrehabilitated = group
                .Count(y => !y.isrehabilitaded);

            var result = new List<object>
            {
                new {
                    rehabilitadedname = "Rehabilitados",
                    rehabilitadeds = rehabilitated,
                    norehabilitadedname = "Por rehabilitar",
                    norehabilitadeds = notrehabilitated
                }
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista del detalle de los registros psicologicos en bienestar
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("detalle")]
        public async Task<IActionResult> Details()
        {
            var parameter = _dataTablesService.GetSentParameters();
            var userId = _userManager.GetUserId(User);

            var query = _context.PsychologicalRecords
                .Where(x => x.MedicalAppointment.Attended)
                .OrderByDescending(x => x.MedicalAppointment.StartTimeMedicalCare)
                .AsQueryable();

            if (User.IsInRole(ConstantHelpers.ROLES.PSYCHOLOGY))
            {
                query = query.Where(x => x.MedicalAppointment.DoctorId == userId);
            }

            var result = await query
                  .Select(x => new
                  {
                      x.MedicalAppointment.UserId,
                      x.MedicalAppointment.StartTimeMedicalCare,
                      name = x.MedicalAppointment.User.FullName,
                      code = x.MedicalAppointment.User.UserName,
                      email = x.MedicalAppointment.User.Email,
                      isrehabilitaded = x.Isrehabilitated
                  })
                  .ToListAsync();

            var group = result
                .OrderByDescending(x => x.StartTimeMedicalCare)
                .GroupBy(x => x.UserId)
                .Select(x => new
                {
                    name = x.Select(y => y.name).FirstOrDefault(),
                    code = x.Select(y => y.code).FirstOrDefault(),
                    email = x.Select(y => y.email).FirstOrDefault(),
                    isrehabilitaded = x.Select(y => y.isrehabilitaded).FirstOrDefault()
                })
                .ToList();

            int recordsFiltered = group.Count();

            var data = group
                .Skip(parameter.PagingFirstRecord)
                .Take(parameter.RecordsPerDraw)
                .ToList();

            int recordsTotal = data.Count;

            return Ok(new
            {
                Data = data,
                DrawCounter = parameter.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }
    }
}
