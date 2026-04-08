using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
//using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.BANK_COLLECTION)]
    [Area("Admin")]
    [Route("admin/exportar-banco")]
    public class ExportBankFileController : BaseController
    {
        private readonly IConfigurationService _configurationService;
        private readonly AkdemicContext _context;

        public ExportBankFileController(AkdemicContext context, IConfigurationService configurationService) : base()
        {
            _context = context;
            _configurationService = configurationService;
        }
        /// <summary>
        /// Vista principal de la gestión de exportación de deudas pendientes en formato para bancos
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Genera el archivo .txt con la información de las deudas pendientes del periodo actual para su uso en bancos
        /// </summary>
        /// <returns>Archivo txt</returns>
        [HttpGet("exportar-nacion")]
        public async Task<IActionResult> GenerateNationalBankFile()
        {
            var entityCode = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.ENTITY_CODE);
            if (string.IsNullOrEmpty(entityCode))
            {
                ErrorToastMessage("Debe configurar el código de la entidad");
                return RedirectToAction("Index");
            }

            var pendingPayments = await _context.Payments
                .Where(x => x.Status == ConstantHelpers.PAYMENT.STATUS.PENDING
                && x.ConceptId.HasValue
                && x.TermId.HasValue
                && x.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE
                && !string.IsNullOrEmpty(x.Concept.BankCode))
                .Select(x => new
                {
                    x.User.UserName,
                    x.Concept.BankCode,
                    x.IssueDate,
                    x.Total,
                    FullName = string.IsNullOrEmpty(x.User.FullName) ? string.Empty : x.User.FullName,
                    x.Description,
                    x.Term.EndDate
                }).ToListAsync();

            var builder = new StringBuilder();

            foreach (var item in pendingPayments)
            {
                var line = "";

                line += $"{entityCode.PadLeft(4, '0').Substring(0, 4)}";
                var numericUser = new string(item.UserName.Where(char.IsDigit).ToArray());
                line += $"{numericUser.PadLeft(12, '0').Substring(0, 12)}";

                line += $"{item.BankCode.PadLeft(4, '0').Substring(0, 4)}";

                line += $"{item.EndDate:yyyyMMdd}";

                line += "SOL";

                line += $"{item.Total.ToString("F2").Replace(".", string.Empty).PadLeft(15, '0').Substring(0, 15)}";

                var name = Encoding.ASCII.GetString(Encoding.ASCII.GetBytes(item.FullName));
                line += $"{name.Normalize().Replace('?', ' ').PadRight(30, ' ').Substring(0, 30)}";

                line += $"0"; //GTASA
                line += $"000000000000000"; //FACTOR MORA
                line += $"000000000000000"; //FACTOR COMP
                line += $"000000000000000000000"; //FILLER

                builder.AppendLine(line);
                //builder.
            }
            return File(Encoding.UTF8.GetBytes(builder.ToString()), "text/plain", $"{DateTime.Now:yyyyMMdd} - Batch Banco.txt");

            //using (var ms = new MemoryStream())
            //{
            //    var tw = new StreamWriter(ms);             

            //    foreach (var item in pendingPayments)
            //    {
            //        var line = "";

            //        line += $"{entityCode,4}";
            //        var numericUser = new string(item.UserName.Where(char.IsDigit).ToArray());
            //        line += $"{numericUser,12}";

            //        line += $"{item.BankCode,4}";
            //        line += $"{item.EndDate:yyyyMMdd}";
            //        line += "SOL";

            //        line += $"{item.Total,15:F}";
            //        line += $"{item.FullName,30}";

            //        line += $"{" ",1}"; //GTASA
            //        line += $"{" ",15}"; //FACTOR MORA
            //        line += $"{" ",15}"; //FACTOR COMP
            //        line += $"{item.Description,21}"; //FILLER

            //        await tw.WriteLineAsync(line);
            //    }

            //    //tw.Flush();
            //    return File(ms, "text/plain", "foo.txt");
            //}
        }

        /// <summary>
        /// Genera el archivo .txt con la información de las deudas pendientes del periodo actual para su uso en bancos
        /// </summary>
        /// <returns>Archivo txt</returns>
        [HttpGet("exportar-sullana")]
        public async Task<IActionResult> GenerateSullanaBankFile()
        {
            var pendingPayments = await _context.Payments
                .Where(x => x.Status == ConstantHelpers.PAYMENT.STATUS.PENDING && x.ConceptId.HasValue && x.TermId.HasValue && x.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE)
                .Select(x => new
                {
                    x.User.UserName,
                    x.IssueDate,
                    x.Total,
                    FullName = string.IsNullOrEmpty(x.User.FullName) ? string.Empty : x.User.FullName,
                    x.Description,
                    x.Term.EndDate
                }).ToListAsync();

            var builder = new StringBuilder();

            //cabecera
            var headLine = "";
            headLine += "00";
            var companyAccount = "1006331";
            headLine += companyAccount.PadRight(18, ' ').Substring(0, 18);
            headLine += GeneralHelpers.GetInstitutionName().ToUpper().PadRight(30, ' ').Substring(0, 30);
            headLine += "MATRICULAS".PadRight(20, ' ').Substring(0, 20);
            headLine += $"{DateTime.UtcNow.ToDefaultTimeZone():yyyyMMdd}";//fecha de envio
            headLine += $"{DateTime.UtcNow.ToDefaultTimeZone():yyyyMMdd}";//fecha de proceso
            headLine += "N";
            headLine += pendingPayments.Count.ToString().PadLeft(6, '0');
            headLine += $"{pendingPayments.Sum(x => x.Total).ToString("F2").Replace(".", string.Empty).PadLeft(10, '0').Substring(0, 10)}";
            builder.AppendLine(headLine);

            foreach (var item in pendingPayments)
            {
                var line = "";
                line += "01";
                line += companyAccount.PadRight(18, ' ').Substring(0, 18);
                line += $"{item.UserName.PadLeft(15, '0').Substring(0, 15)}";

                var name = Encoding.ASCII.GetString(Encoding.ASCII.GetBytes(item.FullName));
                line += $"{name.Normalize().ToUpper().Replace('?', ' ').PadRight(30, ' ').Substring(0, 30)}";

                var description = Encoding.ASCII.GetString(Encoding.ASCII.GetBytes(item.Description));
                line += $"{description.Normalize().ToUpper().Replace('?', ' ').PadRight(20, ' ').Substring(0, 20)}";

                line += $"{item.IssueDate.ToDefaultTimeZone():yyyyMMdd}";
                line += $"{item.IssueDate.ToDefaultTimeZone().AddDays(10):yyyyMMdd}";

                line += "01";

                line += $"{item.Total.ToString("F2").Replace(".", string.Empty).PadLeft(10, '0').Substring(0, 10)}";
                line += "N";
                line += $"{item.Total.ToString("F2").Replace(".", string.Empty).PadLeft(10, '0').Substring(0, 10)}";
                line += " ";

                builder.AppendLine(line);
            }

            return File(Encoding.UTF8.GetBytes(builder.ToString()), "text/plain", $"{DateTime.Now:yyyyMMdd} - Batch Sullana.txt");
        }

        /// <summary>
        /// Genera el archivo .txt con la información de las deudas pendientes del periodo actual para su uso en bancos
        /// </summary>
        /// <returns>Archivo txt</returns>
        [HttpGet("exportar-estudiantes-nacion")]
        public async Task<IActionResult> GenerateStudentNationalBankFile()
        {
            var entityCode = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.ENTITY_CODE);
            if (string.IsNullOrEmpty(entityCode))
            {
                ErrorToastMessage("Debe configurar el código de la entidad");
                return RedirectToAction("Index");
            }

            var students = await _context.Students
                .Select(x => new
                {
                    x.User.UserName,
                    PaternalSurname = string.IsNullOrEmpty(x.User.PaternalSurname) ? string.Empty : x.User.PaternalSurname,
                    MaternalSurname = string.IsNullOrEmpty(x.User.MaternalSurname) ? string.Empty : x.User.MaternalSurname,
                    Name = string.IsNullOrEmpty(x.User.Name) ? string.Empty : x.User.Name,
                    Campus = x.Campus.Code,
                    x.Status
                }).ToListAsync();

            var builder = new StringBuilder();

            foreach (var item in students)
            {
                var line = "";

                line += $"{entityCode.PadLeft(3, '0').Substring(0, 3)}";
                //line += $"001";

                var numericUser = new string(item.UserName.Where(char.IsDigit).ToArray());
                line += $"{numericUser.PadRight(15, ' ').Substring(0, 15)}";

                line += $"{item.PaternalSurname.ToUpper().PadRight(30, ' ').Substring(0, 30)}";
                line += $"{item.MaternalSurname.ToUpper().PadRight(30, ' ').Substring(0, 30)}";
                line += $"{item.Name.ToUpper().PadRight(40, ' ').Substring(0, 40)}";

                line += $"  ";
                line += $"00010001";
                line += $"0001";
                line += $"{item.Campus}";
                line += $"1";

                builder.AppendLine(line);
            }
            return File(Encoding.UTF8.GetBytes(builder.ToString()), "text/plain", $"{entityCode}{DateTime.Now:yyyyMMdd}A.ing");
        }

        [HttpGet("exportar-tarifario-nacion")]
        public async Task<IActionResult> GenerateConceptNationalBankFile()
        {
            var entityCode = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.ENTITY_CODE);
            if (string.IsNullOrEmpty(entityCode))
            {
                ErrorToastMessage("Debe configurar el código de la entidad");
                return RedirectToAction("Index");
            }

            var students = await _context.Concepts
                .Where(x => x.IsEnabled)
                .Select(x => new
                {
                    x.Code,
                    x.Amount,
                    CurrentAccount = x.CurrentAccount.Code
                }).ToListAsync();

            var builder = new StringBuilder();

            foreach (var item in students)
            {
                var line = "";

                line += $"{entityCode.PadLeft(3, '0').Substring(0, 3)}"; // cod unidad ejecutora
                line += $"{item.Code.PadLeft(8, '0').Substring(0, 8)}";
                line += $"01"; // tipo de persona 01 alumno regular
                line += $"00010001"; // situacion regular del estudiante
                line += $"{item.Amount.ToString("F2").Replace(".", string.Empty).PadLeft(13, '0').Substring(0, 13)}";
                line += $"1"; // condicion vigente
                line += $"01"; //cod sede
                line += $"{item.CurrentAccount.PadLeft(10, '0').Substring(0, 10)}"; ;
                line += $"0"; // se aceptan pagos parciales

                builder.AppendLine(line);
            }
            return File(Encoding.UTF8.GetBytes(builder.ToString()), "text/plain", $"{entityCode}{DateTime.Now:yyyyMMdd}T.ing");
        }

        [HttpGet("exportar-caja-huancayo")]
        public async Task<IActionResult> GenerateCajaHuancayoBankFile()
        {
            var pendingPayments = await _context.Payments
                .Where(x => x.Status == ConstantHelpers.PAYMENT.STATUS.PENDING && (x.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT || x.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT)
                && x.TermId.HasValue && x.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE)
                .Select(x => new
                {
                    x.User.UserName,
                    x.User.Document,
                    x.User.PaternalSurname,
                    x.User.MaternalSurname,
                    x.User.Name,
                    x.User.FullName,
                    x.User.Address,
                    x.Total,
                    x.IssueDate,
                    x.Term.EndDate
                }).ToListAsync();

            var students = pendingPayments
                .GroupBy(x => x.UserName)
                .Select(x => new
                {
                    x.First().UserName,
                    x.First().Document,
                    x.First().PaternalSurname,
                    x.First().MaternalSurname,
                    x.First().Name,
                    x.First().FullName,
                    x.First().Address,
                    Total = x.Sum(y => y.Total),
                    x.First().IssueDate,
                    x.First().EndDate
                })
                .OrderBy(x => x.FullName)
                .ToList();

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código de Cliente de la Empresa");
            dt.Columns.Add("Código de Documento de Cobranza (N° de recibo) Opcional");
            dt.Columns.Add("Número de Documento de Identidad");
            dt.Columns.Add("Apellido Paterno");
            dt.Columns.Add("Apellido Materno");
            dt.Columns.Add("Nombres");
            dt.Columns.Add("Nombre del Cliente");
            dt.Columns.Add("Domicilio del Cliente");
            dt.Columns.Add("Código de Moneda (1 Soles, 2 Dólares)");
            dt.Columns.Add("Total de Cobro por Concepto");
            dt.Columns.Add("Prioridad de Pago (Por defecto 1)");
            dt.Columns.Add("Periodo de Pago (AAAAMM)");
            dt.Columns.Add("Fecha de Vencimiento de Pago (DD/MM/YYYY)");
            dt.Columns.Add("Tipo de Mora por Día (F Fijo, P Porcentual)");
            dt.Columns.Add("Valor de Mora por Día");

            foreach (var item in students)
            {
                var userCode = item.UserName.Contains("alumno") ? item.UserName : item.UserName.Substring(0, item.UserName.Length - 1);
                var paternalSurname = item.PaternalSurname.ToUpper().RemoveDiacritics();
                var paymentPeriod = item.IssueDate.ToDefaultTimeZone().ToString("yyyyMM");
                var dueDate = item.EndDate.ToLocalDateFormat();

                dt.Rows.Add(userCode, "", item.Document, string.IsNullOrEmpty(item.PaternalSurname) ? "" : item.PaternalSurname.ToUpper().RemoveDiacritics(),
                    string.IsNullOrEmpty(item.MaternalSurname) ? "" : item.MaternalSurname.ToUpper().RemoveDiacritics(), string.IsNullOrEmpty(item.Name) ? "" : item.Name.ToUpper().RemoveDiacritics(),
                    string.IsNullOrEmpty(item.FullName) ? "" : item.FullName.ToUpper().RemoveDiacritics(),
                    "", 1, item.Total, 1, paymentPeriod, dueDate, "F", 0);
            }

            dt.AcceptChanges();

            var fileName = $"{DateTime.UtcNow.ToDefaultTimeZone():yyyyMMdd} - Batch Huancayo.xlsx";

            using (var wb = new XLWorkbook())
            {

                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);

                ws.Table(dt.TableName).Theme = XLTableTheme.TableStyleMedium10;

                ws.AddHeaderToWorkSheet("ARCHIVO DE RECAUDO", null, 15);

                ws.Column(1).Width = 16.14;
                ws.Column(2).Width = 17;
                ws.Column(3).Width = 17.86;
                ws.Column(4).Width = 20;
                ws.Column(5).Width = 20;
                ws.Column(6).Width = 12;
                ws.Column(7).Width = 20;
                ws.Column(8).Width = 20;
                ws.Column(9).Width = 9.71;
                ws.Column(10).Width = 15.71;
                ws.Column(11).Width = 12.57;
                ws.Column(12).Width = 12.71;
                ws.Column(13).Width = 14.71;
                ws.Column(14).Width = 13.29;
                ws.Column(15).Width = 12.86;

                ws.Row(6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Row(6).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Row(6).Style.Alignment.WrapText = true;

                ws.Range("A6:O6").Style.Fill.BackgroundColor = XLColor.FromArgb(223, 41, 11);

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
