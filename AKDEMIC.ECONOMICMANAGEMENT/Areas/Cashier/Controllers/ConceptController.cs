using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Runtime.Intrinsics.Arm;
using System.Security.Claims;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.ConceptViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Services.ElectronicIssuance.Models;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoreLinq.Extensions;
using Newtonsoft.Json;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PaymentViewModel;
using System.Text;
using IdentityServer4.Models;
using System.Web;
using Microsoft.Extensions.Caching.Memory;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.ECONOMICMANAGEMENT.ViewModels.ContasoftApiModels;
//using MoreLinq;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.CASHIER + "," + CORE.Helpers.ConstantHelpers.ROLES.INCOMES + "," + ConstantHelpers.ROLES.BANK_COLLECTION)]
    [Area("Cashier")]
    [Route("conceptos")]
    public class ConceptController : BaseController
    {
        private readonly IConceptService _conceptService;
        private readonly IConceptHistoryService _conceptHistoryService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IDependencyService _dependencyService;
        private readonly IClassifierService _classifierService;
        private readonly IAccountingPlanService _accountingPlan;
        private readonly ICurrentAccountService _currentAccountService;
        private readonly ICashierDependencyService _cashierDependencyService;

        private readonly IMemoryCache _memoryCache;

        private readonly IConfigurationService _configurationService;

        protected readonly AkdemicContext _context;

        public ConceptController(UserManager<ApplicationUser> userManager, IConceptService conceptService,
            IDataTablesService dataTablesService,
            IWebHostEnvironment hostingEnvironment,
            IDependencyService dependencyService,
            IConceptHistoryService conceptHistoryService,
            IClassifierService classifierService,
            IAccountingPlanService accountingPlan,
            ICurrentAccountService currentAccountService,
            ICashierDependencyService cashierDependencyService, AkdemicContext context,
            IMemoryCache memoryCache,
            IConfigurationService configurationService) : base(userManager, dataTablesService)
        {
            _conceptService = conceptService;
            _conceptHistoryService = conceptHistoryService;
            _hostingEnvironment = hostingEnvironment;
            _dependencyService = dependencyService;
            _classifierService = classifierService;
            _accountingPlan = accountingPlan;
            _currentAccountService = currentAccountService;
            _context = context;
            _cashierDependencyService = cashierDependencyService;
            _memoryCache = memoryCache;
            _configurationService = configurationService;
        }
        /// <summary>
        /// Vista inicial de la gestión de conceptos del sistema
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de conceptos registrados en el sistema
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <param name="code">Código de concepto a buscar</param>
        /// <returns>Objeto con lista de conceptos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetConcepts(string search, string code, byte status, Guid? classifierId, Guid? dependencyId, bool showTaxed)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _conceptService.GetConceptsDatatable(sentParameters, User, search, code, status, classifierId, dependencyId, showTaxed);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la vista de información del concepto seleccionado para su edición
        /// </summary>
        /// <param name="id">Id del concepto</param>
        /// <returns>Vista de edición</returns>
        [HttpGet("{id}/editar")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var enableContasoft = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.ENABLE_CONTASOFT_INTEGRATION));
            var data = await _conceptService.GetWithIncludes(id);

            if (data == null) return RedirectToAction("Index");

            var model = new ConceptViewModel
            {
                Id = data.Id,
                Code = data.Code,
                Description = data.Description,
                Amount = data.Amount,
                IsTaxed = data.IsTaxed,
                IsDividedAmount = data.IsDividedAmount,
                DependencyId = data.DependencyId,
                CurrentAccount = data.CurrentAccountId,
                AccountingPlan = data.AccountingPlanId,
                ClassifierId = data.ClassifierId,
                ConceptDistributionId = data.ConceptDistributionId,
                BankCode = data.BankCode,
                IsFixedAmount = data.IsFixedAmount,
                IsTariff = data.IsTariff,
                IsEnabled = data.IsEnabled,
                IsContasoftEnabled = enableContasoft,
                ContasoftConceptId = data.ContasoftConceptId,
            };

            if (!string.IsNullOrEmpty(data.ContasoftConceptId))
            {
                try
                {
                    string accessToken;
                    if (!_memoryCache.TryGetValue(Helpers.ConstantHelpers.Contasoft.CACHE_KEY, out accessToken))
                        accessToken = await GetContasoftToken();

                    var builder = new UriBuilder($"{Helpers.ConstantHelpers.Contasoft.API_URL}/api/v5/productos/akdemic");
                    var query = HttpUtility.ParseQueryString(builder.Query);
                    query["busqueda"] = data.ContasoftConceptId;
                    query["tipo"] = "2";
                    builder.Query = query.ToString();
                    var url = builder.ToString();

                    using (var httpClient = new HttpClient())
                    {
                        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                        using (var response = await httpClient.GetAsync(url))
                        {
                            if (response.StatusCode == System.Net.HttpStatusCode.NotFound
                                || response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                                model.ContasoftConceptName = string.Empty;
                            else
                            {
                                var apiResponse = await response.Content.ReadAsStringAsync();
                                //var result = JsonConvert.DeserializeObject<List<ContasoftApiConceptResponse>>(apiResponse);
                                //model.ContasoftConceptName = result.Select(x => $"{x.Codigo} - {x.Nombre}").FirstOrDefault();
                                var result = JsonConvert.DeserializeObject<ConceptResponse>(apiResponse);
                                model.ContasoftConceptName = $"{result.Codigo} - {result.Nombre}";
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    model.ContasoftConceptId = null;
                    model.ContasoftConceptName = null;
                }
            }

            return View(model);
        }
        /// <summary>
        /// Retorna el historial de cambios del concepto
        /// </summary>
        /// <param name="conceptId">Id del conceptos</param>
        /// <returns>Objeto con la lista de </returns>
        [HttpGet("{conceptId}/historial/get")]
        public async Task<IActionResult> GetAllModifications(Guid conceptId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _conceptHistoryService.GetConceptHistoryDatatable(sentParameters, conceptId);
            return Ok(result);
        }
        /// <summary>
        /// Método para un nuevo concepto
        /// </summary>
        /// <param name="model">Modelo con los datos del concepto</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("registrar")]
        public async Task<IActionResult> Create(ConceptViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();

            var userId = GetUserId();

            if (!model.IsDividedAmount)
                model.ConceptDistributionId = null;

            var concept = new Concept
            {
                Code = model.Code,
                DependencyId = model.DependencyId,
                ClassifierId = model.ClassifierId,
                Description = model.Description,
                Amount = model.Amount,
                IsTaxed = model.IsTaxed,
                IsDividedAmount = model.IsDividedAmount,
                ConceptDistributionId = model.ConceptDistributionId,
                AccountingPlanId = model.AccountingPlan,
                CurrentAccountId = model.CurrentAccount,
                BankCode = model.BankCode,
                IsFixedAmount = model.IsFixedAmount,
                IsEnabled = true
            };

            await _conceptService.InsertConcept(concept);

            return Ok();
        }
        /// <summary>
        /// Método para actualizar la información del concepto
        /// </summary>
        /// <param name="model">Modelo con datos actualizados del concepto</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Update(ConceptViewModel model)
        {
            if (!model.IsDividedAmount)
                model.ConceptDistributionId = null;

            var concept = await _conceptService.GetWithIncludes(model.Id);
            if (concept == null) return BadRequest("No existe el Concepto");

            concept.Code = model.Code;
            concept.BankCode = model.BankCode;
            concept.IsTaxed = model.IsTaxed;
            concept.Description = model.Description;
            concept.ClassifierId = model.ClassifierId;
            concept.CurrentAccountId = model.CurrentAccount;
            concept.AccountingPlanId = model.AccountingPlan;
            concept.DependencyId = model.DependencyId;
            concept.IsFixedAmount = model.IsFixedAmount;
            concept.IsTariff = model.IsTariff;
            concept.IsEnabled = model.IsEnabled;
            concept.ContasoftConceptId = model.ContasoftConceptId;

            var hasPayments = await _conceptService.HasPayments(model.Id);

            bool isChangingDistribution = false;
            if (concept.ConceptDistributionId != model.ConceptDistributionId || concept.IsDividedAmount != model.IsDividedAmount)
                isChangingDistribution = true;

            if (hasPayments && isChangingDistribution) return BadRequest("Existen pagos asociados a esta distribución");

            var oldConceptDistribution = concept.ConceptDistribution?.Name;
            concept.ConceptDistributionId = model.ConceptDistributionId;

            //Si cambiaron el monto..
            if (model.Amount != concept.Amount)
            {
                var conceptHistory = new ConceptHistory
                {
                    OldAmount = concept.Amount,
                    Amount = model.Amount,
                    ConceptId = concept.Id,
                    IsDividedAmount = model.IsDividedAmount,
                    OldConceptDistribution = oldConceptDistribution,
                    NewConceptDistribution = concept.ConceptDistribution?.Name
                };
                await _conceptHistoryService.Add(conceptHistory);
            }

            concept.Amount = model.Amount;
            concept.IsDividedAmount = model.IsDividedAmount;

            await _conceptService.UpdateConcept(concept);

            return Ok();
        }
        /// <summary>
        /// Método para actualizar la distribución de ingresos relacionada al concepto
        /// </summary>
        /// <param name="model">Modelo con los datos del concepto</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar/distribucion")]
        public async Task<IActionResult> UpdateDistribution(ConceptViewModel model)
        {
            //if (!ModelState.IsValid) return BadRequest("Por favor revise la información ingresada");

            if (!model.IsDividedAmount)
                model.ConceptDistributionId = null;

            var concept = await _conceptService.GetConcept(model.Id);
            if (concept == null) return BadRequest("No existe el Concepto");

            var hasPayments = await _conceptService.HasPayments(model.Id);

            bool isChangingDistribution = false;

            if (concept.ConceptDistributionId != model.ConceptDistributionId || concept.IsDividedAmount != model.IsDividedAmount)
                isChangingDistribution = true;

            if (hasPayments && isChangingDistribution) return BadRequest("Existen pagos asociados a esta distribución");

            concept.IsDividedAmount = model.IsDividedAmount;
            concept.ConceptDistributionId = model.ConceptDistributionId;

            await _conceptService.UpdateConcept(concept);

            return Ok();
        }
        /// <summary>
        /// Método para actualizar el código de banco relacionado al concepto
        /// </summary>
        /// <param name="model">Modelo con el código de banco del concepto</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar/codigo-banco")]
        public async Task<IActionResult> UpdateBankCode(ConceptViewModel model)
        {
            var concept = await _conceptService.GetConcept(model.Id);
            if (concept == null) return BadRequest("No existe el Concepto");

            concept.BankCode = model.BankCode;

            await _conceptService.UpdateConcept(concept);

            return Ok();
        }
        /// <summary>
        /// Método para eliminar un concepto del sistema
        /// </summary>
        /// <param name="id">Id del concepto</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var concept = await _conceptService.GetConcept(id);
            await _conceptService.DeleteConcept(concept);
            return Ok();
        }
        /// <summary>
        /// Método para cargar conceptos al sistema a través de un documento Excel
        /// </summary>
        /// <param name="format">Documento Excel</param>
        /// <returns>Lista de conceptos no agregados</returns>
        [HttpPost("subir-conceptos")]
        public async Task<IActionResult> UploadConcept(IFormFile format)
        {
            var list = new List<Concept>();
            var noAdded = new List<string>();

            var currentConcepts = await _conceptService.GetAllWithIncludes();
            var dependencies = await _dependencyService.GetAll();

            var classifiers = await _classifierService.GetAll();
            var accountingPlans = await _accountingPlan.GetAll();
            var currentAccounts = await _currentAccountService.GetAll();

            try
            {
                using (var spreadsheetDocument = SpreadsheetDocument.Open(format.OpenReadStream(), false))
                {
                    var workbookPart = spreadsheetDocument.WorkbookPart;

                    var test = workbookPart.Workbook;

                    foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                    {
                        if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                            continue;
                        var rowNumber = 2;
                        foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                        {

                            var cells = row.Elements<Cell>();
                            var concept = new Concept();
                            concept.Code = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                            concept.Description = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));

                            var exist = currentConcepts.Any(x => x.Code == concept.Code && x.Description == concept.Description);
                            if (exist)
                            {
                                noAdded.Add($"Fila {rowNumber}: Concepto {concept.Code}-{concept.Description} ya existe");
                                rowNumber++;
                                continue;
                            }

                            var classifierCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                            var classifier = classifiers.FirstOrDefault(x => x.Code == classifierCode);
                            if (classifier == null)
                            {
                                noAdded.Add($"Fila {rowNumber}: Código de clasificador no existe");
                                rowNumber++;
                                continue;
                            }
                            concept.ClassifierId = classifier.Id;

                            var accountingPlanCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));
                            var accountingPlan = accountingPlans.FirstOrDefault(x => x.Code == accountingPlanCode);
                            if (accountingPlan == null)
                            {
                                noAdded.Add($"Fila {rowNumber}: Código de plan contable no existe");
                                rowNumber++;
                                continue;
                            }
                            concept.AccountingPlanId = accountingPlan.Id;

                            var currentAccountCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4));
                            var currentAccount = currentAccounts.FirstOrDefault(x => x.Name == currentAccountCode);
                            if (currentAccount == null)
                            {
                                noAdded.Add($"Fila {rowNumber}: Código de cuenta corriente no existe");
                                rowNumber++;
                                continue;
                            }
                            concept.CurrentAccountId = currentAccount.Id;

                            var dependency = dependencies.FirstOrDefault(x => x.Name.ToUpper() == OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5)).ToUpper());
                            if (dependency == null)
                            {
                                noAdded.Add($"Fila {rowNumber}: No se encontró la dependencia indicada");
                                rowNumber++;
                                continue;
                            }
                            concept.DependencyId = dependency.Id;

                            concept.Amount = decimal.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6)));

                            concept.CreatedAt = DateTime.UtcNow;
                            list.Add(concept);
                            rowNumber++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                noAdded = new List<string>();
                noAdded.Add("Documento inválido. Por favor valide el formato de carga.");
                return Ok(new { observations = noAdded, HasError = noAdded.Count() > 0 });
            }

            var listNew = list
                 .GroupBy(d => d.Description).Select(g => g.FirstOrDefault()).Distinct().ToList();

            await _conceptService.InsertRange(listNew);

            return Ok(new { observations = noAdded, HasError = noAdded.Count() > 0 });
        }
        /// <summary>
        /// Retorna el formato de carga de conceptos del sistema
        /// </summary>
        /// <returns>DDocumento Excel</returns>
        [HttpGet("descargar/formato")]
        public IActionResult DownloadFormat()
        {
            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, @"files/formato_concepto.xlsx");

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"Formato Conceptos.xlsx\"";

            var req = new WebClient();

            var data = req.DownloadData(new Uri(filePath));

            return File(data, "application/octet-stream");
        }
        /// <summary>
        /// Vista interna del administrador para realizar la carga de conceptos y planes contables
        /// </summary>
        /// <returns>Vista de carga masiva</returns>
        [HttpGet("job")]
        public IActionResult ConceptJob()
        {
            return View();
        }
        /// <summary>
        /// Método para cargar conceptos y planes contables de manera masiva a través de archivos Excel
        /// </summary>
        /// <param name="conceptFile">Documento Excel</param>
        /// <param name="accountingplanFile">Documento Excel</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("job")]
        public async Task<IActionResult> ConceptJob(IFormFile conceptFile, IFormFile accountingplanFile)
        {
            var plans = new List<AccountingPlanData>();

            using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(accountingplanFile.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;

                foreach (Sheet s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;

                    foreach (Row row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        var cells = row.Elements<Cell>();

                        if (cells.Count() == 0) continue;

                        var planCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                        var classifierCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));

                        var dependencyAcronym = "";
                        if (cells.Count() > 2)
                        {
                            dependencyAcronym = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                        }

                        var plan = new AccountingPlanData
                        {
                            AccountingPlanCode = planCode,
                            ClassifierCode = classifierCode,
                            DependencyAcronym = dependencyAcronym
                        };

                        plans.Add(plan);
                    }
                }
            }

            var concepts = new List<Concept>();
            var correlative = 1;

            var dummyDependency = await _context.Dependencies.FirstOrDefaultAsync(x => x.Acronym == "Sin asignar");
            if (dummyDependency == null)
            {
                dummyDependency = new ENTITIES.Models.DocumentaryProcedure.Dependency
                {
                    Acronym = "Sin asignar",
                    Name = "Sin asignar"
                };

                await _context.Dependencies.AddAsync(dummyDependency);
                await _context.SaveChangesAsync();
            }

            var dummyClassifier = await _context.Classifiers.FirstOrDefaultAsync(x => x.Code == "Sin asignar");
            if (dummyClassifier == null)
            {
                dummyClassifier = new Classifier
                {
                    Code = "Sin asignar",
                    Name = "Sin asignar",
                    Description = "Sin asignar"
                };

                await _context.Classifiers.AddAsync(dummyClassifier);
                await _context.SaveChangesAsync();
            }


            var dummyPlan = await _context.AccountingPlans.FirstOrDefaultAsync(x => x.Code == "Sin asignar");
            if (dummyPlan == null)
            {
                dummyPlan = new AccountingPlan
                {
                    Code = "Sin asignar",
                    Name = "Sin asignar"
                };

                await _context.AccountingPlans.AddAsync(dummyPlan);
                await _context.SaveChangesAsync();
            }

            var currentAccount = await _context.CurrentAccounts.FirstOrDefaultAsync();
            var textError = "";

            using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(conceptFile.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;

                foreach (Sheet s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;

                    foreach (Row row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        var cells = row.Elements<Cell>();

                        if (cells.Count() == 0) continue;

                        var planCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));
                        var amount = decimal.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8)));
                        var conceptDescription = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(9));

                        if (conceptDescription.Contains(","))
                        {
                            var charLocation = conceptDescription.IndexOf(",", StringComparison.Ordinal);

                            if (charLocation > 0)
                            {
                                conceptDescription = conceptDescription.Substring(0, charLocation);
                            }
                        }

                        var concept = new Concept
                        {
                            Code = correlative.ToString().PadLeft(3, '0'),
                            BankCode = correlative.ToString().PadLeft(3, '0'),
                            Description = conceptDescription,
                            Amount = amount,
                            CurrentAccountId = currentAccount.Id
                        };

                        if (concepts.Any(x => x.Description == concept.Description))
                        {
                            concepts.Where(x => x.Description == concept.Description).ForEach(x => x.Amount = 0);
                            continue;
                        }

                        var planData = plans.FirstOrDefault(x => x.AccountingPlanCode == planCode);
                        if (planData != null)
                        {
                            var accountingPlan = await _context.AccountingPlans.FirstOrDefaultAsync(x => x.Code == planCode);
                            if (accountingPlan != null) concept.AccountingPlanId = accountingPlan.Id;

                            var classifier = await _context.Classifiers.FirstOrDefaultAsync(x => x.Code == planData.ClassifierCode);
                            if (classifier != null) concept.ClassifierId = classifier.Id;

                            var dependency = await _context.Dependencies.FirstOrDefaultAsync(x => x.Acronym == planData.DependencyAcronym);
                            if (dependency != null) concept.DependencyId = dependency.Id;
                            else
                            {
                                textError = textError + planData.DependencyAcronym + Environment.NewLine;
                            }
                        }

                        if (concept.AccountingPlanId == null || concept.AccountingPlanId == Guid.Empty)
                        {
                            var entro = "GG";
                            concept.AccountingPlanId = dummyPlan.Id;
                        }

                        if (concept.ClassifierId == null || concept.ClassifierId == Guid.Empty) concept.ClassifierId = dummyClassifier.Id;
                        if (concept.DependencyId == null || concept.DependencyId == Guid.Empty) concept.DependencyId = dummyDependency.Id;



                        concepts.Add(concept);
                        correlative++;
                    }
                }
            }

            await _context.Concepts.AddRangeAsync(concepts);
            await _context.SaveChangesAsync();

            return Ok("Finalizo. Dependencias no encontradas:" + Environment.NewLine + textError);
        }
        /// <summary>
        /// Genera el reporte de conceptos habilitados para su uso en banco con los códigos relacionados
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <param name="code">Código de concepto a buscar</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("excel-banco")]
        public async Task<IActionResult> DownloadExcelReport(string search, string code)
        {
            var concepts = await _conceptService.GetAllWithIncludes();

            if (!User.IsInRole(ConstantHelpers.ROLES.INCOMES) && !User.IsInRole(ConstantHelpers.ROLES.TREASURY) && !User.IsInRole(ConstantHelpers.ROLES.TREASURY_CHIEF) && !User.IsInRole(ConstantHelpers.ROLES.SUPERADMIN) && !User.IsInRole(ConstantHelpers.ROLES.BANK_COLLECTION) && !User.IsInRole(ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN))
            {
                var userId = _userManager.GetUserId(User);

                if (!string.IsNullOrEmpty(userId))
                {
                    var cashierDependencies = await _cashierDependencyService.GetCashierDependenciesByUserId(userId);

                    var dependencies = cashierDependencies
                        .Select(x => x.DependencyId)
                        .ToList();

                    concepts = concepts.Where(x => dependencies.Contains(x.DependencyId)).ToList();
                }
            }

            if (!string.IsNullOrEmpty(search))
                concepts = concepts.Where(x => x.Description.ToUpper().Contains(search.ToUpper())).ToList();

            if (!string.IsNullOrEmpty(code))
                concepts = concepts.Where(x => x.Code.ToUpper().Contains(code.ToUpper())).ToList();


            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código Bancario");
            dt.Columns.Add("Código Interno");
            dt.Columns.Add("Concepto");
            dt.Columns.Add("Costo");
            dt.Columns.Add("Clasificador");
            dt.Columns.Add("Centro de Costo");

            concepts = concepts
                .Where(x => !string.IsNullOrEmpty(x.BankCode))
                .OrderBy(x => x.BankCode)
                .ThenBy(x => x.Description)
                .ToList();

            foreach (var item in concepts)
                dt.Rows.Add(item.BankCode, item.Code, item.Description, item.Amount, item.Classifier.Code, item.Dependency.Name);

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Reporte de Conceptos Bancarios.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Conceptos de Banco", null);
                //ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados", img, 14);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Genera el reporte de conceptos habilitados para su uso en banco con los códigos relacionados
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <param name="code">Código de concepto a buscar</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("excel-activos")]
        public async Task<IActionResult> DownloadConceptActiveExcelReport(string search, string code)
        {
            var concepts = await _conceptService.GetAllWithIncludes();

            if (!User.IsInRole(ConstantHelpers.ROLES.INCOMES) && !User.IsInRole(ConstantHelpers.ROLES.TREASURY) && !User.IsInRole(ConstantHelpers.ROLES.TREASURY_CHIEF) && !User.IsInRole(ConstantHelpers.ROLES.SUPERADMIN) && !User.IsInRole(ConstantHelpers.ROLES.BANK_COLLECTION) && !User.IsInRole(ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN))
            {
                var userId = _userManager.GetUserId(User);

                if (!string.IsNullOrEmpty(userId))
                {
                    var cashierDependencies = await _cashierDependencyService.GetCashierDependenciesByUserId(userId);

                    var dependencies = cashierDependencies
                        .Select(x => x.DependencyId)
                        .ToList();

                    concepts = concepts.Where(x => dependencies.Contains(x.DependencyId)).ToList();
                }
            }

            if (!string.IsNullOrEmpty(search))
                concepts = concepts.Where(x => x.Description.ToUpper().Contains(search.ToUpper())).ToList();

            if (!string.IsNullOrEmpty(code))
                concepts = concepts.Where(x => x.Code.ToUpper().Contains(code.ToUpper())).ToList();


            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Concepto");
            dt.Columns.Add("Clasificador");
            dt.Columns.Add("Costo");
            dt.Columns.Add("Cuenta Contable");
            dt.Columns.Add("Centro de Costo");

            concepts = concepts
                .Where(x => x.IsEnabled)
                .OrderBy(x => x.Code)
                .ToList();

            foreach (var item in concepts)
                dt.Rows.Add(item.Code, item.Description, item.Classifier.Code, item.Amount, $"[{item.AccountingPlan.Code}] {item.AccountingPlan.Name}", item.Dependency.Name);

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Reporte de Conceptos.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Conceptos", null);
                //ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados", img, 14);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("get-conceptos-contasoft")]
        public async Task<IActionResult> GetContasoftApiConcepts(string search)
        {
            try
            {
                var accessToken = string.Empty;
                if (!_memoryCache.TryGetValue(Helpers.ConstantHelpers.Contasoft.CACHE_KEY, out accessToken))
                    accessToken = await GetContasoftToken();

                var builder = new UriBuilder($"{Helpers.ConstantHelpers.Contasoft.API_URL}/api/v5/productos/akdemic");
                var query = HttpUtility.ParseQueryString(builder.Query);
                query["busqueda"] = search;
                query["tipo"] = "1";
                builder.Query = query.ToString();
                var url = builder.ToString();

                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                    using (var response = await httpClient.GetAsync(url))
                    {
                        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                            return BadRequest("Ocurrió un problema con el servicio");

                        var apiResponse = await response.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<List<ConceptResponse>>(apiResponse);

                        var data = result
                            .OrderBy(x => x.Nombre)
                            .Select(x => new
                            {
                                id = x._idPresentacion,
                                text = $"{x.Codigo} - {x.Nombre}"
                            })
                            .ToList();

                        return Ok(new { items = data });
                    }
                }
            }
            catch (Exception)
            {
                return Ok(new { items = new List<object>() });
            }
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
