using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.UnitReportViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{
    [Authorize(Roles = 
        ConstantHelpers.ROLES.SUPERADMIN + "," + 
        ConstantHelpers.ROLES.SOCIAL_SERVICE + "," +
        ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE)]
    [Area("Admin")]
    [Route("admin/reporte-unidades")]
    public class UnitReportController : BaseController
    {
        private readonly ITermService _termService;

        public UnitReportController(AkdemicContext context,
            ITermService termService,
            IDataTablesService dataTablesService) : base(context, dataTablesService)
        {
            _termService = termService;
        }

        /// <summary>
        /// Obtiene la vista inicial del reporte de unidades
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la lista de los doctores por especialidad
        /// </summary>
        /// <param name="unit">Identificador de la especialidad de doctor</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetUserUnits(string unit = null, string search = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            Expression<Func<ApplicationUser, dynamic>> orderByPredicate = null;

            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.UserName); break;
                case "1":
                    orderByPredicate = ((x) => x.FullName); break;
                case "3":
                    orderByPredicate = ((x) => x.UserMedicalAppointments.Count()); break;
                default:
                    orderByPredicate = ((x) => x.FullName); break;
            }

            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            var query = _context.Users.Where(y => y.UserRoles.Any(y=>y.Role.Name == ConstantHelpers.ROLES.INFIRMARY || y.Role.Name == ConstantHelpers.ROLES.NUTRITION || y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY)).AsNoTracking();

            if (!string.IsNullOrEmpty(unit))
                query = query.Where(x => x.UserRoles.Any(y=>y.RoleId == unit));

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.FullName.ToLower().Contains(search.Trim().ToLower())
                    || x.UserName.ToUpper().Contains(search.Trim()));

            int recordsFiltered = await query.CountAsync();

            query = query.AsQueryable();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .Select(x => new
                {
                    id = x.Id,
                    code = x.UserName,
                    name = x.FullName,
                    unit = string.Join(", ", x.UserRoles
                        .Where(y => y.Role.Name == ConstantHelpers.ROLES.NUTRITION || y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY || y.Role.Name == ConstantHelpers.ROLES.INFIRMARY)
                        .Select(y => y.Role.Name)),
                    attentd = x.UserMedicalAppointments.Where(u => u.Attended).Count()
                })
                .ToListAsync();

            int recordsTotal = data.Count;

            var result = new
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle de doctor y su especialidad
        /// </summary>
        /// <param name="id">Identificador del doctor</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> DetailUserUnit(string id)
        {
            var doctor = await _context.Users.Include(x => x.UserRoles).ThenInclude(y=>y.Role).Where(x => x.Id == id).FirstOrDefaultAsync();
            var model = new UserUnitViewModel
            {
                Id = doctor.Id,
                Name = doctor.FullName,
                //SpecialtyId = doctor.DoctorSpecialtyId,
                SpecialtyName = string.Join(", ",doctor.UserRoles
                        .Where(y => y.Role.Name == ConstantHelpers.ROLES.NUTRITION || y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY || y.Role.Name == ConstantHelpers.ROLES.INFIRMARY)
                        .Select(y => y.Role.Name))
            };
            return View(model);
        }
        /// <summary>
        /// Obtiene el detalle del doctor y sus datos de especialidad
        /// </summary>
        /// <param name="id">Identificador del doctor</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/detalle/get")]
        public async Task<IActionResult> GetDetailUserUnit(string id)
        {
            //var doctor = await _context.Doctors.Include(x => x.DoctorSpecialty).Include(x => x.User).Where(x => x.Id == id).FirstOrDefaultAsync();
            var result = await _context.MedicalAppointments
                .Where(x => x.DoctorId == id && x.Attended == true)
                .Select(x => new
                {
                    id = x.Id,
                    code = x.User.UserName,
                    name = x.User.FullName,
                    email = x.User.Email,
                    date = x.StartTimeMedicalCare.ToShortDateString(),
                    psychologicalid = x.PsychologicalRecord.Id,
                    specialty = string.Join(", ", x.Doctor.UserRoles
                            .Where(y => y.Role.Name == ConstantHelpers.ROLES.NUTRITION || y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY || y.Role.Name == ConstantHelpers.ROLES.INFIRMARY)
                            .Select(y => y.Role.Name))
                }).ToListAsync();
            return Ok(result);
        }
    }
}
