using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.PsychologicalDiagnosticViewModels;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.CORE.Structs;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE + "," + ConstantHelpers.ROLES.PSYCHOLOGY)]
    [Area("Welfare")]
    [Route("welfare/reporte-usuarios-tipo-diagnostico")]
    public class ReportUserDiagnosticsController : BaseController
    {
        private readonly IPsychologicalDiagnosticService _psychologicalDiagnosticService;

        public ReportUserDiagnosticsController(
            AkdemicContext context,
            IDataTablesService dataTablesService,
            IPsychologicalDiagnosticService psychologicalDiagnosticService
            ) : base(context, dataTablesService)
        {
            _psychologicalDiagnosticService = psychologicalDiagnosticService;
        }
        /// <summary>
        /// obtiene la vista inicial del reporte de estudiantes por tipo de diagnostico
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de los diagnosticos psicologicos registrados
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("detalle")]
        public async Task<IActionResult> ReportByDiagnostic(string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var query = _context.PsychologicRecordDiagnostics
                .AsNoTracking();

            if (!string.IsNullOrEmpty(searchValue))
            {
                var trimSearch = searchValue.Trim().ToUpper();
                query = query.Where(x => x.PsychologicalDiagnostic.Description.ToUpper().Contains(trimSearch));
            }

            var data = await query
                .Select(x => new
                {
                    x.PsychologicalDiagnosticId,
                    x.PsychologicalDiagnostic.Description,
                    x.PsychologicalRecord.MedicalAppointment.UserId,
                    x.PsychologicalRecord.MedicalAppointment.User.UserName,
                    x.PsychologicalRecord.MedicalAppointment.User.FullName,
                })
                .Distinct()
                .ToListAsync();

            var result = data
                .GroupBy(x => new { x.PsychologicalDiagnosticId, x.Description })
                .Select(x => new
                {
                    Name = x.Key.Description,
                    Count = x.Count()
                })
                .ToList();

            var totalRecord = result.Count;


            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = result,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = totalRecord,
                RecordsTotal = totalRecord
            });
        }

        /// <summary>
        /// Obtiene una lista de los usuarios por diagnostico
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("usuarios-por-diagnostico")]
        public async Task<IActionResult> ReportByDiagnosticUsersDetail(string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var query = _context.PsychologicRecordDiagnostics
                .AsNoTracking();

            if (!string.IsNullOrEmpty(searchValue))
            {
                var trimSearch = searchValue.Trim().ToUpper();
                query = query.Where(x => x.PsychologicalDiagnostic.Description.ToUpper().Contains(trimSearch) ||
                            x.PsychologicalRecord.MedicalAppointment.User.UserName.ToUpper().Contains(trimSearch) ||
                            x.PsychologicalRecord.MedicalAppointment.User.FullName.ToUpper().Contains(trimSearch) ||
                            x.PsychologicalRecord.MedicalAppointment.User.Email.ToUpper().Contains(trimSearch));
            }

            var data = await query
                .Select(x => new
                {
                    x.PsychologicalDiagnosticId,
                    x.PsychologicalDiagnostic.Description,
                    x.PsychologicalRecord.MedicalAppointment.User.UserName,
                    x.PsychologicalRecord.MedicalAppointment.User.FullName,
                    x.PsychologicalRecord.MedicalAppointment.User.Email
                })
                .Distinct()
                .ToListAsync();

            var totalRecord = data.Count;

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = totalRecord,
                RecordsTotal = totalRecord
            });
        }
    }
}
