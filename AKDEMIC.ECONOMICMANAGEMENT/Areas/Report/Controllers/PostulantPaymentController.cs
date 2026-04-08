// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.TREASURY + "," + ConstantHelpers.ROLES.TREASURY_OPERATOR)]
    [Area("Report")]
    [Route("reportes/pagos-postulantes")]
    public class PostulantPaymentController : BaseController
    {
        private readonly IPaymentService _paymentService;

        public PostulantPaymentController(IDataTablesService dataTablesService,
            IPaymentService paymentService) : base(dataTablesService)
        {
            _paymentService = paymentService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid applicationTermId, Guid? careerId, Guid? admissionTypeId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _paymentService.GetPostulantPaymentDatatable(parameters, applicationTermId, careerId, admissionTypeId);

            return Ok(result);
        }

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> ExcelReport(Guid applicationTermId, Guid? careerId, Guid? admissionTypeId)
        {
            var data = await _paymentService.GetPostulantPaymentData(applicationTermId, careerId, admissionTypeId);

            var dt = new DataTable
            {
                TableName = "Pagos Postulantes"
            };

            dt.Columns.Add("Documento");
            dt.Columns.Add("Nombre completo");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Proceso de Admisión");
            dt.Columns.Add("Tipo de Admisión");
            dt.Columns.Add("Concepto");
            dt.Columns.Add("Total");
            dt.Columns.Add("Fecha");
            dt.Columns.Add("Recibo");

            foreach (var item in data)
                dt.Rows.Add(item.Document, item.FullName, item.Career, item.ApplicationTerm, item.AdmissionType, item.Description, item.Total, item.PaymentDate, item.Invoice);

            dt.AcceptChanges();
            var fileName = $"Pagos Postulantes.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Reporte de Pagos de Postulantes", null, 9);
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
