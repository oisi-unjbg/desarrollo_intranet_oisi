using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Doctor.Models.AbsenceJustificationMedicalAppointmentViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Doctor.Controllers
{
    [Authorize(Roles = 
        ConstantHelpers.ROLES.PSYCHOLOGY + "," +
        ConstantHelpers.ROLES.INFIRMARY + "," +
        ConstantHelpers.ROLES.NUTRITION
        )]
    [Area("Doctor")]
    [Route("doctor/inasistencias-citas")]
    public class AbsenceJustificationMedicalAppointmentController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;

        public AbsenceJustificationMedicalAppointmentController(
            AkdemicContext context,
            UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService
            ) : base(context, userManager)
        {
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get()
        {
            var parameters = _dataTablesService.GetSentParameters();
            var userId = _userManager.GetUserId(User);

            var query = _context.MedicalAppointments.Where(x =>
                !x.Attended
                && (DateTime.UtcNow > x.EndTimeMedicalCare || x.AbsenceJustificationStatus.HasValue)
                && x.DoctorId == userId
                ).AsNoTracking();

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Id,
                    studentFullName = x.User.FullName ?? "-",
                    studentUsername = x.User.UserName ?? "-",
                    startTime = x.StartTimeMedicalCare.ToLocalDateTimeFormat(),
                    endTime = x.EndTimeMedicalCare.ToLocalDateTimeFormat(),
                    //status = !x.AbsenceJustificationStatus.HasValue ? "Sin Justificar" : ConstantHelpers.MEDICAL_APPOINTMENT.ABSENCE_JUSTIFICATION_STATUS.VALUES[x.AbsenceJustificationStatus.Value],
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

        [HttpPost("enviar-justificacion")]
        public async Task<IActionResult> SendJustification(MedicalAppointmentViewModel model)
        {
            var medicalAppointment = await _context.MedicalAppointments.Where(x => x.Id == model.Id).FirstOrDefaultAsync();

            if (medicalAppointment == null)
                return BadRequest("Sucedio un error");

            if (medicalAppointment.AbsenceJustificationStatus.HasValue)
                return BadRequest("Ya se presentó una justificación para la cita médica seleccionada.");

            medicalAppointment.AbsenceJustificationStatus = ConstantHelpers.MEDICAL_APPOINTMENT.ABSENCE_JUSTIFICATION_STATUS.PENDING;
            medicalAppointment.AbsenceJustificationReason = model.Reason;

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> GetReportExcelTemplate()
        {

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return BadRequest("Sucedio un error");

            var data = await _context.MedicalAppointments
                .Where(x => x.DoctorId == user.Id && !x.Attended && x.AbsenceJustificationStatus.HasValue)
                .Select(x => new
                {
                    x.User.PaternalSurname,
                    x.User.MaternalSurname,
                    x.User.Name,
                    x.User.Dni,
                    StartTimeMedicalCare = x.StartTimeMedicalCare.ToLocalDateTimeFormat(),
                    EndTimeMedicalCare = x.EndTimeMedicalCare.ToLocalDateTimeFormat(),
                    x.AbsenceJustificationReason,
                    AbsenceJustificationStatus = ConstantHelpers.MEDICAL_APPOINTMENT.ABSENCE_JUSTIFICATION_STATUS.VALUES.ContainsKey(x.AbsenceJustificationStatus.Value) ?
                        ConstantHelpers.MEDICAL_APPOINTMENT.ABSENCE_JUSTIFICATION_STATUS.VALUES[x.AbsenceJustificationStatus.Value] : ""
                })
                .ToListAsync();


            var dt = new DataTable();

            dt.TableName = "InasistenciasJustificadas";

            dt.Columns.Add("Paterno");
            dt.Columns.Add("Materno");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Fecha y Hora de Inicio");
            dt.Columns.Add("Fecha y Hora de Fin");
            dt.Columns.Add("Estado de Justificación");
            dt.Columns.Add("Motivo de Inasistencia");

            foreach (var item in data)
            {
                dt.Rows.Add(item.PaternalSurname, item.MaternalSurname, item.Name, item.StartTimeMedicalCare, item.EndTimeMedicalCare, item.AbsenceJustificationStatus, item.AbsenceJustificationReason);
            }
            dt.AcceptChanges();

            string fileName = "ReporteInasistenciasJustificadas.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
