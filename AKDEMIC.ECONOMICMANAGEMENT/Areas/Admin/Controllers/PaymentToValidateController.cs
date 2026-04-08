// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PaymentViewModel;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using AKDEMIC.ECONOMICMANAGEMENT.ViewModels.ApiModels;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.BANK_COLLECTION)]
    [Area("Admin")]
    [Route("admin/validar-pagos")]
    public class PaymentToValidateController : BaseController
    {
        private readonly IPaymentToValidateService _paymentToValidateService;
        private readonly IExternalUserService _externalUserService;
        private readonly IConceptService _conceptService;
        private readonly IPaymentService _paymentService;
        private readonly ITermService _termService;
        private readonly IIncomeService _incomeService;

        public PaymentToValidateController(IDataTablesService dataTablesService,
            IPaymentToValidateService paymentToValidateService,
            IExternalUserService externalUserService,
            IConceptService conceptService,
            IPaymentService paymentService,
            ITermService termService,
            IIncomeService incomeService) : base(dataTablesService)
        {
            _paymentToValidateService = paymentToValidateService;
            _externalUserService = externalUserService;
            _conceptService = conceptService;
            _paymentService = paymentService;
            _termService = termService;
            _incomeService = incomeService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _paymentToValidateService.GetDatatable(sentParameters, search);
            return Ok(result);
        }

        [HttpPost("procesar-todos")]
        public async Task<IActionResult> ProcessAllPayments()
        {
            await _paymentToValidateService.ProcessAllPayments(User);
            return Ok();
        }

        [HttpGet("usuario-pagos/get")]
        public async Task<IActionResult> GetUserPayments(int toValidateId)
        {
            var result = await _paymentToValidateService.GetUserPaymentsDatatable(toValidateId);
            return Ok(result);
        }

        [HttpPost("procesar-pagos")]
        public async Task<IActionResult> ProcessPayments(int toValidateId, List<Guid> payments)
        {
            var result = await _paymentToValidateService.ProcessUserPayments(toValidateId, payments, User);

            if (!result.Item1)
                return BadRequest(result.Item2);

            return Ok();
        }

        [HttpGet("externos")]
        public IActionResult ExternalPaymentsToValidate() => View();

        [HttpGet("externos/get")]
        public async Task<IActionResult> GetExternalPaymentsToValidate(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _paymentToValidateService.GetExternalPaymentsDatatable(sentParameters, search);
            return Ok(result);
        }

        [HttpGet("externos/deudas/get")]
        public async Task<IActionResult> GetExternalUserPayments(int toValidateId)
        {
            var paymentToValidate = await _paymentToValidateService.Get(toValidateId);
            var externalUser = await _externalUserService.Get(paymentToValidate.ExternalUserId.Value);

            var payments = new List<PaymentModel>();
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{ConstantHelpers.Postgrade.ApiUrl}/api/PaymentApi/deudas-pendientes/{externalUser.DocumentNumber}"))
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                        return BadRequest();

                    var apiResponse = await response.Content.ReadAsStringAsync();
                    payments = JsonConvert.DeserializeObject<List<PaymentModel>>(apiResponse);
                }
            }

            var data = payments
                .OrderBy(x => x.IssueDate)
                .Select(x => new
                {
                    id = x.Id,
                    description = x.Description,
                    amount = x.Total,
                    date = x.IssueDate.ToLocalDateFormat()
                }).ToList();

            var recordsTotal = data.Count;

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = 0,
                RecordsFiltered = data.Count,
                RecordsTotal = data.Count
            });
        }

        [HttpPost("externos/procesar-pagos")]
        public async Task<IActionResult> ProcessExternalUserPayments(int toValidateId, List<Guid> payments)
        {
            if (payments.Count == 0)
                return BadRequest("Debe seleccionar por lo menos una deuda");

            var paymentToValidate = await _paymentToValidateService.Get(toValidateId);
            var externalUser = await _externalUserService.Get(paymentToValidate.ExternalUserId.Value);

            var uri = new UriBuilder($"{ConstantHelpers.Postgrade.ApiUrl}/api/PaymentApi/obtener-deudas");
            var query = HttpUtility.ParseQueryString(uri.Query);
            query["ids"] = string.Join(',', payments.Select(x => x.ToString()));
            uri.Query = query.ToString();
            var url = uri.ToString();

            var pendingPayments = new List<PaymentModel>();
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(url))
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                        return BadRequest();

                    var apiResponse = await response.Content.ReadAsStringAsync();
                    pendingPayments = JsonConvert.DeserializeObject<List<PaymentModel>>(apiResponse);
                }
            }

            var incomes = new List<Income>();
            var term = await _termService.GetActiveTerm();
            var concepts = await _conceptService.GetAllWithIncludes();

            if (pendingPayments.Sum(x => x.Total) > paymentToValidate.Amount)
                return BadRequest("El monto de las deudas excede el monto a validar");

            foreach (var apiPayment in pendingPayments)
            {
                var concept = concepts.FirstOrDefault(x => x.Code == apiPayment.ConceptCode);

                var payment = new Payment
                {
                    Type = (byte)apiPayment.Type,
                    Description = apiPayment.Description,
                    Total = apiPayment.Total,
                    SubTotal = apiPayment.SubTotal,
                    IgvAmount = apiPayment.Igv,
                    Discount = apiPayment.Discount,
                    Quantity = apiPayment.Quantity,
                    IssueDate = apiPayment.IssueDate,
                    InvoiceId = null,
                    PaymentDate = paymentToValidate.Date,
                    Status = ConstantHelpers.PAYMENT.STATUS.PAID,
                    OperationType = ConstantHelpers.PAYMENT.OperationType.BANK,
                    ExternalUserId = externalUser.Id,
                    ConceptId = concept != null ? concept.Id : (Guid?)null,
                    TermId = term != null ? term.Id : (Guid?)null,
                    IsBankPayment = true,
                    WasBankPaymentUsed = true,
                    OperationCodeB = paymentToValidate.SecuenceCode,
                    CurrentAccountId = paymentToValidate.CurrentAccountId,
                    BankAgentCode = paymentToValidate.BankAgentCode,
                    BankCashierCode = paymentToValidate.BankCashierCode,
                    BankCondition = paymentToValidate.BankCondition,
                    EntityLoadFormatId = paymentToValidate.EntityLoadFormatId
                };

                await _paymentService.AddAsync(payment);

                if (concept != null)
                {
                    if (!concept.IsDividedAmount)
                    {
                        //Si no se divide entonces el monto es completo 100%
                        incomes.Add(new Income
                        {
                            PaymentId = payment.Id,
                            DependencyId = concept.DependencyId,
                            Date = DateTime.UtcNow,
                            Amount = payment.Total,
                            Invoice = paymentToValidate.SecuenceCode,
                            Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                            Description = $"{payment.Description}",
                            CurrentAccountId = payment.CurrentAccountId
                        });
                    }
                    else
                    {
                        //Por cada division de concepto creamos un income
                        foreach (var conceptDistributionDetail in concept.ConceptDistribution.ConceptDistributionDetails)
                        {
                            if (conceptDistributionDetail.IsUnit)
                            {
                                incomes.Add(new Income
                                {
                                    PaymentId = payment.Id,
                                    DependencyId = concept.DependencyId,
                                    Date = DateTime.UtcNow,
                                    Amount = payment.Total * conceptDistributionDetail.Weight / 100.0M,
                                    Invoice = paymentToValidate.SecuenceCode,
                                    Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                    Description = $"{payment.Description}",
                                    CurrentAccountId = payment.CurrentAccountId
                                });
                            }
                            else
                            {
                                incomes.Add(new Income
                                {
                                    PaymentId = payment.Id,
                                    DependencyId = conceptDistributionDetail.DependencyId.Value,
                                    Date = DateTime.UtcNow,
                                    Amount = payment.Total * conceptDistributionDetail.Weight / 100.0M,
                                    Invoice = paymentToValidate.SecuenceCode,
                                    Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                    Description = $"{payment.Description} ( {concept.ConceptDistribution.Name} )",
                                    CurrentAccountId = payment.CurrentAccountId
                                });
                            }
                        }
                    }
                }

                var apiModel = new PayDebtModel
                {
                    Id = apiPayment.Id,
                    Observation = $"{paymentToValidate.SecuenceCode}, RECIBO {paymentToValidate.SecuenceCode} FECHA {paymentToValidate.Date.ToLocalDateFormat()}",                    PaymentDate = paymentToValidate.Date,
                    Receipt = paymentToValidate.SecuenceCode
                };

                var apiModelJson = JsonConvert.SerializeObject(apiModel);
                var requestContent = new StringContent(apiModelJson, Encoding.UTF8, "application/json");
                //var requestContent = new StringContent(string.Empty, Encoding.UTF8, "application/json");

                using (var httpClient = new HttpClient())
                {
                    //using (var response = await httpClient.PutAsync($"{ConstantHelpers.Postgrade.ApiUrl}/api/PaymentApi/pagar-deuda/{apiPayment.Id}", requestContent))
                    using (var response = await httpClient.PutAsync($"{ConstantHelpers.Postgrade.ApiUrl}/api/PaymentApi/pagar-deuda", requestContent))
                    {
                        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                            return BadRequest("Ocurrió un problema con el servicio");

                        var apiResponse = await response.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<ResultModel>(apiResponse);
                        if (!result.Result) return BadRequest("Ocurrió un problema realizando el pago");
                    }
                }
            }

            paymentToValidate.Amount -= pendingPayments.Sum(x => x.Total);

            if (paymentToValidate.Amount <= 0)
                await _paymentToValidateService.DeleteById(paymentToValidate.Id);

            await _incomeService.InsertRange(incomes);

            return Ok();
        }


        [HttpPost("externos/procesar-todos")]
        public async Task<IActionResult> ProcessAllExternalPayments()
        {
            var paymentsToValidate = await _paymentToValidateService.GetAll();
            paymentsToValidate = paymentsToValidate.Where(x => x.ExternalUserId.HasValue).ToList();

            var externalUsers = await _externalUserService.GetAll();

            var term = await _termService.GetActiveTerm();
            var concepts = await _conceptService.GetAllWithIncludes();

            var allPendingPayments = new List<PaymentModel>();
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{ConstantHelpers.Postgrade.ApiUrl}/api/PaymentApi/deudas-pendientes"))
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                        return BadRequest();

                    var apiResponse = await response.Content.ReadAsStringAsync();
                    allPendingPayments = JsonConvert.DeserializeObject<List<PaymentModel>>(apiResponse);
                }
            }

            foreach (var item in paymentsToValidate)
            {
                var externalUser = externalUsers.FirstOrDefault(x => x.Id == item.ExternalUserId);

                var pendingPayments = allPendingPayments.Where(x => x.Username == externalUser.DocumentNumber).ToList();

                if (pendingPayments.Count == 0)
                    continue;

                if (pendingPayments.Sum(x => x.Total) != item.Amount)
                    continue;

                var incomes = new List<Income>();

                foreach (var apiPayment in pendingPayments)
                {
                    var concept = concepts.FirstOrDefault(x => x.Code == apiPayment.ConceptCode);

                    var payment = new Payment
                    {
                        Type = (byte)apiPayment.Type,
                        Description = apiPayment.Description,
                        Total = apiPayment.Total,
                        SubTotal = apiPayment.SubTotal,
                        IgvAmount = apiPayment.Igv,
                        Discount = apiPayment.Discount,
                        Quantity = apiPayment.Quantity,
                        IssueDate = apiPayment.IssueDate,
                        InvoiceId = null,
                        PaymentDate = item.Date,
                        Status = ConstantHelpers.PAYMENT.STATUS.PAID,
                        OperationType = ConstantHelpers.PAYMENT.OperationType.BANK,
                        ExternalUserId = externalUser.Id,
                        ConceptId = concept != null ? concept.Id : (Guid?)null,
                        TermId = term != null ? term.Id : (Guid?)null,
                        IsBankPayment = true,
                        WasBankPaymentUsed = true,
                        OperationCodeB = item.SecuenceCode,
                        CurrentAccountId = item.CurrentAccountId,
                        BankAgentCode = item.BankAgentCode,
                        BankCashierCode = item.BankCashierCode,
                        BankCondition = item.BankCondition,
                        EntityLoadFormatId = item.EntityLoadFormatId
                    };

                    await _paymentService.AddAsync(payment);

                    if (concept != null)
                    {
                        if (!concept.IsDividedAmount)
                        {
                            //Si no se divide entonces el monto es completo 100%
                            incomes.Add(new Income
                            {
                                PaymentId = payment.Id,
                                DependencyId = concept.DependencyId,
                                Date = DateTime.UtcNow,
                                Amount = payment.Total,
                                Invoice = item.SecuenceCode,
                                Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                                Description = $"{payment.Description}",
                                CurrentAccountId = payment.CurrentAccountId
                            });
                        }
                        else
                        {
                            //Por cada division de concepto creamos un income
                            foreach (var conceptDistributionDetail in concept.ConceptDistribution.ConceptDistributionDetails)
                            {
                                if (conceptDistributionDetail.IsUnit)
                                {
                                    incomes.Add(new Income
                                    {
                                        PaymentId = payment.Id,
                                        DependencyId = concept.DependencyId,
                                        Date = DateTime.UtcNow,
                                        Amount = payment.Total * conceptDistributionDetail.Weight / 100.0M,
                                        Invoice = item.SecuenceCode,
                                        Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                        Description = $"{payment.Description}",
                                        CurrentAccountId = payment.CurrentAccountId
                                    });
                                }
                                else
                                {
                                    incomes.Add(new Income
                                    {
                                        PaymentId = payment.Id,
                                        DependencyId = conceptDistributionDetail.DependencyId.Value,
                                        Date = DateTime.UtcNow,
                                        Amount = payment.Total * conceptDistributionDetail.Weight / 100.0M,
                                        Invoice = item.SecuenceCode,
                                        Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                        Description = $"{payment.Description} ( {concept.ConceptDistribution.Name} )",
                                        CurrentAccountId = payment.CurrentAccountId
                                    });
                                }
                            }
                        }
                    }

                    var apiModel = new PayDebtModel
                    {
                        Id = apiPayment.Id,
                        Observation = $"{item.SecuenceCode}, RECIBO {item.SecuenceCode} FECHA {item.Date.ToLocalDateFormat()}",
                        PaymentDate = item.Date,
                        Receipt = item.SecuenceCode
                    };

                    var apiModelJson = JsonConvert.SerializeObject(apiModel);
                    var requestContent = new StringContent(apiModelJson, Encoding.UTF8, "application/json");
                    //var requestContent = new StringContent(string.Empty, Encoding.UTF8, "application/json");

                    using (var httpClient = new HttpClient())
                    {
                        using (var response = await httpClient.PutAsync($"{Helpers.ConstantHelpers.Postgrade.ApiUrl}/api/PaymentApi/pagar-deuda", requestContent))
                        //using (var response = await httpClient.PutAsync($"{ConstantHelpers.Postgrade.ApiUrl}/api/PaymentApi/pagar-deuda/{apiPayment.Id}", requestContent))
                        {
                            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                                return BadRequest("Ocurrió un problema con el servicio");

                            var apiResponse = await response.Content.ReadAsStringAsync();
                            var result = JsonConvert.DeserializeObject<ResultModel>(apiResponse);
                            if (!result.Result) return BadRequest("Ocurrió un problema realizando el pago");
                        }
                    }
                }

                await _paymentToValidateService.DeleteById(item.Id);
                await _incomeService.InsertRange(incomes);
            }

            return Ok();
        }
    }
}
