// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Data;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Google.Apis.Drive.v3.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;
using Microsoft.Extensions.Caching.Memory;
using AKDEMIC.ECONOMICMANAGEMENT.ViewModels.ContasoftApiModels;

namespace AKDEMIC.ECONOMICMANAGEMENT.Controllers
{
    [Route("jobs")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN)]
    public class JobController : BaseController
    {
        private readonly IMemoryCache _memoryCache;

        private readonly AkdemicContext _context;
        public JobController(AkdemicContext context,
            IMemoryCache memoryCache)
        {
            _context = context;
            _memoryCache = memoryCache;
        }

        [HttpGet("carga-excel/pagos-realizados")]
        public IActionResult UploadOldPaymentsExcel()
        {
            return View();
        }

        [HttpPost("carga-excel/pagos-realizados")]
        public async Task<IActionResult> UploadOldPaymentsExcel(IFormFile file)
        {
            var textError = "";

            var users = await _context.Users
                .Select(x => new
                {
                    x.Id,
                    x.Document,
                    x.FullName,
                    x.UserName
                })
                .ToListAsync();

            var externalUsers = await _context.ExternalUsers
                .ToListAsync();

            var concepts = await _context.Concepts
                .Select(x => new
                {
                    x.Id,
                    x.Code,
                    x.Description,
                    Classifier = x.Classifier.Code,
                    x.IsTaxed,
                    x.CurrentAccountId,
                    x.DependencyId,
                    x.IsDividedAmount,
                    ConceptDistributionDetails = x.ConceptDistribution.ConceptDistributionDetails.ToList(),
                    ConceptDistribution = x.ConceptDistributionId.HasValue ? x.ConceptDistribution.Name : ""
                })
                .ToListAsync();

            var pettyCashes = await _context.PettyCash
                .Select(x => new
                {
                    x.Id,
                    x.UserId,
                    x.InitialDate
                })
                .ToListAsync();


            var invoices = await _context.Invoices
                .Include(x => x.InvoiceDetails)
                .ToListAsync();

            var newExternalUsers = new List<ExternalUser>();
            var newInvoices = new List<Invoice>();
            var newInvoiceDetails = new List<InvoiceDetail>();

            var payments = new List<Payment>();
            var incomes = new List<Income>();

            using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;
                var currentRow = 2;

                foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;

                    foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        var cells = row.Elements<Cell>();

                        var dateTxt = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                        var invoiceSeries = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                        var invoiceNumber = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                        var conceptCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));
                        var classifierCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4));
                        var amountText = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));
                        var clientDocument = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6));
                        var clientName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7));
                        var cashierCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8));

                        var date = DateTime.UtcNow;
                        var dateIsNumber = int.TryParse(dateTxt, out int n);
                        if (dateIsNumber) date = DateTime.FromOADate(int.Parse(dateTxt)).ToUtcDateTime();
                        else date = ConvertHelpers.DatepickerToUtcDateTime(dateTxt);


                        var concept = concepts.FirstOrDefault(x => x.Code == conceptCode);
                        if (concept == null)
                        {
                            textError += $"Fila {currentRow}: Código de concepto {conceptCode} no existe. {Environment.NewLine}";
                            currentRow++;
                            continue;
                        }

                        if (concept.Classifier != classifierCode)
                        {
                            textError += $"Fila {currentRow}: Código de clasificador del concepto {concept.Classifier} difiere del ingresado en el excel {classifierCode}. {Environment.NewLine}";
                            currentRow++;
                            continue;
                        }

                        var cashier = users.FirstOrDefault(x => x.UserName == cashierCode);
                        if (cashier == null)
                        {
                            textError += $"Fila {currentRow}: Cajero {cashierCode} no existe. {Environment.NewLine}";
                            currentRow++;
                            continue;
                        }

                        var pettyCash = pettyCashes.FirstOrDefault(x => x.UserId == cashier.Id && x.InitialDate.Date == date.Date);
                        if (pettyCash == null)
                        {
                            textError += $"Fila {currentRow}: Caja chica del cajero {cashierCode} en fecha {date.Date} no existe. {Environment.NewLine}";
                            currentRow++;
                            continue;
                        }

                        var amount = decimal.Parse(amountText);

                        var total = amount;
                        var subtotal = total;
                        var igv = 0.0M;

                        if (concept.IsTaxed)
                        {
                            subtotal = total / (1.00M + CORE.Helpers.ConstantHelpers.Treasury.IGV);
                            igv = total - subtotal;
                        }

                        var invoice = invoices.FirstOrDefault(x => x.Series == invoiceSeries && x.Number == int.Parse(invoiceNumber));
                        if (invoice == null)
                            invoice = newInvoices.FirstOrDefault(x => x.Series == invoiceSeries && x.Number == int.Parse(invoiceNumber));

                        if (invoice == null)
                        {
                            invoice = new Invoice
                            {
                                PettyCashId = pettyCash.Id,
                                Series = invoiceSeries,
                                Number = int.Parse(invoiceNumber),
                                Date = date,
                                PaymentType = ConstantHelpers.Treasury.Invoice.PaymentType.CASH,
                                DocumentType = ConstantHelpers.Treasury.DocumentType.INTERNAL_TICKET,
                                Canceled = true,
                                Voucher = null,
                                VoucherDate = null,
                                VoucherAmount = 0,
                                Comment = null,
                                TotalAmount = total,
                                Subtotal = subtotal,
                                Descount = 0,
                                IgvAmount = igv,
                                PdfTemplate = ConstantHelpers.Treasury.Invoice.PdfTemplate.TICKET,
                            };

                            var user = users.FirstOrDefault(x => x.Document == clientDocument);
                            if (user != null)
                            {
                                invoice.UserId = user.Id;
                                invoice.ClientName = user.FullName;
                                invoice.Dni = user.Document;
                            }
                            else
                            {
                                var externalUser = externalUsers.FirstOrDefault(x => x.DocumentNumber == clientDocument);
                                if (externalUser != null)
                                {
                                    invoice.ExternalUserId = externalUser.Id;
                                    invoice.ClientName = externalUser.FullName;
                                    invoice.Dni = externalUser.DocumentNumber;
                                }
                                else
                                {
                                    externalUser = new ExternalUser
                                    {
                                        DocumentNumber = clientDocument,
                                        DocumentType = ConstantHelpers.DOCUMENT_TYPES.DNI,
                                        Name = clientName,
                                        FullName = clientName
                                    };
                                    newExternalUsers.Add(externalUser);

                                    invoice.ExternalUser = externalUser;
                                    invoice.ClientName = externalUser.FullName;
                                    invoice.Dni = externalUser.DocumentNumber;
                                }
                            }

                            newInvoices.Add(invoice);
                        }
                        else
                        {
                            invoice.TotalAmount += total;
                            invoice.Subtotal += subtotal;
                            invoice.IgvAmount += igv;
                        }

                        newInvoiceDetails.Add(new InvoiceDetail
                        {
                            Invoice = invoice,
                            ConceptId = concept.Id,
                            Code = concept.Code,
                            Description = concept.Description,
                            Quantity = 1,
                            Total = total,
                            SubTotal = subtotal,
                            IgvAmount = igv,
                            CurrentAccountId = concept.CurrentAccountId,
                        });

                        var payment = new Payment
                        {
                            Description = concept.Description,
                            SubTotal = subtotal,
                            IgvAmount = igv,
                            Discount = 0,
                            Total = total,
                            EntityId = concept.Id,
                            ConceptId = concept.Id,
                            Type = ConstantHelpers.PAYMENT.TYPES.CONCEPT,
                            CurrentAccountId = concept.CurrentAccountId,
                            Invoice = invoice,
                            Status = ConstantHelpers.PAYMENT.STATUS.PAID,
                            OperationType = ConstantHelpers.PAYMENT.OperationType.PETTY_CASH,
                            IssueDate = date,
                            PaymentDate = date,
                            Quantity = 1,
                            UserId = invoice.UserId,
                            ExternalUserId = invoice.ExternalUserId,
                            //TermId = term.Id,
                        };

                        payments.Add(payment);

                        if (!concept.IsDividedAmount)
                        {
                            incomes.Add(new Income
                            {
                                Payment = payment,
                                DependencyId = concept.DependencyId,
                                Date = date,
                                Amount = payment.Total,
                                Invoice = $"{invoice.Series} - {invoice.Number.ToString().PadLeft(ConstantHelpers.Treasury.Invoice.CORRELATIVE_PADLEFT, '0')}",
                                Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                                Description = $"{payment.Description}",
                                CurrentAccountId = payment.CurrentAccountId
                            });
                        }
                        else
                        {
                            //Por cada division de concepto creamos un income
                            foreach (var conceptDistributionDetail in concept.ConceptDistributionDetails)
                            {
                                if (conceptDistributionDetail.IsUnit)
                                {
                                    incomes.Add(new Income
                                    {
                                        Payment = payment,
                                        DependencyId = concept.DependencyId,
                                        Date = date,
                                        Amount = payment.Total * conceptDistributionDetail.Weight / 100.0M,
                                        Invoice = $"{invoice.Series} - {invoice.Number:00000000}",
                                        Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                        Description = $"{payment.Description}",
                                        CurrentAccountId = payment.CurrentAccountId
                                    });
                                }
                                else
                                {
                                    incomes.Add(new Income
                                    {
                                        Payment = payment,
                                        DependencyId = conceptDistributionDetail.DependencyId.Value,
                                        Date = date,
                                        Amount = payment.Total * conceptDistributionDetail.Weight / 100.0M,
                                        Invoice = $"{invoice.Series} - {invoice.Number:00000000}",
                                        Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                        Description = $"{payment.Description} ( {concept.ConceptDistribution} )",
                                        CurrentAccountId = payment.CurrentAccountId
                                    });
                                }
                            }
                        }

                        currentRow++;
                    }
                }
            }

            await _context.ExternalUsers.AddRangeAsync(newExternalUsers);

            await _context.Invoices.AddRangeAsync(newInvoices);
            await _context.InvoiceDetails.AddRangeAsync(newInvoiceDetails);

            await _context.Payments.AddRangeAsync(payments);
            await _context.Incomes.AddRangeAsync(incomes);

            await _context.SaveChangesAsync();

            return Ok($"Carga completada.{Environment.NewLine}{textError}");
        }

        [HttpPost("carga-excel/deudas-pasadas")]
        public async Task<IActionResult> UploadOldDebtsExcel(IFormFile file)
        {
            var textError = "";

            var terms = await _context.Terms.ToListAsync();
            var concepts = await _context.Concepts
                .Select(x => new
                {
                    x.Id,
                    x.Code,
                    x.Description,
                    x.CurrentAccountId,
                    x.IsTaxed
                }).ToListAsync();

            var users = await _context.Users
                .Select(x => new
                {
                    x.Id,
                    x.Document,
                    x.FullName,
                    x.UserName
                })
                .ToListAsync();

            var payments = new List<Payment>();
            using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;
                var currentRow = 2;

                foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;

                    foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        var cells = row.Elements<Cell>();
                        var userCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                        var termRelationId = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                        var conceptCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                        var amountText = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));

                        var term = terms.FirstOrDefault(x => x.Name == termRelationId);
                        if (term == null)
                        {
                            textError = textError + $"Fila: {currentRow} | Periodo {termRelationId} no existe" + Environment.NewLine;
                            currentRow++;
                            continue;
                        }
                        var user = users.FirstOrDefault(x => x.UserName == userCode);
                        if (user == null)
                        {
                            textError = textError + $"Fila: {currentRow} | Usuario {userCode} no existe" + Environment.NewLine;
                            currentRow++;
                            continue;
                        }

                        var concept = concepts.FirstOrDefault(x => x.Code == conceptCode);
                        if (concept == null)
                        {
                            textError = textError + $"Fila: {currentRow} | Concepto {conceptCode} no existe" + Environment.NewLine;
                            currentRow++;
                            continue;
                        }

                        var amount = decimal.Parse(amountText);
                        var total = amount;
                        var subtotal = total;
                        var igv = 0.0M;

                        if (concept.IsTaxed)
                        {
                            subtotal = total / (1.00M + CORE.Helpers.ConstantHelpers.Treasury.IGV);
                            igv = total - subtotal;
                        }

                        payments.Add(new Payment
                        {
                            Description = concept.Description,
                            SubTotal = subtotal,
                            IgvAmount = igv,
                            Discount = 0,
                            Total = total,
                            EntityId = null,
                            Type = ConstantHelpers.PAYMENT.TYPES.CONCEPT,
                            UserId = user.Id,
                            ConceptId = concept.Id,
                            TermId = term.Id,
                            CurrentAccountId = concept.CurrentAccountId
                        });

                        currentRow++;
                    }
                }
            }
            await _context.Payments.AddRangeAsync(payments);
            await _context.SaveChangesAsync();

            return Ok($"Carga completada. Se inserto un total de {payments.Count} pagos{Environment.NewLine}Errores:{Environment.NewLine}" + textError);
        }


        [HttpGet("contasoft/fix/pagos-sin-recibo")]
        public async Task<IActionResult> ContasoftFixTransactionsWithoutInvoice()
        {
            //var headers = await _context.CardPaymentHeaders
            //    .Where(x => x.TransactionDate.HasValue && x.InvoiceId.HasValue && string.IsNullOrEmpty(x.Invoice.Comment)
            //    && x.Invoice.Series == "B101" && x.Invoice.Number <= 26)
            //    .Select(x => x.Invoice)
            //    .Include(x => x.User)
            //    .Include(x => x.Payments)
            //    .ThenInclude(x => x.Concept)
            //    .ToListAsync();

            var invoices = await _context.Invoices
                .Where(x => x.CardPaymentHeaders.Any(y => y.TransactionDate.HasValue)
                && string.IsNullOrEmpty(x.Comment) && x.Series == "B101" && x.Number <= 26)
                .Include(x => x.User)
                .Include(x => x.Payments)
                .ThenInclude(x => x.Concept)
                .ToListAsync();

            foreach (var header in invoices)
            {
                try
                {
                    string accessToken;
                    if (!_memoryCache.TryGetValue(Helpers.ConstantHelpers.Contasoft.CACHE_KEY, out accessToken))
                        accessToken = await GetContasoftToken();

                    var apiModel = new
                    {
                        numDocCliente = header.User.UserName,
                        //fecha = header.Date.ToLocalDateFormat(),
                        fecha = "05/11/2023",
                        hora = header.Date.ToLocalTimeFormat(),
                        serieDoc = header.Series,
                        numDoc = header.Number.ToString(),
                        detalles = header.Payments
                            .Select(x => new
                            {
                                _idAkdemic = x.Id.ToString(),
                                _idProductoPresentacion = x.Concept.ContasoftConceptId,
                                precio = x.Total,
                                cantidad = x.Quantity
                            })
                            .ToList()
                    };

                    var apiModelJson = JsonConvert.SerializeObject(apiModel);
                    var requestContent = new StringContent(apiModelJson, Encoding.UTF8, "application/json");

                    using (var httpClient = new HttpClient())
                    {
                        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                        using (var apiresponse = await httpClient.PostAsync($"{Helpers.ConstantHelpers.Contasoft.API_URL}/api/v5/facturaciones/nuevo-akdemic", requestContent))
                        {
                            if (apiresponse.StatusCode == HttpStatusCode.NotFound
                                || apiresponse.StatusCode == HttpStatusCode.BadRequest)
                            {
                                var content = await apiresponse.Content.ReadAsStringAsync();
                                header.Comment = null;
                            }
                            else
                            {
                                var content = await apiresponse.Content.ReadAsStringAsync();
                                //var result = JsonConvert.DeserializeObject<CreateInvoiceResponse>(content);
                                //invoice.Comment = result.Archivo;
                                //var result = JsonConvert.DeserializeObject<string>(content);
                                header.Comment = content;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    header.Comment = null;
                }
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        private async Task<string> GetContasoftToken()
        {
            var accessToken = string.Empty;

            var authModel = new
            {
                username = Helpers.ConstantHelpers.Contasoft.Credentials.USERNAME,
                contrasena = Helpers.ConstantHelpers.Contasoft.Credentials.PASSWORD,
                anio = Helpers.ConstantHelpers.Contasoft.Credentials.YEAR,
            };

            var apiModelJson = JsonConvert.SerializeObject(authModel);
            var requestContent = new StringContent(apiModelJson, Encoding.UTF8, "application/json");
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.PostAsync($"{Helpers.ConstantHelpers.Contasoft.API_URL}/api/v5/auth/login", requestContent))
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                        //return BadRequest("Ocurrió un problema con el servicio");
                        return string.Empty;

                    var apiResponse = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<AuthResponse>(apiResponse);
                    if (string.IsNullOrEmpty(result.AccessToken))
                        return string.Empty;

                    accessToken = result.AccessToken;

                    _memoryCache.GetOrCreate(Helpers.ConstantHelpers.Contasoft.CACHE_KEY, entry =>
                    {
                        entry.SlidingExpiration = new TimeSpan(0, 30, 0);
                        entry.AbsoluteExpiration = DateTime.UtcNow.AddMinutes(60);
                        return accessToken;
                    });
                }
            }

            return accessToken;
        }
    }
}
