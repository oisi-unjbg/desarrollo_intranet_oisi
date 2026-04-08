
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{
    [Authorize(Roles =
    ConstantHelpers.ROLES.SUPERADMIN + "," +
    ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE
    )]
    [Area("Admin")]
    [Route("admin/justificacion-inasistencia")]
    public class AbsenceJustificationMedicalAppointmentController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly IDataTablesService _dataTablesService;

        public AbsenceJustificationMedicalAppointmentController(
            AkdemicContext context,
            IDataTablesService dataTablesService
            )
        {
            _context = context;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var parameters = _dataTablesService.GetSentParameters();


            var query = _context.MedicalAppointments.Where(x =>
                !x.Attended && (DateTime.UtcNow > x.StartTimeMedicalCare || x.AbsenceJustificationStatus.HasValue)
                ).AsNoTracking();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.Doctor.FullName.ToLower().Contains(search.Trim().ToLower()) || x.Doctor.UserName.ToLower().Contains(search.Trim().ToLower()));

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Id,
                    doctorUserName = x.Doctor.UserName,
                    doctorFullName = x.Doctor.FullName,
                    studentFullName = x.User.FullName ?? "-",
                    studentUsername = x.User.UserName ?? "-",
                    startTime = x.StartTimeMedicalCare.ToLocalDateTimeFormat(),
                    endTime = x.EndTimeMedicalCare.ToLocalDateTimeFormat(),
                    status = x.AbsenceJustificationStatus
                })
                .ToListAsync();

            var recordsTotal = data.Count;

            return Ok(new
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

        [HttpPost("justificacion-aceptar")]
        public async Task<IActionResult> AcceptJustification(Guid id)
        {
            var entity = await _context.MedicalAppointments.Where(x => x.Id == id).FirstOrDefaultAsync();

            if (
                entity.AbsenceJustificationStatus != ConstantHelpers.MEDICAL_APPOINTMENT.ABSENCE_JUSTIFICATION_STATUS.PENDING
                )
            {
                return BadRequest("La solicitud ya ha sido respondida..");
            }

            entity.AbsenceJustificationStatus = ConstantHelpers.MEDICAL_APPOINTMENT.ABSENCE_JUSTIFICATION_STATUS.JUSTIFIED;

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("justificacion-denegar")]
        public async Task<IActionResult> DenyJustification(Guid id)
        {
            var entity = await _context.MedicalAppointments.Where(x => x.Id == id).FirstOrDefaultAsync();

            if (
                entity.AbsenceJustificationStatus != ConstantHelpers.MEDICAL_APPOINTMENT.ABSENCE_JUSTIFICATION_STATUS.PENDING
                )
            {
                return BadRequest("La solicitud ya ha sido respondida..");
            }

            entity.AbsenceJustificationStatus = ConstantHelpers.MEDICAL_APPOINTMENT.ABSENCE_JUSTIFICATION_STATUS.JUSTIFICATION_DENIED;

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
