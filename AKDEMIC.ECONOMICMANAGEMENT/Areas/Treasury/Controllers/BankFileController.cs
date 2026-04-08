using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.BankFileViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF)]
    [Area("Treasury")]
    [Route("tesoreria/carga-banco")]
    public class BankFileController : BaseController
    {
        private readonly IConceptService _conceptService;
        private readonly IUserService _userService;
        private readonly IPaymentService _paymentService;
        private readonly IIncomeService _incomeService;
        private readonly IPostulantService _postulantService;
        private readonly IApplicationTermService _applicationTermService;
        private readonly IConfigurationService _configurationService;

        public BankFileController(UserManager<ApplicationUser> userManager,
            IConceptService conceptService,
            IUserService userService,
            IPaymentService paymentService, IIncomeService incomeService, IPostulantService postulantService, IApplicationTermService applicationTermService, IConfigurationService configurationService) : base(userManager)
        {
            _conceptService = conceptService;
            _userService = userService;
            _paymentService = paymentService;
            _incomeService = incomeService;
            _postulantService = postulantService;
            _applicationTermService = applicationTermService;
            _configurationService = configurationService;
        }
        /// <summary>
        /// Vista de la carga de archivos de banco para tesorero
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Método para la carga de la lista de archivos del banco, lee los documentos y retorna la lista previa de pagos procesados
        /// </summary>
        /// <param name="files">Lista de archivos</param>
        /// <returns>Lista de documentos leidos</returns>
        [HttpPost("cargar")]
        public async Task<IActionResult> LoadBatch(List<IFormFile> files)
        {

            var applicationTerm = await _applicationTermService.GetActiveTerm();
            var list = new List<PaymentViewModel>();
            foreach (var file in files)
            {
                using (var reader = new StreamReader(file.OpenReadStream()))
                {
                    while (reader.Peek() >= 0)
                    {
                        //result.AppendLine(await reader.ReadLineAsync());

                        var line = await reader.ReadLineAsync();

                        var uniEje = line.Substring(0, 3);
                        var codAlu = line.Substring(3, 15); //usado
                        var secuen = line.Substring(18, 7);
                        var tipDoc = line.Substring(25, 2);
                        var situac = line.Substring(27, 8);
                        var concep = line.Substring(35, 8); //usado
                        var tipPer = line.Substring(43, 2);
                        var sede = line.Substring(45, 2);
                        var numDoc = line.Substring(47, 15);
                        var impPag1 = line.Substring(62, 13);
                        var impPag2 = line.Substring(75, 2);
                        var tipPag = line.Substring(77, 1);
                        var forPag = line.Substring(78, 1);
                        var fecPag = line.Substring(79, 8); //usado
                        var horPag = line.Substring(87, 6);
                        var codCaj = line.Substring(93, 4);
                        var codAge = line.Substring(97, 4);
                        var numChe = line.Substring(101, 8);
                        var codBan = line.Substring(109, 3);
                        var condic = line.Substring(112, 1);
                        var fecEnv = line.Substring(113, 8);
                        var nombre = line.Substring(121, 35); //addslashes()
                        var cuenta = line.Substring(156, 10);

                        var concept = concep.TrimStart(new char[] { '0' });

                        if (concept != "67")
                        {
                            continue;
                        }
                        //foreach (var postulant in listPostulants)
                        //{
                        //    if (postulant.Document == numDoc)
                        //    {

                        //    }
                        //}
                        var dniParsed = numDoc.TrimStart(new Char[] { '0' });
                        var postulant = await _postulantService.GetPostulantWithAdmission(dniParsed, applicationTerm.Id);

                        if (concept == null || postulant == null) continue;

                        var date = DateTime.ParseExact(fecPag, "yyyyMMdd", CultureInfo.InvariantCulture);

                        var impt1 = Decimal.TryParse(impPag1, out decimal resultImpt1);
                        var impt2 = Decimal.TryParse(impPag2, out decimal resultImpt2);

                        //var total = concept.Amount;
                        var total = resultImpt1 + resultImpt2;
                        var subtotal = total / (1.00M + CORE.Helpers.ConstantHelpers.Treasury.IGV);
                        var igvAmount = total - subtotal;


                        var payment = new PaymentViewModel
                        {
                            ConceptId = Guid.NewGuid(),
                            Account = "10",
                            Code = "ADM",
                            Description = "Admision",
                            UserId = "",
                            UserCode = "",
                            User = postulant.FullName,
                            Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                            Date = $"{date:dd/MM/yyyy}",
                            TotalAmount = total
                        };

                        list.Add(payment);
                    }
                }
            }

            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = list;
            var filterRecords = list.Count;

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }
        /// <summary>
        /// Método para procesar los pagos cargados anteriormente, registrando los ingresos en el sistema
        /// </summary>
        /// <param name="documents">Lista de modelos con la información de los pagos</param>
        /// <returns>Redirecciona a la vista inicial</returns>
        [HttpPost("procesar")]
        public async Task<IActionResult> ProcessBatch(List<ProcessPaymentViewModel> documents)
        {
            var payments = new List<Payment>();
            var incomes = new List<Income>();
            var listPostulants = await _postulantService.GetAllPostulants();
            var bankCode = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DERIVATION_CONFIGURATION);
            if (string.IsNullOrEmpty(bankCode))
            {
                //return BadRequest("No se pudo comprobar el código de banco");
                //ErrorToastMessage("No se pudo comprobar el código de banco", "Error");
                return RedirectToAction("Index");
            }

            foreach (var item in documents)
            {
                var concept = await _conceptService.GetWithIncludes(item.ConceptId);
                var user = await _userService.Get(item.UserId);
                var date = DateTime.ParseExact(item.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                var total = concept.Amount;
                var subtotal = total / (1.00M + CORE.Helpers.ConstantHelpers.Treasury.IGV);
                var igvAmount = total - subtotal;

                var payment = new Payment
                {
                    Description = concept.Description,
                    UserId = user.Id,
                    Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT,
                    Discount = 0.00M,
                    EntityId = concept.Id,
                    ConceptId = concept.Id,
                    InvoiceId = null,
                    IssueDate = date,
                    SubTotal = subtotal,
                    IgvAmount = igvAmount,
                    Total = total,
                    LateCharge = 0.00M,
                    Quantity = 1,
                    Status = CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PAID,
                    OperationType = ConstantHelpers.PAYMENT.OperationType.BANK,
                    PaymentDate = date,
                    IsBankPayment = true
                };

                if (!concept.IsDividedAmount)
                {
                    //Si no se divide entonces el monto es completo 100%
                    incomes.Add(new Income
                    {
                        DependencyId = concept.DependencyId,
                        Date = DateTime.UtcNow,
                        Amount = concept.Amount,
                        Invoice = $"BATCH",
                        Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                        Description = concept.Description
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
                                DependencyId = concept.DependencyId,
                                Date = DateTime.UtcNow,
                                Amount = concept.Amount * conceptDistributionDetail.Weight / 100.0M,
                                Invoice = $"BATCH",
                                Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                Description = $"{concept.Description}"
                            });
                        }
                        else
                        {
                            incomes.Add(new Income
                            {
                                DependencyId = conceptDistributionDetail.DependencyId.Value,
                                Date = DateTime.UtcNow,
                                Amount = concept.Amount * conceptDistributionDetail.Weight / 100.0M,
                                Invoice = $"BATCH",
                                Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                Description = $"{concept.Description} ( {concept.ConceptDistribution.Name} )"
                            });
                        }
                    }
                }

                payments.Add(payment);
            }

            await _paymentService.AddRangeAsync(payments);
            await _incomeService.InsertRange(incomes);

            //SuccessToastMessage();

            return RedirectToAction("Index");
        }
    }
}
