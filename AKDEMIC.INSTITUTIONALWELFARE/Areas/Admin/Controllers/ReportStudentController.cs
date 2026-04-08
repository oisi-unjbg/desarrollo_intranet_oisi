using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{
    [Authorize(Roles =
    ConstantHelpers.ROLES.SUPERADMIN + "," +
    ConstantHelpers.ROLES.SOCIAL_SERVICE + "," +
    ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE
    )]
    [Area("Admin")]
    [Route("reporte/estudiantes")]
    public class ReportStudentController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IStudentService _studentService;
        private readonly AkdemicContext _context;

        public ReportStudentController(
            IDataTablesService dataTablesService,
            IStudentService studentService,
            AkdemicContext context
            )
        {
            _dataTablesService = dataTablesService;
            _studentService = studentService;
            _context = context;
        }

        [HttpGet("por-modalidad")]
        public IActionResult StudentsByAdmissionType()
            => View();

        [HttpGet("get-por-modalidad")]
        public async Task<IActionResult> GetStudentsByModalityDatatable(Guid? careerId, Guid? admissionTypeId, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentsDatatable(parameters, search, careerId: careerId, admissionTypeId: admissionTypeId);
            return Ok(result);
        }

        [HttpGet("por-modalidad-excel")]
        public async Task<IActionResult> GetStudentsByModalityExcel(Guid? careerId, Guid? admissionTypeId)
        {
            var query = _context.Students.AsNoTracking();

            if (careerId.HasValue && careerId != Guid.Empty)
                query = query.Where(x => x.CareerId == careerId);

            if (admissionTypeId.HasValue && admissionTypeId != Guid.Empty)
                query = query.Where(x => x.AdmissionTypeId == admissionTypeId);

            var students = await query
                .Select(x => new
                {
                    x.User.UserName,
                    x.User.FullName,
                    x.User.Document,
                    admissionTerm = x.AdmissionTerm.Name,
                    admissionType = x.AdmissionType.Name,
                    career = x.Career.Name
                })
                .ToListAsync();

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código de alumno");
            dt.Columns.Add("Nombre de alumno");
            dt.Columns.Add("DNI");
            dt.Columns.Add("Periodo de ingreso");
            dt.Columns.Add("Modalidad de ingreso");
            dt.Columns.Add("Escuela profesional");

            foreach (var item in students)
                dt.Rows.Add(item.UserName, item.FullName, item.Document, item.admissionTerm, item.admissionType, item.career);

            dt.AcceptChanges();

            //var img = Path.Combine(_webHostEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Reporte de alumnos.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Listado de alumnos", null);
                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
