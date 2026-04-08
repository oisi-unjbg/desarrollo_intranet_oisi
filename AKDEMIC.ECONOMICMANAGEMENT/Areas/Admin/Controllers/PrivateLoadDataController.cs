using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.PrivateLoadDataViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
//using MoreLinq;

//Este controlador solo sirve para subir data por excel ,de forma privada, no deberia estar en el sistema.
namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Admin")]
    [Route("admin/private-load")]
    public class PrivateLoadDataController : BaseController
    {
        private readonly IAccountingPlanService _accountingPlanService;
        private readonly ICurrentAccountService _currentAccountService;
        private readonly IClassifierService _classifierService;
        private readonly IConceptService _conceptService;
        private readonly IDependencyService _dependencyService;

        public PrivateLoadDataController(
            IAccountingPlanService accountingPlanService,
            ICurrentAccountService currentAccountService,
            IClassifierService classifierService,
            IConceptService conceptService,
            IDependencyService dependencyService
        ) : base()
        {
            _accountingPlanService = accountingPlanService;
            _currentAccountService = currentAccountService;
            _classifierService = classifierService;
            _conceptService = conceptService;
            _dependencyService = dependencyService;
        }

        public IActionResult Index() => View();

        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile(LoadDataViewModels viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            if (viewModel.File == null)
                return BadRequest("Debe seleccionar un archivo");

            bool uploadedFIle = false;

            switch (viewModel.Option)
            {
                //Planes contables
                case 1: uploadedFIle = await AccountingPlan(viewModel.File); break;
                //Cuentas corrientes
                case 2: uploadedFIle = await CurrentAccount(viewModel.File); break;
                //Clasificacdores
                case 3: uploadedFIle = await Classifier(viewModel.File); break;
                //Dependencias
                case 4: uploadedFIle = await Dependency(viewModel.File); break;
                //Conceptos
                case 5: uploadedFIle = await Concept(viewModel.File); break;
            }

            if (uploadedFIle)
                return Ok("Se ha cargado la data");
            else
                return BadRequest("A sucedido un error");
        }

        private async Task<bool> AccountingPlan(IFormFile file)
        {
            var planContableExcel = new List<AccountingPlanExcel>();

            if (file == null)
                return false;

            try
            {
                using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
                {
                    var workbookPart = spreadsheetDocument.WorkbookPart;

                    foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                    {
                        if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                            continue;

                        foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                        {
                            var cells = row.Elements<Cell>();

                            if (cells.ElementAt(0).CellValue == null)
                                continue;

                            string nameString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));

                            var acountingPlanExcelData = new AccountingPlanExcel
                            {
                                Name = nameString
                            };

                            planContableExcel.Add(acountingPlanExcelData);
                        }
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }

            planContableExcel = planContableExcel.Distinct().ToList();

            var acountingPlans = (await _accountingPlanService.GetAll()).ToList();

            //Eliminamos de nuestro excel cualquier data que ya esta registrada
            planContableExcel.RemoveAll(x => acountingPlans.Any(y => y.Name.ToUpper() == x.Name.ToUpper()));

            foreach (var planContable in planContableExcel)
            {
                var accountingPlanDB = acountingPlans.Where(x => x.Name == planContable.Name).FirstOrDefault();

                //si ya existe una dependencia con el mismo acronimo o mismo centro de costo
                if (accountingPlanDB == null)
                {
                    var accountingPlan = new AccountingPlan
                    {
                        Name = planContable.Name,

                    };

                    await _accountingPlanService.Add(accountingPlan);
                }              
            }

            if (planContableExcel.Count > 0)
                await _accountingPlanService.Update();

            return true;
        }

        private async Task<bool> CurrentAccount(IFormFile file)
        {
            var cuentaCorrienteExcel = new List<CurrentAccount>();

            if (file == null)
                return false;

            try
            {
                using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
                {
                    var workbookPart = spreadsheetDocument.WorkbookPart;

                    foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                    {
                        if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                            continue;

                        foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                        {
                            var cells = row.Elements<Cell>();

                            if (cells.ElementAt(0).CellValue == null)
                                continue;

                            string nameString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));

                            var currentAccountExcelData = new CurrentAccount
                            {
                                Name = nameString
                            };

                            cuentaCorrienteExcel.Add(currentAccountExcelData);
                        }
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }

            cuentaCorrienteExcel = cuentaCorrienteExcel.Distinct().ToList();

            var currentAccounts = (await _currentAccountService.GetAll()).ToList();

            //Eliminamos de nuestro excel cualquier data que ya esta registrada
            cuentaCorrienteExcel.RemoveAll(x => currentAccounts.Any(y => y.Name.ToUpper() == x.Name.ToUpper()));

            foreach (var cuentaCorriente in cuentaCorrienteExcel)
            {
                var currentAccountDB = currentAccounts.Where(x => x.Name == cuentaCorriente.Name).FirstOrDefault();

                //si ya existe una dependencia con el mismo acronimo o mismo centro de costo
                if (currentAccountDB == null)
                {
                    var currentAccount = new CurrentAccount
                    {
                        Name = cuentaCorriente.Name,

                    };

                    await _currentAccountService.Add(currentAccount);
                }
            }

            if (cuentaCorrienteExcel.Count > 0)
                await _currentAccountService.Update();

            return true;
        }

        private async Task<bool> Classifier(IFormFile file)
        {
            var clasificadoresExcel = new List<ClassifierExcel>();

            if (file == null)
                return false;

            try
            {
                using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
                {
                    var workbookPart = spreadsheetDocument.WorkbookPart;

                    foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                    {
                        if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                            continue;

                        foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                        {
                            var cells = row.Elements<Cell>();

                            if (cells.ElementAt(0).CellValue == null)
                                continue;

                            string codeString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));

                            if (codeString.Length > 50)
                                return false;

                            var classifierExcelData = new ClassifierExcel
                            {
                                Code = codeString
                            };

                            clasificadoresExcel.Add(classifierExcelData);
                        }
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }

            clasificadoresExcel = clasificadoresExcel.Distinct().ToList();

            var classifiers = (await _classifierService.GetAll()).ToList();

            //Eliminamos de nuestro excel cualquier data que ya esta registrada
            clasificadoresExcel.RemoveAll(x => classifiers.Any(y => y.Code.ToUpper() == x.Code.ToUpper()));

            foreach (var clasificador in clasificadoresExcel)
            {
                var classifierDB = classifiers.Where(x => x.Code == clasificador.Code).FirstOrDefault();

                //si ya existe una dependencia con el mismo acronimo o mismo centro de costo
                if (classifierDB == null)
                {
                    var classifier = new Classifier
                    {
                        Code = clasificador.Code,

                    };

                    await _classifierService.Add(classifier);
                }
            }

            if (clasificadoresExcel.Count > 0)
                await _classifierService.Update();

            return true;
        }

        private async Task<bool> Dependency(IFormFile file)
        {
            var dependenciasExcel = new List<DependencyExcel>();

            if (file == null)
                return false;

            try
            {
                using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
                {
                    var workbookPart = spreadsheetDocument.WorkbookPart;

                    foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                    {
                        if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                            continue;

                        foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                        {
                            var cells = row.Elements<Cell>();

                            if (cells.ElementAt(0).CellValue == null)
                                continue;

                            string acronymString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                            string nameString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));


                            if (acronymString.Length > 50)
                                return false;

                            var dependencyExcelData = new DependencyExcel
                            {
                                Name = nameString,
                                Acronym = acronymString
                            };

                            dependenciasExcel.Add(dependencyExcelData);
                        }
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }

            //var groupby = dependenciasExcel.GroupBy(x => new { x.Name, x.Acronym }).ToList();
            dependenciasExcel = dependenciasExcel.DistinctBy(x => x.Acronym).ToList();

            var dependencies = (await _dependencyService.GetAll()).ToList();

            //Eliminamos de nuestro excel cualquier data que ya esta registrada
            dependenciasExcel.RemoveAll(x => dependencies.Any(y => y.Acronym.ToUpper() == x.Acronym.ToUpper() &&
                                                y.Name.ToUpper() == x.Name.ToUpper()));

            foreach (var dependencia in dependenciasExcel)
            {
                var dependencyDB = dependencies.Where(x => x.Acronym == dependencia.Acronym &&
                                                   x.Name == dependencia.Name).FirstOrDefault();

                //si ya existe una dependencia con el mismo acronimo o mismo centro de costo
                if (dependencyDB == null)
                {
                    var dependency = new AKDEMIC.ENTITIES.Models.DocumentaryProcedure.Dependency
                    {
                        Acronym = dependencia.Acronym,
                        Name = dependencia.Name
                    };

                    await _dependencyService.Add(dependency);
                }
            }

            if (dependenciasExcel.Count > 0)
                await _dependencyService.Update();

            return true;
        }

        private async Task<bool> Concept(IFormFile file)
        {
            var conceptosExcel = new List<ConceptExcel>();

            if (file == null)
                return false;

            try
            {
                using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
                {
                    var workbookPart = spreadsheetDocument.WorkbookPart;

                    foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                    {
                        if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                            continue;

                        foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                        {
                            var cells = row.Elements<Cell>();

                            if (cells.ElementAt(0).CellValue == null || 
                                cells.ElementAt(1).CellValue == null ||
                                cells.ElementAt(2).CellValue == null ||
                                cells.ElementAt(3).CellValue == null ||
                                cells.ElementAt(4).CellValue == null )
                                continue;

                            string currentAccountString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                            string accountingPlanString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                            string descriptionString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                            string classifierString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));
                            string dependencyString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4));

                            if (classifierString.Length > 50)
                                return false;

                            var conceptExcelData = new ConceptExcel
                            {
                                CurrentAccountName = currentAccountString,
                                AccountingPlanName = accountingPlanString,
                                Description = descriptionString,
                                ClassifierCode = classifierString,
                                DependencyName = dependencyString
                            };

                            conceptosExcel.Add(conceptExcelData);
                        }
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }

            var concepts = (await _conceptService.GetAllWithIncludes()).ToList();

            //Eliminamos de nuestro excel cualquier data que ya esta registrada
            conceptosExcel.RemoveAll(x => concepts.Any(y => y.Description.ToUpper() == x.Description.ToUpper() &&
                                                      y.Dependency.Name.ToUpper() == x.DependencyName.ToUpper() &&
                                                      y.Classifier.Code.ToUpper() == x.ClassifierCode.ToUpper() &&
                                                      y.CurrentAccount.Name.ToUpper() == x.CurrentAccountName.ToUpper() &&
                                                      y.AccountingPlan.Name.ToUpper() == x.AccountingPlanName.ToUpper()));


            var dependencies = (await _dependencyService.GetAll()).ToList();
            var classifiers = (await _classifierService.GetAll()).ToList();
            var currentaccounts = (await _currentAccountService.GetAll()).ToList();
            var accountingpLans = (await _accountingPlanService.GetAll()).ToList();
            foreach (var concepto in conceptosExcel)
            {
                var conceptDB = concepts.Where(x => x.Description == concepto.Description &&
                                            x.Dependency.Name == concepto.DependencyName &&
                                            x.Classifier.Code == concepto.ClassifierCode &&
                                            x.CurrentAccount.Name == concepto.CurrentAccountName &&
                                            x.AccountingPlan.Name == concepto.AccountingPlanName).FirstOrDefault();

                //si ya existe una dependencia con el mismo acronimo o mismo centro de costo
                if (conceptDB == null)
                {
                    var dependency = dependencies.Where(x => x.Name == concepto.DependencyName).FirstOrDefault();
                    var classifier = classifiers.Where(x => x.Code == concepto.ClassifierCode).FirstOrDefault();
                    var currentAccount = currentaccounts.Where(x => x.Name == concepto.CurrentAccountName).FirstOrDefault();
                    var accountingPlan = accountingpLans.Where(x => x.Name == concepto.AccountingPlanName).FirstOrDefault();

                    if (dependency != null &&
                        classifier != null &&
                        currentAccount != null &&
                        accountingPlan != null
                        )
                    {
                        var concept = new Concept
                        {
                            Description = concepto.Description,
                            DependencyId = dependency.Id,
                            ClassifierId = classifier.Id,
                            CurrentAccountId = currentAccount.Id,
                            AccountingPlanId = accountingPlan.Id
                        };

                        await _conceptService.Add(concept);
                    }
                }
            }

            if (conceptosExcel.Count > 0)
                await _conceptService.Update();

            return true;
        }
    }
}
