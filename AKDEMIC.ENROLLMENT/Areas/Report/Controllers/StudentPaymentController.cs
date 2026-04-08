// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.CORE.Extensions;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
    [Area("Report")]
    [Route("reporte/estudiantes-adeudos")]
    public class StudentPaymentController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly IPaymentService _paymentService;

        public StudentPaymentController(IDataTablesService dataTablesService,
            IStudentService studentService,
            IPaymentService paymentService) : base(dataTablesService)
        {
            _studentService = studentService;
            _paymentService = paymentService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> GetDatatable(Guid termId, byte type = 0)
        {
            if (termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null) term = await _termService.GetLastTerm();

                termId = term != null ? term.Id : Guid.Empty;
            }

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentPendingPaymentDatatable(sentParameters, termId, type);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de deudas de matrícula de un estudiante
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="studentId">Id del estudiante</param>
        /// <returns>Lista de deudas de matrícula</returns>
        [HttpGet("deudas/get")]
        public async Task<IActionResult> GetStudentDebts(Guid termId, Guid studentId, byte? type)
        {
            if (termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null) term = await _termService.GetLastTerm();

                termId = term != null ? term.Id : Guid.Empty;
            }

            var student = await _studentService.Get(studentId);
            var payments = await _paymentService.GetAllByUser(student.UserId);

            payments = payments.Where(x => x.Status == ConstantHelpers.PAYMENT.STATUS.PENDING).ToList();

            if (type.HasValue && type > 0)
                payments = payments.Where(x => x.Type == type).ToList();

            var result = payments
                .Select(x => new
                {
                    type = ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[x.Type],
                    description = x.Description,
                    status = x.PaymentDate.HasValue ? "Pagado" : "Por pagar",
                    total = x.Total
                })
                .ToList();

            return Ok(result);
        }

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> ExcelReport(Guid termId, byte type = 0)
        {
            var students = await _studentService.GetStudentPendingPaymentData(termId, type);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Nombre completo");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Plan");
            dt.Columns.Add("Deuda");

            foreach (var item in students.OrderBy(x => x.Career).ThenBy(x => x.Name).ToList())
                dt.Rows.Add(item.Code, item.Name, item.Career, item.Curriculum, item.Total);

            dt.AcceptChanges();

            var fileName = $"Reporte de Deudas.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Estudiantes con Deudas Pendientes", null, 5);
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
