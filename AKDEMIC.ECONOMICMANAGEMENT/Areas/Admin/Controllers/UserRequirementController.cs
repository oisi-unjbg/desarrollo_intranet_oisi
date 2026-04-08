using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.RequirementViewModel;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.SupplierViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.UserRequirementViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.BUDGET_OFFICE + "," +
        CORE.Helpers.ConstantHelpers.ROLES.COST_CENTER + "," +
        ConstantHelpers.ROLES.PROCUREMENTS_UNIT + "," +
        ConstantHelpers.ROLES.PROGRAMMING_UNIT + "," +
        ConstantHelpers.ROLES.SELECTION_PROCESS_UNIT + "," +
        ConstantHelpers.ROLES.LOGISTIC + "," +
        ConstantHelpers.ROLES.QUOTATIONS + "," +
        ConstantHelpers.ROLES.COMPARISON_CHART_QUOTES + "," +
        ConstantHelpers.ROLES.PURCHASE_ORDERS_A + "," +
        ConstantHelpers.ROLES.PURCHASE_ORDERS_B + "," +
        ConstantHelpers.ROLES.PURCHASE_ORDERS_C + "," +
        ConstantHelpers.ROLES.PURCHASE_ORDERS_D + "," +
        ConstantHelpers.ROLES.PREVIOUS_CONTROL + "," +
        ConstantHelpers.ROLES.REQUIREMENT_RECORD + "," +
        ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_A + "," +
        ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_B + "," +
        ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_C + "," +
        ConstantHelpers.ROLES.STORE + "," +
        CORE.Helpers.ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_D)]
    [Area("Admin")]
    [Route("listado-de-requerimientos-de-usuario")]
    public class UserRequirementController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IUserRequirementService _userRequirementService;
        private readonly IDependencyService _dependencyService;
        private readonly IRoleService _roleService;
        private readonly IUITService _uITService;
        private readonly IRequirementService _requirementService;
        private readonly IRequirementSupplierService _requirementSupplierService;
        private readonly IOrderService _orderService;
        private readonly ISupplierService _supplierService;
        private readonly IUserRequirementFileService _userRequirementFileService;
        private readonly IPhaseRequirementService _phaseRequirementService;
        private readonly IUserDependencyService _userDependencyService;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly ICatalogGoalService _catalogGoalService;
        private readonly IUserRequirementItemService _userRequirementItemService;
        private readonly ICatalogItemService _catalogItemService;
        private readonly ICatalogItemGoalService _catalogItemGoalService;
        private readonly IExecuteObservationService _executeObservationService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IConverter _dinkConverter;
        private readonly IClassifierService _classifierService;
        private readonly ICatalogActivityService _catalogActivityService;
        public UserRequirementController(
            UserManager<ApplicationUser> userManager,
            IUserRequirementService userRequirementService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IWebHostEnvironment environment,
            IDataTablesService dataTablesService,
            IDependencyService dependencyService,
            IRoleService roleService,
            IUITService uITService,
            IRequirementService requirementService,
            IRequirementSupplierService requirementSupplierService,
            IOrderService orderService,
            ISupplierService supplierService,
            IUserRequirementFileService userRequirementFileService,
            IPhaseRequirementService phaseRequirementService,
            IUserDependencyService userDependencyService,
            ICatalogGoalService catalogGoalService,
            IUserRequirementItemService userRequirementItemService,
            ICatalogItemService catalogItemService,
            ICatalogItemGoalService catalogItemGoalService,
            RoleManager<ApplicationRole> roleManager,
            IWebHostEnvironment hostingEnvironment,
            IExecuteObservationService executeObservationService,
            IViewRenderService viewRenderService,
            IConverter dinkConverter,
            IClassifierService classifierService,
            ICatalogActivityService catalogActivityService) : base(userManager, dataTablesService, roleManager)
        {
            _userRequirementService = userRequirementService;
            _dependencyService = dependencyService;
            _storageCredentials = storageCredentials;
            _roleService = roleService;
            _uITService = uITService;
            _requirementService = requirementService;
            _requirementSupplierService = requirementSupplierService;
            _orderService = orderService;
            _supplierService = supplierService;
            _userRequirementFileService = userRequirementFileService;
            _phaseRequirementService = phaseRequirementService;
            _userDependencyService = userDependencyService;
            _catalogGoalService = catalogGoalService;
            _userRequirementItemService = userRequirementItemService;
            _catalogItemService = catalogItemService;
            _catalogItemGoalService = catalogItemGoalService;
            _hostingEnvironment = hostingEnvironment;
            _executeObservationService = executeObservationService;
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _classifierService = classifierService;
            _catalogActivityService = catalogActivityService;
        }
        public IActionResult Index()
        {

            var IsCostCenter = false;
            var IsProgramUnit = false;
            var IsBudgetOffice = false;
            var IsLogistic = false;
            var IsMarketResearchProgramingA = false;
            var IsMarketResearchProgramingB = false;
            var IsMarketResearchProgramingC = false;
            var IsMarketResearchProgramingD = false;
            var IsQuotations = false;
            var IsComparisonChartQuotes = false;
            var IsPurchaseOrdersA = false;
            var IsPurchaseOrdersB = false;
            var IsPurchaseOrdersC = false;
            var IsPurchaseOrdersD = false;
            var IsPreviousControl = false;
            var IsRequirementRecord = false;

            if (User.IsInRole(ConstantHelpers.ROLES.COST_CENTER))
            {
                IsCostCenter = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.PROGRAMMING_UNIT))
            {
                IsProgramUnit = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.BUDGET_OFFICE))
            {
                IsBudgetOffice = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.LOGISTIC))
            {
                IsLogistic = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_A))
            {
                IsMarketResearchProgramingA = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_B))
            {
                IsMarketResearchProgramingB = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_C))
            {
                IsMarketResearchProgramingC = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_D))
            {
                IsMarketResearchProgramingD = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.QUOTATIONS))
            {
                IsQuotations = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.COMPARISON_CHART_QUOTES))
            {
                IsComparisonChartQuotes = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_A))
            {
                IsPurchaseOrdersA = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_B))
            {
                IsPurchaseOrdersA = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_C))
            {
                IsPurchaseOrdersA = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_D))
            {
                IsPurchaseOrdersA = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.PREVIOUS_CONTROL))
            {
                IsPreviousControl = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.REQUIREMENT_RECORD))
            {
                IsRequirementRecord = true;
            }

            ViewBag.IsCostCenter = IsCostCenter;
            ViewBag.IsProgramUnit = IsProgramUnit;
            ViewBag.IsBudgetOffice = IsBudgetOffice;
            ViewBag.IsLogistic = IsLogistic;
            ViewBag.IsMarketResearchProgramingA = IsMarketResearchProgramingA;
            ViewBag.IsMarketResearchProgramingB = IsMarketResearchProgramingB;
            ViewBag.IsMarketResearchProgramingC = IsMarketResearchProgramingC;
            ViewBag.IsMarketResearchProgramingD = IsMarketResearchProgramingD;
            ViewBag.IsQuotations = IsQuotations;
            ViewBag.IsComparisonChartQuotes = IsComparisonChartQuotes;
            ViewBag.IsPurchaseOrdersA = IsPurchaseOrdersA;
            ViewBag.IsPurchaseOrdersB = IsPurchaseOrdersB;
            ViewBag.IsPurchaseOrdersC = IsPurchaseOrdersC;
            ViewBag.IsPurchaseOrdersD = IsPurchaseOrdersD;
            ViewBag.IsPreviousControl = IsPreviousControl;
            ViewBag.IsRequirementRecord = IsRequirementRecord;
            return View();
        }


        [HttpGet("creacion-de-requerimiento")]
        public IActionResult RequirementCreation()
        {
            return View();
        }

        [HttpGet("obtener-dependencias")]
        public async Task<IActionResult> GetDependencies()
        {
            var data = await _dependencyService.GetCostCenterSelect();

            return Ok(data);
        }

        [HttpGet("centro-costo/edicion-de-requerimiento/{id}")]
        public async Task<IActionResult> RequirementEdit(Guid id)
        {
            var CurrentRolIndex = 0;
            var Rol = new ApplicationRole();
            if (User.IsInRole(ConstantHelpers.ROLES.COST_CENTER))
            {
                Rol = await _roleService.GetByName(ConstantHelpers.ROLES.COST_CENTER);
                CurrentRolIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.COST_CENTER;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PROGRAMMING_UNIT))
            {
                Rol = await _roleService.GetByName(ConstantHelpers.ROLES.PROGRAMMING_UNIT);
                CurrentRolIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PROGRAMMING_UNIT;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.BUDGET_OFFICE))
            {
                Rol = await _roleService.GetByName(ConstantHelpers.ROLES.BUDGET_OFFICE);
                CurrentRolIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.BUDGET_OFFICE;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PROCUREMENTS_UNIT))
            {
                Rol = await _roleService.GetByName(ConstantHelpers.ROLES.PROCUREMENTS_UNIT);
                CurrentRolIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PROCUREMENTS_UNIT;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.LOGISTIC))
            {
                Rol = await _roleService.GetByName(ConstantHelpers.ROLES.PROCUREMENTS_UNIT);
                CurrentRolIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.LOGISTIC;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_A))
            {
                Rol = await _roleService.GetByName(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_A);
                CurrentRolIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.MARKET_RESEARCH_PROGRAMMING_A;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_B))
            {
                Rol = await _roleService.GetByName(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_B);
                CurrentRolIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.MARKET_RESEARCH_PROGRAMMING_B;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_C))
            {
                Rol = await _roleService.GetByName(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_C);
                CurrentRolIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.MARKET_RESEARCH_PROGRAMMING_C;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_D))
            {
                Rol = await _roleService.GetByName(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_D);
                CurrentRolIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.MARKET_RESEARCH_PROGRAMMING_D;
            }
            else
            {
                Rol = await _roleService.GetByName(ConstantHelpers.ROLES.SELECTION_PROCESS_UNIT);
                CurrentRolIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.SELECTION_PROCESS_UNIT;
            }

            ViewBag.CurrentRolIndex = CurrentRolIndex;

            var entity = await _userRequirementService.GetUserRequirementById(id);

            var model = new RequirementViewModel();
            model.Id = entity.Id;
            model.Description = entity.Requirement.Description;
            model.Folio = entity.Requirement.Folio;
            model.Subject = entity.Requirement.Subject;
            model.CodeNumber = entity.Requirement.CodeNumber;
            model.Need = entity.Requirement.Need;
            model.IsInRol = (entity.RoleId == Rol.Id) ? true : false;
            model.Type = entity.Requirement.Type == 1 ? "Bienes" : "Servicios";
            return View(model);
        }

        [HttpGet("unidad-de-programacion/edicion-de-requerimiento/{id}")]
        public async Task<IActionResult> RequirementProgramUnitEdit(Guid id)
        {
            var entity = await _userRequirementService.GetUserRequirementById(id);

            var model = new RequirementViewModel();
            model.Id = entity.Id;
            model.StatusInt = entity.Status;
            if (entity.SubStatus.HasValue)
            {
                model.SubStatusInt = entity.SubStatus.Value;
            }
            model.ForeCast = entity.IsForecast;
            if (entity.Cost.HasValue)
            {
                model.Cost = entity.Cost;
            }
            model.Comment = entity.Comment;
            model.IsPac = entity.IsPAC;
            model.Cost = entity.Cost;
            return View(model);
        }

        [HttpGet("adquisicion/asignacion-de-oferta/{id}")]
        public async Task<IActionResult> AsignOfert(Guid id)
        {
            var entity = await _userRequirementService.GetUserRequirementById(id);
            var model = new OrderViewModel();
            model.UserRequirementId = entity.Id;
            ViewBag.Type = entity.Requirement.Type == 1 ? "Orden de compra" : "Orden de servicio";
            return View(model);
        }

        [HttpGet("obtener-requerimientos-usuario")]
        public async Task<IActionResult> GetRequirements(Guid dependencyId, int filterValue, string code, int status)
        {

            var UserRequirementIndex = 0;

            if (User.IsInRole(ConstantHelpers.ROLES.COST_CENTER))
            {

                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.COST_CENTER;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PROGRAMMING_UNIT))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PROGRAMMING_UNIT;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.BUDGET_OFFICE))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.BUDGET_OFFICE;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PROCUREMENTS_UNIT))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PROCUREMENTS_UNIT;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.LOGISTIC))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.LOGISTIC;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_A))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.MARKET_RESEARCH_PROGRAMMING_A;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_B))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.MARKET_RESEARCH_PROGRAMMING_B;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_C))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.MARKET_RESEARCH_PROGRAMMING_C;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_D))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.MARKET_RESEARCH_PROGRAMMING_D;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.QUOTATIONS))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.QUOTATIONS;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.COMPARISON_CHART_QUOTES))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.COMPARATIVE_CHART_QUOTATIONS;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_A))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PURCHASE_ORDERS_A;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_B))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PURCHASE_ORDERS_B;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_C))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PURCHASE_ORDERS_C;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_D))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PURCHASE_ORDERS_D;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PREVIOUS_CONTROL))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PREVIOUS_CONTROL;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.REQUIREMENT_RECORD))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.REQUIREMENT_RECORD;
            }
            else
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.SELECTION_PROCESS_UNIT;
            }

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _userRequirementService.GetRequirementDatatable(sentParameters, UserRequirementIndex, dependencyId, filterValue, code, status);

            return Ok(result);

        }


        [HttpPost("derivar-estado-requerimiento")]
        public async Task<IActionResult> DeriveAndStatus(Guid urqid, int option, Guid dependencyId, int? toDerive = null, string motive = null)
        {
            try
            {
                await Derive(urqid, dependencyId, toDerive, motive);
                await ChangerStatus(urqid, option, toDerive);
            }
            catch (Exception)
            {

            }

            return Ok();
        }

        [HttpPost("importar-ordenes")]
        public async Task<IActionResult> ImportExcelOrders(IFormFile file) 
        {
            /*
                Se deberia asignar la orden al userRequirement, solo en aquellas que no tengan order y puedan ser derivadas ? dependiendo del rol que esta en el requerimiento del usuario
                todo el editado es en base al useRequirement con la data del excel.
            */
            var errors = new List<dynamic>();
            using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;
                var currentRow = 2;
                foreach (Sheet s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;
                    foreach (Row row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        try
                        {
                            var cells = row.Elements<Cell>();

                            var orderNumber = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                            var requirementCodeNumber = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                            var itemCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                            var cost = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));

                            //y otros campos

                            currentRow++;
                        }
                        catch (Exception)
                        {
                            errors.Add($"Fila : {currentRow}");
                            currentRow++;
                            continue;
                        }
                    }
                }
            }

            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }

            //Validaciones

            //Depende de la data
            //For y asignar la orden

            return Ok();
        }

        [HttpPost("derivar-estado-requerimientos")]
        public async Task<IActionResult> DeriveAndStatusRequirement(Guid urqid, int option, Guid dependencyId, int? toDerive = null, string motive = null)
        {
            try
            {
                await ChangerStatusRequirement(urqid, option);
            }
            catch (Exception)
            {

            }

            return Ok();
        }

        [HttpPost("derivar-estado-requerimientos2")]
        public async Task<IActionResult> DeriveAndStatusRequirementa(Guid urqid, int option, Guid dependencyId, int? toDerive = null, string motive = null)
        {
            try
            {
                await ChangerStatusRequirement(urqid, option);
                await DeriveRequirement(urqid, dependencyId, motive);
            }
            catch (Exception)
            {

            }

            return Ok();
        }

        [HttpPost("derivar-requerimiento/{urqid}")]
        public async Task<IActionResult> Derive(Guid urqid, Guid? dependencyId = null, int? toDerive = null, string motive = null)
        {
            var proc = false;
            ApplicationRole Rol = new ApplicationRole();
            ApplicationRole RolAuxiliar = new ApplicationRole();

            if (User.IsInRole(ConstantHelpers.ROLES.COST_CENTER))
            {
                Rol = await _roleService.GetRolByName(ConstantHelpers.ROLES.LOGISTIC);
            }

            if (User.IsInRole(ConstantHelpers.ROLES.PROGRAMMING_UNIT))
            {

                if (toDerive == 1)
                    Rol = await _roleService.GetRolByName(ConstantHelpers.ROLES.SELECTION_PROCESS_UNIT);
                if (toDerive == 2)
                    Rol = await _roleService.GetRolByName(ConstantHelpers.ROLES.PROCUREMENTS_UNIT);
                if (toDerive == 3)
                    Rol = await _roleService.Get(dependencyId.ToString()); //VARIOS ESTUDIO DE MERCADO
                if (toDerive == 4)
                    Rol = await _roleService.GetRolByName(ConstantHelpers.ROLES.REQUIREMENT_RECORD);
                if (toDerive == 5)
                    Rol = await _roleService.GetRolByName(ConstantHelpers.ROLES.LOGISTIC);
                if (toDerive == 6)
                    Rol = await _roleService.Get(dependencyId.ToString()); //VARIOS ESTUDIO DE MERCADO 2da vez
            }

            if (User.IsInRole(ConstantHelpers.ROLES.BUDGET_OFFICE))
            {
                Rol = await _roleService.GetRolByName(ConstantHelpers.ROLES.PROCUREMENTS_UNIT);
                RolAuxiliar = await _roleService.GetRolByName(ConstantHelpers.ROLES.SELECTION_PROCESS_UNIT);
            }

            if (User.IsInRole(ConstantHelpers.ROLES.SELECTION_PROCESS_UNIT))
            {
                //if (toDerive == 1)
                //{
                Rol = await _roleService.GetRolByName(ConstantHelpers.ROLES.PROGRAMMING_UNIT);
                //}
                //else
                //{
                //    Rol = await _roleService.GetRolByName(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_A); //VARIOS ESTUDIO DE MERCADO
                //}
            }
            if (User.IsInRole(ConstantHelpers.ROLES.LOGISTIC))
            {
                if (toDerive == 1)
                {
                    Rol = await _roleService.GetRolByName(ConstantHelpers.ROLES.PROGRAMMING_UNIT);
                }
                if (toDerive == 2)
                {
                    Rol = await _roleService.GetRolByName(ConstantHelpers.ROLES.SELECTION_PROCESS_UNIT);
                }
                if (toDerive == 7)
                {
                    Rol = await _roleService.GetRolByName(ConstantHelpers.ROLES.PROCUREMENTS_UNIT);
                }
                if (toDerive == null)
                {
                    if (dependencyId != Guid.Empty)
                    {
                        Rol = await _roleService.Get(dependencyId.ToString());
                        proc = true;
                    }

                }

            }
            if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_A))
            {
                if (toDerive == 7)
                    Rol = await _roleService.GetRolByName(ConstantHelpers.ROLES.PROGRAMMING_UNIT);
                else
                    Rol = await _roleService.Get(dependencyId.ToString());
            }
            if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_B))
            {
                if (toDerive == 7)
                    Rol = await _roleService.GetRolByName(ConstantHelpers.ROLES.PROGRAMMING_UNIT);
                else
                    Rol = await _roleService.Get(dependencyId.ToString());
            }
            if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_C))
            {
                if (toDerive == 7)
                    Rol = await _roleService.GetRolByName(ConstantHelpers.ROLES.PROGRAMMING_UNIT);
                else
                    Rol = await _roleService.Get(dependencyId.ToString());
            }
            if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_D))
            {
                if (toDerive == 7)
                    Rol = await _roleService.GetRolByName(ConstantHelpers.ROLES.PROGRAMMING_UNIT);
                else
                    Rol = await _roleService.Get(dependencyId.ToString());
            }
            if (User.IsInRole(ConstantHelpers.ROLES.PROCUREMENTS_UNIT))
            {
                Rol = await _roleService.Get(dependencyId.ToString());
            }
            if (User.IsInRole(ConstantHelpers.ROLES.QUOTATIONS))
            {
                Rol = await _roleService.Get(dependencyId.ToString());
            }
            if (User.IsInRole(ConstantHelpers.ROLES.COMPARISON_CHART_QUOTES))
            {
                Rol = await _roleService.Get(dependencyId.ToString());
            }
            if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_A))
            {
                Rol = await _roleService.Get(dependencyId.ToString());
            }
            if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_B))
            {
                Rol = await _roleService.Get(dependencyId.ToString());
            }
            if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_C))
            {
                Rol = await _roleService.Get(dependencyId.ToString());
            }
            if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_D))
            {
                Rol = await _roleService.Get(dependencyId.ToString());
            }

            if (User.IsInRole(ConstantHelpers.ROLES.PREVIOUS_CONTROL))
            {
                Rol = await _roleService.Get(dependencyId.ToString());
            }
            if (User.IsInRole(ConstantHelpers.ROLES.REQUIREMENT_RECORD))
            {
                Rol = await _roleService.GetRolByName(ConstantHelpers.ROLES.PROGRAMMING_UNIT);
            }
            var userRequeriment = await _userRequirementService.Get(urqid);

            if (User.IsInRole(ConstantHelpers.ROLES.BUDGET_OFFICE))
            {
                if (userRequeriment.Cost.HasValue)
                {
                    var uit = await _uITService.LastOrDefaultAsync();
                    if ((userRequeriment.Cost.Value / uit.Value) < 8)
                    {
                        userRequeriment.RoleId = Rol.Id;
                    }
                    else
                    {
                        userRequeriment.RoleId = RolAuxiliar.Id;
                    }
                }
                else
                {
                    return BadRequest("Revisar el costo relacionado para poder realizar la derivación");
                }

            }
            userRequeriment.RoleId = Rol.Id;
            userRequeriment.UpdateStatus = DateTime.UtcNow;
            if (Rol.Name == ConstantHelpers.ROLES.PREVIOUS_CONTROL)
            {
                userRequeriment.UpdateStatus = DateTime.UtcNow;
                userRequeriment.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.FINALIZED;
            }
            if (Rol.Name == ConstantHelpers.ROLES.PROGRAMMING_UNIT && proc)
            {
                userRequeriment.UpdateStatus = DateTime.UtcNow;
                userRequeriment.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.REGISTER;
            }

            if (Rol.Name == ConstantHelpers.ROLES.REQUIREMENT_RECORD)
            {
                userRequeriment.UpdateStatus = DateTime.UtcNow;
                userRequeriment.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.PENDING;
            }

            if (!string.IsNullOrEmpty(motive))
                userRequeriment.AcceptanceRejectionReason = motive;


            try
            {
                await _userRequirementService.Update(userRequeriment);
            }
            catch (DbUpdateException)
            {

                throw; //couldn’t handle that error, so rethrow
            }
            return Ok();
        }

        [HttpPost("derivar-requerimientos/{urqid}")]
        public async Task<IActionResult> DeriveRequirement(Guid urqid, Guid? dependencyId = null, string motive = null)
        {
            ApplicationRole Rol = new ApplicationRole();
            ApplicationRole RolAuxiliar = new ApplicationRole();

            if (User.IsInRole(ConstantHelpers.ROLES.COST_CENTER))
            {
                Rol = await _roleService.GetRolByName(ConstantHelpers.ROLES.LOGISTIC);
            }

            if (dependencyId != null)
            {
                Rol = await _roleService.Get(dependencyId.ToString());
            }

            var userRequeriment = await _userRequirementService.Get(urqid);
            var userrequerimients = await _userRequirementService.GetListByRequirementId(userRequeriment.RequirementId);
            foreach (var item in userrequerimients)
            {
                item.RoleId = Rol.Id;
                item.UpdateStatus = DateTime.UtcNow;
                if (!string.IsNullOrEmpty(motive))
                    item.AcceptanceRejectionReason = motive;
            }
            await _userRequirementService.Update(userRequeriment);

            return Ok();
        }

        [HttpPost("cambiar-estado/{id}")]
        public async Task<IActionResult> ChangerStatus(Guid id, int option, int? toDrive = null, string motive = null)
        {
            var userRequirement = await _userRequirementService.GetUserRequirementById(id);
            if (!string.IsNullOrEmpty(motive))
                userRequirement.AcceptanceRejectionReason = motive;

            if (User.IsInRole(ConstantHelpers.ROLES.PROCUREMENTS_UNIT) && userRequirement.Role.Name == ConstantHelpers.ROLES.LOGISTIC)
            {
                option = 11;
            }

            if (User.IsInRole(ConstantHelpers.ROLES.PROGRAMMING_UNIT) && userRequirement.Role.Name == ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_A && toDrive == 6 ||
               User.IsInRole(ConstantHelpers.ROLES.PROGRAMMING_UNIT) && userRequirement.Role.Name == ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_B && toDrive == 6 ||
               User.IsInRole(ConstantHelpers.ROLES.PROGRAMMING_UNIT) && userRequirement.Role.Name == ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_C && toDrive == 6 ||
               User.IsInRole(ConstantHelpers.ROLES.PROGRAMMING_UNIT) && userRequirement.Role.Name == ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_D && toDrive == 6)
            {
                option = 13;
            }



            if (User.IsInRole(ConstantHelpers.ROLES.PROCUREMENTS_UNIT) && userRequirement.Role.Name == ConstantHelpers.ROLES.PURCHASE_ORDERS_A ||
                User.IsInRole(ConstantHelpers.ROLES.PROCUREMENTS_UNIT) && userRequirement.Role.Name == ConstantHelpers.ROLES.PURCHASE_ORDERS_B ||
                User.IsInRole(ConstantHelpers.ROLES.PROCUREMENTS_UNIT) && userRequirement.Role.Name == ConstantHelpers.ROLES.PURCHASE_ORDERS_C ||
                User.IsInRole(ConstantHelpers.ROLES.PROCUREMENTS_UNIT) && userRequirement.Role.Name == ConstantHelpers.ROLES.PURCHASE_ORDERS_D)
            {
                option = 1;
                userRequirement.Status = 1;
            }

            if (userRequirement.Status != 9 && userRequirement.Status != 10)
            {
                switch (option)
                {
                    case 1:
                        userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.REQUESTED;
                        userRequirement.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 2:
                        userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.ACCEPTED;
                        userRequirement.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 3:
                        userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.NOT_APPLICABLE;
                        userRequirement.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 4:
                        userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.PENDING_SIGNATURE;
                        userRequirement.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 5:
                        userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.PENDING;
                        userRequirement.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 6:
                        userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.PENDING_REGISTER;
                        userRequirement.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 7:
                        userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.EXECUTION;
                        userRequirement.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 8:
                        userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.TO_DERIVE;
                        userRequirement.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 10:
                        userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.REGISTER;
                        userRequirement.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 11:
                        userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.PENDING_CERTIFICATION;
                        userRequirement.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 12:
                        userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.CERTIFICATION;
                        userRequirement.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 13:
                        userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.PENDING_APPROVAL;
                        userRequirement.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 14:
                        userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.FILE_DEVELOPMEN;
                        userRequirement.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 15:
                        userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.APPROVE_CASEFILE;
                        userRequirement.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 16:
                        userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.APPROVED_RECORD;
                        userRequirement.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 17:
                        userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.TO_QUOTE;
                        userRequirement.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 18:
                        userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.DERIVED_TO_RESPONSABLE_SELECCION;
                        userRequirement.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 19:
                        userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.DERIVED_TO_RESPONSABLE_OEC;
                        userRequirement.UpdateStatus = DateTime.UtcNow;
                        break;
                }
            }

            await _userRequirementService.Update(userRequirement);
            return Ok();

        }

        [HttpPost("cambiar-estados/{id}")]
        public async Task<IActionResult> ChangerStatusRequirement(Guid id, int option, string motive = null)
        {
            var userRequirement = await _userRequirementService.GetUserRequirementById(id);
            var userrequerimients = await _userRequirementService.GetListByRequirementId(userRequirement.RequirementId);


            foreach (var item in userrequerimients)
            {
                if (!string.IsNullOrEmpty(motive))
                    item.AcceptanceRejectionReason = motive;

                switch (option)
                {
                    case 1:
                        item.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.REQUESTED;
                        item.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 2:
                        item.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.ACCEPTED;
                        item.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 3:
                        item.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.NOT_APPLICABLE;
                        item.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 4:
                        item.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.PENDING_SIGNATURE;
                        item.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 5:
                        item.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.PENDING;
                        item.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 6:
                        item.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.PENDING_REGISTER;
                        item.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 7:
                        item.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.EXECUTION;
                        item.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 8:
                        item.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.TO_DERIVE;
                        item.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 10:
                        item.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.REGISTER;
                        item.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 11:
                        item.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.PENDING_CERTIFICATION;
                        item.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 12:
                        item.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.CERTIFICATION;
                        item.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 13:
                        item.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.PENDING_APPROVAL;
                        item.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 14:
                        item.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.FILE_DEVELOPMEN;
                        item.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 15:
                        item.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.APPROVE_CASEFILE;
                        item.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 16:
                        item.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.APPROVED_RECORD;
                        item.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 17:
                        item.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.TO_QUOTE;
                        item.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 18:
                        item.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.DERIVED_TO_RESPONSABLE_SELECCION;
                        item.UpdateStatus = DateTime.UtcNow;
                        break;
                    case 19:
                        item.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.DERIVED_TO_RESPONSABLE_OEC;
                        item.UpdateStatus = DateTime.UtcNow;
                        break;
                }
                await _userRequirementService.Update(item);
            }

            return Ok();

        }

        [HttpPost()]
        public async Task<IActionResult> Addcam(RequirementAddCamViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("No se pudo agregar los campos adicionales del requerimiento");
            }
            var processType = ConstantHelpers.USER_REQUIREMENTS.PROCESSTYPE.VALUES[int.Parse(model.ProcessType)];
            var userRequeriment = await _userRequirementService.Get(model.Urqid);
            userRequeriment.ProcessType = processType;
            userRequeriment.ProcessNomenclature = model.ProcessNomenclature;
            userRequeriment.PurposeHiring = model.PurposeHiring;
            userRequeriment.AmountReferenceValue = decimal.Parse(model.AmountReferenceValue);
            if (userRequeriment.Status == ConstantHelpers.USER_REQUIREMENTS.STATUS.PENDING_DEVELOPMENT)
                userRequeriment.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.ACCEPTED;
            if (userRequeriment.Status == ConstantHelpers.USER_REQUIREMENTS.STATUS.PENDING_APPROVAL)
                userRequeriment.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.FILE_DEVELOPMEN;
            userRequeriment.Relation = byte.Parse(model.Relation);
            userRequeriment.References = model.References;
            await _userRequirementService.Update(userRequeriment);

            return Ok();
        }

        [HttpGet("proveedores/{id}")]
        public IActionResult Suppliers(Guid id)
        {
            ViewBag.UserRequirementId = id;
            return View();
        }

        [HttpGet("get-unidades")]
        public async Task<IActionResult> GetUnidades()
        {
            var data = await _roleService.GetUnits();

            return Ok(data);
        }

        [HttpGet("get-unidades-mark")]
        public async Task<IActionResult> GetUnidadesMark()
        {
            var data = await _roleService.GetUnitMark();

            return Ok(data);
        }

        [HttpGet("get-unidades-purchase")]
        public async Task<IActionResult> GetUnidadesPurchase()
        {
            var data = await _roleService.GetUnitsPurchase();

            return Ok(data);
        }

        [HttpGet("get-unidades-adqui")]
        public async Task<IActionResult> GetAdqui()
        {
            var UserRequirementIndex = 0;

            if (User.IsInRole(ConstantHelpers.ROLES.QUOTATIONS))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.QUOTATIONS;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.COMPARISON_CHART_QUOTES))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.COMPARATIVE_CHART_QUOTATIONS;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_A))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PURCHASE_ORDERS_A;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_B))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PURCHASE_ORDERS_B;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_C))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PURCHASE_ORDERS_C;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_D))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PURCHASE_ORDERS_D;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PREVIOUS_CONTROL))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PREVIOUS_CONTROL;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PROCUREMENTS_UNIT))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PROCUREMENTS_UNIT;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.COST_CENTER))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.COST_CENTER;
            }

            var data = await _roleService.GetAdqui(UserRequirementIndex);


            return Ok(data);
        }
        [HttpGet("get-estudios-mercado")]
        public async Task<IActionResult> GetMarketResearchProgramiming()
        {
            var data = await _roleService.GetMarketResearchProgramiming();
            return Ok(data);
        }

        [HttpPost("guardar-proveedor")]
        public async Task<IActionResult> SaveSupplier(RequirementSupplierViewModel model)
        {
            var requirement = await _requirementService.GetRequirementWithDataById(model.Id);
            if (await _requirementSupplierService.AnySupplierId(model.SupplierId, requirement.Id))
                return BadRequest("No se puede agregar al mismo Proveedor");
            var entity = new RequirementSupplier();
            entity.SupplierId = model.SupplierId;
            entity.RequirementId = requirement.Id;
            await _requirementSupplierService.Insert(entity);
            return Ok();
        }

        [HttpPost("eliminar-proveedor")]
        public async Task<IActionResult> SaveSupplier(Guid id)
        {
            var requirementSupplier = await _requirementSupplierService.Get(id);
            if (requirementSupplier == null)
                return BadRequest("No se puede encontrar al Proveedor");

            await _requirementSupplierService.Delete(requirementSupplier);

            return Ok();
        }

        [HttpGet("obtener-proveedores-por-requerimiento/{urquid}")]
        public async Task<IActionResult> GetSupplierListByRequirement(Guid urquid, string searchValue)
        {
            var requirement = await _requirementService.GetRequirementWithDataById(urquid);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _requirementSupplierService.GetSupplierDatatable(sentParameters, requirement.Id, searchValue);

            return Ok(result);
        }

        [HttpGet("obtener-proveedores-lista/{urquid}")]
        public async Task<IActionResult> GetSelectSupplierListByRequirement(Guid urquid)
        {
            var requirement = await _requirementService.GetRequirementWithDataById(urquid);
            var result = await _requirementSupplierService.GetSelectSupplier(requirement.Id);
            return Ok(result);
        }

        [HttpGet("detalle-del-requerimiento/get/{id}")]
        public async Task<IActionResult> DetailRequirementGet(Guid id)
        {
            var entity = await _userRequirementService.GetUserRequirementById(id);
            var amount = Convert.ToString(entity.AmountReferenceValue);
            var model = new
            {
                processType = !string.IsNullOrEmpty(entity.ProcessType) ? entity.ProcessType : "",
                processNomenclature = !string.IsNullOrEmpty(entity.ProcessNomenclature) ? entity.ProcessNomenclature : "",
                purposeHiring = !string.IsNullOrEmpty(entity.PurposeHiring) ? entity.PurposeHiring : "",
                amountReferenceValue = amount != "0" ? amount : "",
                relation = entity.Relation,
                references = !string.IsNullOrEmpty(entity.References) ? entity.References : ""
            };

            return Ok(model);
        }

        [HttpGet("detalle-del-requerimiento/{id}")]
        public async Task<IActionResult> DetailRequirement(Guid id)
        {

            var entity = await _userRequirementService.GetWithIncludesId(id);

            var model = new RequirementViewModel();
            model.Id = entity.Id;
            model.AcceptanceRejectionReason = entity.AcceptanceRejectionReason;
            model.Description = entity.Requirement.Description;
            model.CodeNumber = entity.Requirement.CodeNumber;
            model.Folio = entity.Requirement.Folio;
            model.Subject = entity.Requirement.Subject;
            model.Need = entity.Requirement.Need;
            model.DependencyId = entity.Requirement.DependencyId.Value;
            model.Type = entity.Requirement.Type == 1 ? "Bienes" : "Servicios";
            if (entity.SubStatus.HasValue)
            {
                model.SubStatusString = ConstantHelpers.USER_REQUIREMENTS.SUBSTATUS.VALUES[entity.SubStatus.Value];
            }

            model.ForeCastString = ConstantHelpers.USER_REQUIREMENTS.ISFORECAST.VALUES[entity.IsForecast];
            model.Need = entity.Requirement.Need;
            model.Supplier = "";
            if (entity.Requirement.SupplierId.HasValue)
            {
                model.SupplierId = entity.Requirement.SupplierId.Value;
                var supplier = await _supplierService.Get(entity.Requirement.SupplierId.Value);
                model.Supplier = supplier.Name;
            }
            model.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.VALUES[entity.Status];
            if (entity.Cost.HasValue)
            {
                model.Cost = entity.Cost.Value;
            }
            else
            {
                model.Cost = 0;
            }
            model.IsPac = entity.IsPAC;
            if (!String.IsNullOrEmpty(entity.Comment))
            {
                model.Comment = entity.Comment;
            }

            model.RequirementAddCam.ProcessType = !string.IsNullOrEmpty(entity.ProcessType) ? entity.ProcessType : "";
            model.RequirementAddCam.ProcessNomenclature = !string.IsNullOrEmpty(entity.ProcessNomenclature) ? entity.ProcessNomenclature : "";
            model.RequirementAddCam.PurposeHiring = !string.IsNullOrEmpty(entity.PurposeHiring) ? entity.PurposeHiring : "";
            var amount = Convert.ToString(entity.AmountReferenceValue);
            model.RequirementAddCam.AmountReferenceValue = amount != "0" ? amount : "";

            model.RequirementAddCam.Relation = entity.Relation == 1 ? "Item" : (entity.Relation == 2 ? "Paquete" : "");
            model.RequirementAddCam.References = !string.IsNullOrEmpty(entity.References) ? entity.References : "";

            var requeriment = await _requirementService.Get(entity.RequirementId);


            var phaseRequeriment = await _phaseRequirementService.GetPhaseRequirementById(requeriment.PhaseRequirementId.HasValue ? requeriment.PhaseRequirementId.Value : Guid.Empty);
            if (phaseRequeriment != null)
            {
                model.RequirementSupplier.Awarded = !string.IsNullOrEmpty(phaseRequeriment.Awarded) ? phaseRequeriment.Awarded : "";
                model.RequirementSupplier.AwardedDate = phaseRequeriment.AwardedDate.HasValue ? phaseRequeriment.AwardedDate.ToLocalDateFormat() : "";
                model.RequirementSupplier.ContractNumber = phaseRequeriment.ContractNumber.HasValue ? Convert.ToString(phaseRequeriment.ContractNumber.Value) : "";
                model.RequirementSupplier.GrantingGoodPro = phaseRequeriment.GrantingGoodPro;
                model.RequirementSupplier.GrantingGoodProDate = phaseRequeriment.GrantingGoodProDate.HasValue ? phaseRequeriment.GrantingGoodProDate.ToLocalDateFormat() : "";
                model.RequirementSupplier.ServiceOrPurchaseOrder = !string.IsNullOrEmpty(phaseRequeriment.ServiceOrPurchaseOrder) ? phaseRequeriment.ServiceOrPurchaseOrder : "";
                model.RequirementSupplier.ServiceOrPurchaseOrderNumber = phaseRequeriment.ServiceOrPurchaseOrderNumber.HasValue ? Convert.ToString(phaseRequeriment.ServiceOrPurchaseOrderNumber.Value) : "";
                model.RequirementSupplier.Spoiled = !string.IsNullOrEmpty(phaseRequeriment.Spoiled) ? phaseRequeriment.Spoiled : "";
                model.RequirementSupplier.SpoiledDate = phaseRequeriment.SpoiledDate.HasValue ? phaseRequeriment.SpoiledDate.ToLocalDateFormat() : "";
                model.RequirementSupplier.Summoned = !string.IsNullOrEmpty(phaseRequeriment.Summoned) ? phaseRequeriment.Summoned : "";
                model.RequirementSupplier.SummonedDate = phaseRequeriment.SummonedDate.HasValue ? phaseRequeriment.SummonedDate.ToLocalDateFormat() : "";
                model.RequirementSupplier.DescriptionAwarded = !string.IsNullOrEmpty(phaseRequeriment.DescriptionAwarded) ? phaseRequeriment.DescriptionAwarded : "";
                switch (phaseRequeriment.RatioAwarded)
                {
                    case 1:
                        model.RequirementSupplier.RatioAwardedString = "Cancelado";
                        break;
                    case 2:
                        model.RequirementSupplier.RatioAwardedString = "Nulidad";
                        break;
                    case 3:
                        model.RequirementSupplier.RatioAwardedString = "Desierto";
                        break;
                }
                model.RequirementSupplier.DescriptionSpoiled = !string.IsNullOrEmpty(phaseRequeriment.DescriptionSpoiled) ? phaseRequeriment.DescriptionSpoiled : "";
                model.RequirementSupplier.AmountAwarded = phaseRequeriment.AmountAwarded.HasValue ? phaseRequeriment.AmountAwarded.Value : (int?)null;
                model.RequirementSupplier.StartDateExecution = phaseRequeriment.StartDateExecution.HasValue ? phaseRequeriment.StartDateExecution.Value.ToLocalDateFormat() : "";
                model.RequirementSupplier.TermDateExecution = phaseRequeriment.TermDateExecution.HasValue ? phaseRequeriment.TermDateExecution.Value.ToString() : "";
                model.RequirementSupplier.EndDateExecution = phaseRequeriment.EndDateExecution.HasValue ? phaseRequeriment.EndDateExecution.Value.ToLocalDateFormat() : "";
                model.RequirementSupplier.EndDateExecutionSet = phaseRequeriment.EndDateExecution.HasValue ? phaseRequeriment.EndDateExecution.Value.ToLocalDateFormat() : "";

            }

            if (entity.ExecuteObservationId.HasValue)
            {
                model.ExecuteObservation.Type = entity.ExecuteObservation.Type;
                model.ExecuteObservation.Description = entity.ExecuteObservation.Description;
                model.ExecuteObservation.DaysTerm = entity.ExecuteObservation.Day;
                model.ExecuteObservation.EndDatetime = entity.ExecuteObservation.EndDatetime.ToLocalDateFormat();
                model.ExecuteObservation.UrlPdf = entity.ExecuteObservation.UrlFile;
            }
            return View(model);
        }

        [HttpGet("obtener-proveedores")]
        public async Task<IActionResult> GetSuppliers()
        {
            var result = await _supplierService.GetSuppliers();
            return Ok(result);
        }

        [HttpGet("obtener-requerimiento/{urqid}")]
        public async Task<IActionResult> GetRequirement(Guid urqid)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("No se pudo agregar el requerimiento");
            }

            var entity = await _requirementService.GetRequirementDetail(urqid);
            if (entity == null)
            {
                return BadRequest("No se pudo encontrar el requerimiento");
            }
            else
            {
                return Ok(entity);
            }

        }
        [HttpGet("obtener-orden/{nid}/get")]
        public async Task<IActionResult> GetOrderByNumber(int nid)
        {
            var order = await _orderService.GetByNumber(nid);
            if (order == null)
            {
                return BadRequest("No se pudo encontrar la orden con ese número");
            }
            return Ok(order);
        }
        [HttpPost("asignar-requerimiento")]
        public async Task<IActionResult> AsignRequirement(OrderViewModel model)
        {
            var userRequirement = await _userRequirementService.GetWithIncludesId(model.UserRequirementId);
            if (userRequirement.Status == ConstantHelpers.USER_REQUIREMENTS.STATUS.EXECUTION)
            {

                
                var Rol = await _roleService.GetRolByName(ConstantHelpers.ROLES.SELECTION_PROCESS_UNIT);
                userRequirement.RoleId = Rol.Id;
                userRequirement.UpdateStatus = DateTime.UtcNow;

            }

            if (model.TypeRe == true)
            {
                var order = await _orderService.GetByNumber(model.Number);
                userRequirement.OrderId = order.Id;


                if (userRequirement.Status == ConstantHelpers.USER_REQUIREMENTS.STATUS.EXECUTION)
                {
                    userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.EXECUTION_ORDER;

                    var phaseRequeriment = await _phaseRequirementService.GetPhaseRequirementById(userRequirement.Requirement.PhaseRequirementId.HasValue ? userRequirement.Requirement.PhaseRequirementId.Value : Guid.Empty);
                    phaseRequeriment.ContractNumber = model.Number;
                    phaseRequeriment.ServiceOrPurchaseOrder = userRequirement.Requirement.Type == 1 ? "Orden de compra" : "Orden de servicio";
                    phaseRequeriment.StartDateExecution = DateTime.ParseExact(model.StartDate, "yyyy/MM/dd", null);
                    phaseRequeriment.TermDateExecution = DateTime.ParseExact(model.EndDate, "yyyy/MM/dd", null).Day - DateTime.ParseExact(model.StartDate, "yyyy/MM/dd", null).Day;
                    phaseRequeriment.EndDateExecution = DateTime.ParseExact(model.EndDate, "yyyy/MM/dd", null);
                    await _phaseRequirementService.UpdatePhaseRequirement(phaseRequeriment);
                }
                else
                    userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.ACCEPTED;
                userRequirement.UpdateAsignOrder = DateTime.UtcNow;
                await _userRequirementService.Update(userRequirement);
            }
            else
            {
                if (await _orderService.AnyAsync(model.Number))
                    return BadRequest($"Ya existe una orden con ese número, realiza la busqueda de la orden para asociarlo.");



                var entity = new Order();
                entity.Cost = model.Cost;
                entity.Number = model.Number;
                entity.Description = model.Description;
                entity.StartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);
                entity.EndDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
                entity.Title = model.Title;
                entity.Status = ConstantHelpers.ORDERS.STATUS.RUNNING;
                entity.Type = userRequirement.Requirement.Type == 1 ? false : true;
                entity.FundingSource = model.FundingSource;

                if (model.DocumentFile != null)
                {
                    var fileName = model.DocumentFile.FileName;
                    if (model.DocumentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC)
                    {
                        return BadRequest($"El tamaño del archivo '{fileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024}MB");
                    }

                    if (!model.DocumentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
                    {
                        return BadRequest($"El contenido del archivo '{fileName}' es inválido");
                    }
                    entity.FileName = fileName;
                    var cloudStorageService = new CloudStorageService(_storageCredentials);
                    entity.Path = await cloudStorageService.UploadFile(model.DocumentFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.USER_REQUIREMENT_DOCUMENTS, Path.GetExtension(model.DocumentFile.FileName));
                    entity.Size = model.DocumentFile.Length;
                }
                if (userRequirement.Status == ConstantHelpers.USER_REQUIREMENTS.STATUS.EXECUTION)
                {
                    userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.EXECUTION_ORDER;
                    var phaseRequeriment = await _phaseRequirementService.GetPhaseRequirementById(userRequirement.Requirement.PhaseRequirementId.HasValue ? userRequirement.Requirement.PhaseRequirementId.Value : Guid.Empty);
                    phaseRequeriment.ContractNumber = model.Number;
                    phaseRequeriment.ServiceOrPurchaseOrder = userRequirement.Requirement.Type == 1 ? "Orden de compra" : "Orden de servicio";
                    phaseRequeriment.StartDateExecution = DateTime.ParseExact(model.StartDate, "dd/MM/yyyy", null);
                    phaseRequeriment.TermDateExecution = DateTime.ParseExact(model.EndDate, "dd/MM/yyyy", null).Day - DateTime.ParseExact(model.StartDate, "dd/MM/yyyy", null).Day;
                    phaseRequeriment.EndDateExecution = DateTime.ParseExact(model.EndDate, "dd/MM/yyyy", null);
                    await _phaseRequirementService.UpdatePhaseRequirement(phaseRequeriment);
                }
                else
                    userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.ACCEPTED;

                await _orderService.AddAsync(entity);
                userRequirement.Order = entity;
                userRequirement.UpdateAsignOrder = DateTime.UtcNow;
                await _userRequirementService.Update(userRequirement);
            }
            SuccessToastMessage(ConstantHelpers.MESSAGES.SUCCESS.MESSAGE, ConstantHelpers.MESSAGES.SUCCESS.TITLE);

            return Ok();
        }

        [HttpGet("listar-archivos/{id}")]
        public async Task<IActionResult> GetUserRequirementFiles(Guid id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var query = _userRequirementFileService.GetQueryable(id);
            var countAsync = await query.CountAsync();
            var pagedListAsync = await query
               .Skip(paginationParameter.CurrentNumber)
               .Take(paginationParameter.RecordsPerPage)
               .Select(x => new
               {
                   id = x.Id,
                   fileName = x.FileName,
                   size = x.Size
               })
               .AsNoTracking()
               .ToListAsync();
            var result = GetDataTablePaginationObject(countAsync, pagedListAsync);
            return Ok(result);
        }

        [HttpGet("listar-archivos-editar/{id}")]
        public async Task<IActionResult> GetUserRequirementFilesToEdit(Guid id)
        {
            var result = await _userRequirementFileService.GetUserRequirementFilesDetail(id);
            return Ok(result);
        }

        [HttpGet("descargar-archivo/{id}")]
        public async Task Donwload(Guid id)
        {
            var UserRequirementFile = await _userRequirementFileService.Get(id);
            if (!string.IsNullOrEmpty(UserRequirementFile.Path))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.USER_REQUIREMENT_DOCUMENTS, UserRequirementFile.Path);

                    // Download file
                    var text = $"attachment;filename=\"{UserRequirementFile.FileName.Normalize().Replace(' ', '_')}\"";
                    HttpContext.Response.Headers["Content-Disposition"] = text;
                    mem.Position = 0;
                    mem.CopyTo(HttpContext.Response.Body);
                }
            }

        }

        [HttpPost("agregar-requerimiento")]
        public async Task<IActionResult> Add(RequirementViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("No se pudo agregar el requerimiento");
            }
            var userId = _userManager.GetUserId(User);
            var rol = await _roleService.GetByName(ConstantHelpers.ROLES.COST_CENTER);

            var entity = new Requirement();
            if (await _requirementService.AnyAsync(model.CodeNumber))
            {
                return BadRequest("El número ingresado para el requerimiento ya existe");
            }
            else
            {
                entity.CodeNumber = model.CodeNumber;
            }
            entity.Description = model.Description;
            entity.Need = model.Need;
            entity.UserId = userId;
            entity.Subject = model.Subject;
            entity.Folio = model.Folio;
            entity.DependencyId = model.DependencyId.Value;
            entity.Type = byte.Parse(model.Type);
            await _requirementService.AddAsync(entity);


            var listEntityUserRequirement = new List<UserRequirement>();
            var entityUserRequirement = new UserRequirement();
            var catalogGoalSecFunctionId = model.CatalogGoalSecFunctionId;
            var catalogItemId = model.CatalogItemId;
            var values = model.Values;
            var quantity = model.Quantity;
            var total = model.Total;
            var comment = model.CommentItem;
            var classifier = model.Classifier;
            var activity = model.Activity;

            if ((catalogGoalSecFunctionId != null && catalogItemId != null) && (catalogGoalSecFunctionId.Count() != 1 && catalogItemId.Count() != 1))
            {
                for (int i = 1; i < catalogGoalSecFunctionId.Count(); i++)
                {
                    entityUserRequirement = new UserRequirement();
                    entityUserRequirement.RoleId = rol.Id;
                    entityUserRequirement.Requirement = entity;
                    entityUserRequirement.SubStatus = ConstantHelpers.USER_REQUIREMENTS.SUBSTATUS.ANNUAL_PLAN;
                    entityUserRequirement.Cost = total[i - 1];
                    entityUserRequirement.Comment = comment[i - 1];
                    await _userRequirementService.AddAsync(entityUserRequirement);

                    listEntityUserRequirement.Add(entityUserRequirement);
                }
            }
            else
            {
                entityUserRequirement.RoleId = rol.Id;
                entityUserRequirement.Requirement = entity;
                entityUserRequirement.SubStatus = ConstantHelpers.USER_REQUIREMENTS.SUBSTATUS.ANNUAL_PLAN;
                await _userRequirementService.AddAsync(entityUserRequirement);
            }




            if ((catalogGoalSecFunctionId != null && catalogItemId != null) && (catalogGoalSecFunctionId.Count() != 1 && catalogItemId.Count() != 1))
            {
                var userRequirementItem = new List<UserRequirementItem>();
                for (int i = 1; i < catalogGoalSecFunctionId.Count(); i++)
                {
                    var entityItem = new UserRequirementItem()
                    {
                        CatalogItemId = catalogItemId[i].Value,
                        UserRequirementId = listEntityUserRequirement[i - 1].Id,
                        Value = values[i - 1],
                        Quantity = quantity[i - 1],
                        Total = total[i - 1],
                        Comment = comment[i - 1],
                        ClassifierId = Guid.Parse(classifier[i - 1]),
                        CatalogActivityId = Guid.Parse(activity[i - 1])
                    };
                    userRequirementItem.Add(entityItem);

                    var entityLoad = await _catalogGoalService.GetCatalogGoalBySecFunctionClass(catalogGoalSecFunctionId[i]);

                    var catalogItemGoal = new CatalogItemGoal()
                    {
                        CatalogItemId = catalogItemId[i].Value,
                        CatalogGoalId = entityLoad.Id,
                        UserRequirementId = listEntityUserRequirement[i - 1].Id
                    };

                    await _catalogItemGoalService.AddCatalogItemGoal(catalogItemGoal);
                }

                // TODO: In case of emergency, use Transaction in .NET Core 2.1
                await _userRequirementItemService.AddRangeAsync(userRequirementItem);
            }

            if ((catalogGoalSecFunctionId != null && catalogItemId != null) && (catalogGoalSecFunctionId.Count() != 1 && catalogItemId.Count() != 1))
            {
                foreach (var item in listEntityUserRequirement)
                {
                    var documentFiles = model.DocumentFiles;

                    if (documentFiles != null)
                    {
                        foreach (var documentFile in documentFiles)
                        {
                            var fileName = documentFile.FileName;

                            if (documentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC)
                            {
                                return BadRequest($"El tamaño del archivo '{fileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024}MB");
                            }

                            if (!documentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
                            {
                                return BadRequest($"El contenido del archivo '{fileName}' es inválido");
                            }
                        }

                        var cloudStorageService = new CloudStorageService(_storageCredentials);
                        var userRequirementFiles = new List<UserRequirementFile>();

                        foreach (var documentFile in documentFiles)
                        {
                            try
                            {
                                var uploadFilePath = await cloudStorageService.UploadFile(documentFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.USER_REQUIREMENT_DOCUMENTS, Path.GetExtension(documentFile.FileName));

                                userRequirementFiles.Add(new UserRequirementFile
                                {
                                    UserRequirementId = item.Id,
                                    FileName = documentFile.FileName,
                                    Path = uploadFilePath,
                                    Size = documentFile.Length
                                });
                            }
                            catch (Exception)
                            {
                                return BadRequest($"Hubo un problema al subir el archivo '{documentFile.FileName}'");
                            }

                        }

                        // TODO: In case of emergency, use Transaction in .NET Core 2.1
                        await _userRequirementFileService.AddRangeAsync(userRequirementFiles);
                    }
                }

            }
            else
            {
                var documentFiles = model.DocumentFiles;

                if (documentFiles != null)
                {
                    foreach (var documentFile in documentFiles)
                    {
                        var fileName = documentFile.FileName;

                        if (documentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC)
                        {
                            return BadRequest($"El tamaño del archivo '{fileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024}MB");
                        }

                        if (!documentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
                        {
                            return BadRequest($"El contenido del archivo '{fileName}' es inválido");
                        }
                    }

                    var cloudStorageService = new CloudStorageService(_storageCredentials);
                    var userRequirementFiles = new List<UserRequirementFile>();

                    foreach (var documentFile in documentFiles)
                    {
                        try
                        {
                            var uploadFilePath = await cloudStorageService.UploadFile(documentFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.USER_REQUIREMENT_DOCUMENTS, Path.GetExtension(documentFile.FileName));

                            userRequirementFiles.Add(new UserRequirementFile
                            {
                                UserRequirementId = entityUserRequirement.Id,
                                FileName = documentFile.FileName,
                                Path = uploadFilePath,
                                Size = documentFile.Length
                            });
                        }
                        catch (Exception)
                        {
                            return BadRequest($"Hubo un problema al subir el archivo '{documentFile.FileName}'");
                        }

                    }

                    // TODO: In case of emergency, use Transaction in .NET Core 2.1
                    await _userRequirementFileService.AddRangeAsync(userRequirementFiles);
                }

            }
            await _userRequirementService.SaveChangesUserRequirements();
            SuccessToastMessage(ConstantHelpers.MESSAGES.SUCCESS.MESSAGE, ConstantHelpers.MESSAGES.SUCCESS.TITLE);
            return Ok();
        }

        [HttpPost("editar-requerimiento")]
        public async Task<IActionResult> Edit(RequirementViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("No se pudo editar el requerimiento");
            }

            var lstToDelete = new List<UserRequirementFile>();
            var userRequirement = await _userRequirementService.GetUserRequirementById(model.Id);

            //var userRequirementFileServerCount = await _context.UserRequirementFiles.Where(x => x.Id == userRequirement.Id).CountAsync();
            if (await _requirementService.FindByCodeNumberAndCodeNumber(userRequirement.Requirement.CodeNumber, model.CodeNumber))
            {
                return BadRequest("El número ingresado para el requerimiento ya existe");
            }
            else
            {
                userRequirement.Requirement.CodeNumber = model.CodeNumber;
            }
            userRequirement.Requirement.Description = model.Description;
            userRequirement.Requirement.Need = model.Need;
            userRequirement.Requirement.Subject = model.Subject;
            userRequirement.Requirement.Folio = model.Folio;
            userRequirement.Requirement.DependencyId = model.DependencyId;
            userRequirement.Cost = model.Value * model.Quantit;
            var userRequirementItem = await _userRequirementItemService.GetByUserRequrimentId(model.Id);

            userRequirementItem.Value = model.Value;
            userRequirementItem.Quantity = model.Quantit;
            userRequirementItem.Total = model.Value * model.Quantit;

            var documentFiles = model.DocumentFiles;

            if (model.LstDeleteds != null)
            {
                var lstGAAAA = await _userRequirementFileService.GetLstDeleteds(model.LstDeleteds);
                _userRequirementFileService.RemoveRange(lstGAAAA);
            }

            if (documentFiles != null)
            {
                foreach (var documentFile in documentFiles)
                {
                    var fileName = documentFile.FileName;

                    if (documentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC)
                    {
                        return BadRequest($"El tamaño del archivo '{fileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024}MB");
                    }

                    if (!documentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
                    {
                        return BadRequest($"El contenido del archivo '{fileName}' es inválido");
                    }
                }

                var cloudStorageService = new CloudStorageService(_storageCredentials);
                var userRequirementFiles = new List<UserRequirementFile>();

                foreach (var documentFile in documentFiles)
                {
                    try
                    {
                        var uploadFilePath = await cloudStorageService.UploadFile(documentFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.USER_REQUIREMENT_DOCUMENTS, Path.GetExtension(documentFile.FileName));

                        userRequirementFiles.Add(new UserRequirementFile
                        {
                            UserRequirementId = userRequirement.Id,
                            FileName = documentFile.FileName,
                            Path = uploadFilePath,
                            Size = documentFile.Length
                        });
                    }
                    catch (Exception)
                    {
                        return BadRequest($"Hubo un problema al subir el archivo '{documentFile.FileName}'");
                    }
                }

                await _userRequirementFileService.AddRangeAsync(userRequirementFiles);
            }


            await _userRequirementItemService.SaveChanges();
            SuccessToastMessage(ConstantHelpers.MESSAGES.SUCCESS.MESSAGE, ConstantHelpers.MESSAGES.SUCCESS.TITLE);
            return Ok();
        }

        [HttpPost("editar-unidad-programacion")]
        public async Task<IActionResult> EditUnitProgram(RequirementViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("No se pudo editar el requerimiento");
            }
            var lstToDelete = new List<UserRequirementFile>();
            var userRequirement = await _userRequirementService.GetUserRequirementById(model.Id);
            if (model.LstDeleteds != null)
            {
                var lstGAAAA = await _userRequirementFileService.GetLstDeleteds(model.LstDeleteds);
                _userRequirementFileService.RemoveRange(lstGAAAA);

            }
            userRequirement.IsPAC = model.IsPac;
            userRequirement.Comment = model.Comment;
            userRequirement.SubStatus = model.SubStatusInt;
            userRequirement.IsForecast = model.ForeCast;
            userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.ACCEPTED;

            var documentFiles = model.DocumentFiles;
            if (documentFiles != null)
            {
                foreach (var documentFile in documentFiles)
                {
                    var fileName = documentFile.FileName;

                    if (documentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC)
                    {
                        return BadRequest($"El tamaño del archivo '{fileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024}MB");
                    }

                    if (!documentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
                    {
                        return BadRequest($"El contenido del archivo '{fileName}' es inválido");
                    }
                }

                var cloudStorageService = new CloudStorageService(_storageCredentials);
                var userRequirementFiles = new List<UserRequirementFile>();

                foreach (var documentFile in documentFiles)
                {
                    try
                    {
                        var uploadFilePath = await cloudStorageService.UploadFile(documentFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.USER_REQUIREMENT_DOCUMENTS, Path.GetExtension(documentFile.FileName));

                        userRequirementFiles.Add(new UserRequirementFile
                        {
                            UserRequirementId = userRequirement.Id,
                            FileName = documentFile.FileName,
                            Path = uploadFilePath,
                            Size = documentFile.Length
                        });
                    }
                    catch (Exception)
                    {
                        return BadRequest($"Hubo un problema al subir el archivo '{documentFile.FileName}'");
                    }
                }

                await _userRequirementFileService.AddRangeAsync(userRequirementFiles);
            }

            await _userRequirementService.SaveChangesUserRequirements();

            SuccessToastMessage(ConstantHelpers.MESSAGES.SUCCESS.MESSAGE, ConstantHelpers.MESSAGES.SUCCESS.TITLE);
            return Ok();
        }

        [HttpGet("proveedor-requerimiento-get/{aid}")]
        public async Task<IActionResult> SupplierRequirement(Guid aid)
        {
            var userRequirement = await _userRequirementService.GetWithIncludesId(aid);

            var data = userRequirement.Requirement.RequirementSuppliers.Select(x => new
            {
                id = x.Id,
                text = x.Supplier.Name
            }).ToList();

            return Ok(data);
        }

        [HttpGet("obtener-proceso-de-seleccion/{aid}")]
        public async Task<IActionResult> GetSelectionProcessOffice(Guid aid)
        {
            var userRequirement = await _userRequirementService.GetWithIncludesId(aid);


            if (userRequirement.Requirement.PhaseRequirementId.HasValue)
            {
                var data = await _phaseRequirementService.GetSelectProcess(userRequirement.Requirement.PhaseRequirementId.Value);
                return Ok(data);
            }

            else
            {
                return Ok();
            }

        }
        [HttpGet("observacion-ejecucion/{id}")]
        public async Task<IActionResult> ExecutionObservation(Guid id)
        {
            var IsSelectionProcessUnit = false;

            if (User.IsInRole(ConstantHelpers.ROLES.SELECTION_PROCESS_UNIT))
            {
                IsSelectionProcessUnit = true;
            }

            var order = await _orderService.GetByUserRequirementOn(id);
            ViewBag.UserRequirementId = id;
            ViewBag.EndTime = order.EndDate;
            ViewBag.IsSelectionProcessUnit = IsSelectionProcessUnit;
            return View();
        }
        [HttpGet("obtener-observacion-ejecucion/{aid}")]
        public async Task<IActionResult> GetExecutionObservation(Guid aid)
        {
            var userRequirement = await _userRequirementService.GetWithIncludesId(aid);


            if (userRequirement.ExecuteObservationId.HasValue)
            {
                var data = await _executeObservationService.GetExecutionObs(userRequirement.ExecuteObservationId.Value);
                return Ok(data);
            }

            else
            {
                return Ok();
            }

        }

        [HttpGet("descargar-archivo-ejecucion/{id}")]
        public async Task DonwloadExecution(Guid id)
        {
            var userReuqirement = await _userRequirementService.GetWithIncludesId(id);
            if (!string.IsNullOrEmpty(userReuqirement.ExecuteObservation.UrlFile))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.USER_REQUIREMENT_DOCUMENTS, userReuqirement.ExecuteObservation.UrlFile);

                    // Download file
                    var fileName = Path.GetFileName(userReuqirement.ExecuteObservation.UrlFile);
                    var text = $"attachment;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                    HttpContext.Response.Headers["Content-Disposition"] = text;
                    mem.Position = 0;
                    mem.CopyTo(HttpContext.Response.Body);
                }
            }

        }

        [HttpPost("editar-observacion-ejecucion")]
        public async Task<IActionResult> EditExecuteObservation(ExecuteObservationViewModel model)
        {
            var userRequirement = await _userRequirementService.GetWithIncludesId(model.UserRequirementId);
            var storage = new CloudStorageService(_storageCredentials);

            if (userRequirement.ExecuteObservation != null)
            {
                userRequirement.ExecuteObservation.Type = model.Type;
                userRequirement.ExecuteObservation.Description = model.Description;
                userRequirement.ExecuteObservation.Day = !string.IsNullOrEmpty(model.DaysTerm) ? model.DaysTerm : "";
                userRequirement.ExecuteObservation.EndDatetime = !string.IsNullOrEmpty(model.EndDatetimeSet) ? CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EndDatetimeSet) : (DateTime?)null;

                if (model.File != null)
                {

                    if (!string.IsNullOrEmpty(userRequirement.ExecuteObservation.UrlFile))
                        await storage.TryDelete(userRequirement.ExecuteObservation.UrlFile.Split('/').Last(), "executeObservation");

                    userRequirement.ExecuteObservation.UrlFile = await storage.UploadFile(model.File.OpenReadStream(), "executeObservation",
                        System.IO.Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ECONOMICMANAGEMENT);
                }
            }
            else
            {
                var executeObservation = new ExecuteObservation()
                {
                    Type = model.Type,
                    Description = model.Description,
                    Day = !string.IsNullOrEmpty(model.DaysTerm) ? model.DaysTerm : "",
                    EndDatetime = !string.IsNullOrEmpty(model.EndDatetimeSet) ? CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EndDatetimeSet) : (DateTime?)null
                };

                if (model.File != null)
                {
                    if (!string.IsNullOrEmpty(executeObservation.UrlFile))
                        await storage.TryDelete(executeObservation.UrlFile.Split('/').Last(), "executeObservation");

                    executeObservation.UrlFile = await storage.UploadFile(model.File.OpenReadStream(), "executeObservation",
                        System.IO.Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ECONOMICMANAGEMENT);
                }

                await _executeObservationService.AddAsync(executeObservation);
                userRequirement.ExecuteObservation = executeObservation;
            }
            await _userRequirementService.Update(userRequirement);
            return Ok();
        }

        [HttpPost("editar-proceso-de-seleccion")]
        public async Task<IActionResult> EditSelectionProcessOffice(RequirementSupplierViewModel model)
        {
            var userRequirement = await _userRequirementService.GetWithIncludesId(model.Id);

            var supplier = await _requirementSupplierService.Get(model.SupplierId);

            var phaseRequeriment = await _phaseRequirementService.GetPhaseRequirementById(userRequirement.Requirement.PhaseRequirementId.HasValue ? userRequirement.Requirement.PhaseRequirementId.Value : Guid.Empty);

            if (phaseRequeriment != null)
            {
                phaseRequeriment.Summoned = model.Summoned;
                phaseRequeriment.SummonedDate = !string.IsNullOrEmpty(model.SummonedDate) ? CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.SummonedDate) : (DateTime?)null;
                phaseRequeriment.Awarded = model.Awarded;
                phaseRequeriment.AwardedDate = !string.IsNullOrEmpty(model.AwardedDate) ? CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.AwardedDate) : (DateTime?)null;
                phaseRequeriment.GrantingGoodPro = model.GrantingGoodPro;
                phaseRequeriment.GrantingGoodProDate = !string.IsNullOrEmpty(model.GrantingGoodProDate) ? CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.GrantingGoodProDate) : (DateTime?)null;
                phaseRequeriment.Spoiled = model.Spoiled;
                phaseRequeriment.SpoiledDate = !string.IsNullOrEmpty(model.SpoiledDate) ? CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.SpoiledDate) : (DateTime?)null;
                phaseRequeriment.DescriptionAwarded = model.DescriptionAwarded;
                phaseRequeriment.DescriptionSpoiled = model.DescriptionSpoiled;
                phaseRequeriment.RatioAwarded = model.RatioAwarded.HasValue ? model.RatioAwarded.Value : (byte?)null;

                //phaseRequeriment.ContractNumber = int.Parse(model.ContractNumber);
                //phaseRequeriment.ServiceOrPurchaseOrder = model.ServiceOrPurchaseOrder;
                //phaseRequeriment.AmountAwarded = model.AmountAwarded.HasValue ? model.AmountAwarded.Value : (int?)null;
                //phaseRequeriment.ServiceOrPurchaseOrderNumber = !string.IsNullOrEmpty(model.ServiceOrPurchaseOrderNumber) ? int.Parse(model.ServiceOrPurchaseOrderNumber) : (int?)null;
                //phaseRequeriment.StartDateExecution = !string.IsNullOrEmpty(model.StartDateExecution) ? CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.StartDateExecution) : (DateTime?)null;
                //phaseRequeriment.TermDateExecution = !string.IsNullOrEmpty(model.TermDateExecution) ? int.Parse(model.TermDateExecution) : (int?)null;
                //phaseRequeriment.EndDateExecution = !string.IsNullOrEmpty(model.EndDateExecutionSet) ? CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EndDateExecutionSet) : (DateTime?)null;
            }
            else
            {
                phaseRequeriment = new PhaseRequirement();

                phaseRequeriment.Summoned = model.Summoned;
                phaseRequeriment.SummonedDate = !string.IsNullOrEmpty(model.SummonedDate) ? CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.SummonedDate) : (DateTime?)null;
                phaseRequeriment.Awarded = model.Awarded;
                phaseRequeriment.AwardedDate = !string.IsNullOrEmpty(model.AwardedDate) ? CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.AwardedDate) : (DateTime?)null;
                phaseRequeriment.GrantingGoodPro = model.GrantingGoodPro;
                phaseRequeriment.GrantingGoodProDate = !string.IsNullOrEmpty(model.GrantingGoodProDate) ? CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.GrantingGoodProDate) : (DateTime?)null;
                phaseRequeriment.Spoiled = model.Spoiled;
                phaseRequeriment.SpoiledDate = !string.IsNullOrEmpty(model.SpoiledDate) ? CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.SpoiledDate) : (DateTime?)null;
                phaseRequeriment.DescriptionAwarded = !string.IsNullOrEmpty(model.DescriptionAwarded) ? model.DescriptionAwarded : "";
                phaseRequeriment.DescriptionSpoiled = !string.IsNullOrEmpty(model.DescriptionSpoiled) ? model.DescriptionSpoiled : "";
                phaseRequeriment.RatioAwarded = model.RatioAwarded.HasValue ? model.RatioAwarded.Value : (byte?)null;

                //phaseRequeriment.ContractNumber = int.Parse(model.ContractNumber);
                //phaseRequeriment.ServiceOrPurchaseOrder = model.ServiceOrPurchaseOrder;
                //phaseRequeriment.ServiceOrPurchaseOrderNumber = !string.IsNullOrEmpty(model.ServiceOrPurchaseOrderNumber) ? int.Parse(model.ServiceOrPurchaseOrderNumber) : (int?)null;
                //phaseRequeriment.AmountAwarded = model.AmountAwarded.HasValue ? model.AmountAwarded.Value : (int?)null;
                //phaseRequeriment.StartDateExecution = !string.IsNullOrEmpty(model.StartDateExecution) ? CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.StartDateExecution) : (DateTime?)null;
                //phaseRequeriment.TermDateExecution = !string.IsNullOrEmpty(model.TermDateExecution) ? int.Parse(model.TermDateExecution) : (int?)null;
                //phaseRequeriment.EndDateExecution = !string.IsNullOrEmpty(model.EndDateExecutionSet) ? CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EndDateExecutionSet) : (DateTime?)null;

                await _phaseRequirementService.AddAsync(phaseRequeriment);
            }


            userRequirement.Requirement.PhaseRequirementId = phaseRequeriment.Id;
            userRequirement.Requirement.SupplierId = supplier.SupplierId;

            if (model.RatioAwarded == 2 || model.RatioAwarded == 3)
                userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.TO_DERIVE_RESPONSABLE;
            else
            {
                var Rol = await _roleService.GetRolByName(ConstantHelpers.ROLES.PROCUREMENTS_UNIT);
                userRequirement.Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.EXECUTION;
                userRequirement.RoleId = Rol.Id;
                userRequirement.UpdateStatus = DateTime.UtcNow;
            }

            await _phaseRequirementService.UpdatePhaseRequirement(phaseRequeriment);
            return Ok();
        }

        [HttpGet("listar-archivos-observation/{id}")]
        public async Task<IActionResult> GetExecuteFiles(Guid id)
        {
            var userReuqirement = await _userRequirementService.GetWithIncludesId(id);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _executeObservationService.GetFiles(sentParameters, userReuqirement.ExecuteObservationId.HasValue ? userReuqirement.ExecuteObservationId.Value : Guid.Empty);

            return Ok(result);
        }

        [HttpGet("obtener-unidad-programacion/{upid}")]
        public async Task<IActionResult> GetUnitProgram(Guid upid)
        {
            var userRequirement = await _userRequirementService.GetUnitProgram(upid);
            return Ok(userRequirement);
        }

        [HttpPost("editar-oficina-presupuesto")]
        public async Task<IActionResult> EditBudgetOffice(RequirementViewModel model)
        {
            var userRequirement = await _userRequirementService.Get(model.Id);
            userRequirement.Cost = model.Cost;
            await _userRequirementService.Update(userRequirement);
            return Ok();
        }

        [HttpGet("obtener-oficina-presupuesto/{opid}")]
        public async Task<IActionResult> GetBudgetOffice(Guid opid)
        {
            var userRequirement = await _userRequirementService.GetBudgetOffice(opid);
            return Ok(userRequirement);
        }

        [HttpGet("obtener-dependencias-por-usuario")]
        public async Task<IActionResult> GetDependencyUser()
        {
            var userId = _userManager.GetUserId(User);
            var userDependencies = await _userDependencyService.GetDependencyUser(userId);
            return Ok(userDependencies);
        }

        [HttpGet("meta/sec-function")]
        public async Task<IActionResult> GetGoalSecFunction()
        {
            var sectFunction = await _catalogGoalService.GetAllSecFunctions();
            return Ok(sectFunction);
        }

        [HttpGet("meta/{value}/get")]
        public async Task<IActionResult> GetGoalSecFunction(string value)
        {
            var sectFunction = await _catalogGoalService.GetCatalogGoalBySecFunction(value);
            return Ok(sectFunction);
        }
        [HttpGet("items/get")]
        public async Task<IActionResult> GetItemByRequirement(Guid? itemId = null, string search = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _userRequirementItemService.GetUserRequirementItmDatatable(sentParameters, itemId.HasValue ? itemId.Value : Guid.Empty, search);
            return Ok(result);
        }
        [HttpGet("listar-items/{id}")]
        public async Task<IActionResult> GetItemByRequirementDetail(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _userRequirementItemService.GetAllUserRequerimentItemsByUserRequerimentId(sentParameters, id);
            return Ok(result);
        }
        [HttpGet("listar-item-requerimiento/{aid}")]
        public async Task<IActionResult> GetItemRequirementDetail(Guid aid)
        {
            var result = await _userRequirementItemService.GetByUserRequrimentDetailId(aid);
            return Ok(result);
        }

        [HttpPost("listar-item-requerimiento/cotizar")]
        public async Task<IActionResult> MarkToQuote(Guid urid, decimal value)
        {
            var userRequirement = await _userRequirementService.Get(urid);

            var model = await _userRequirementItemService.GetByUserRequrimentId(urid);

            model.Value = value;
            model.Total = model.Quantity * value;
            userRequirement.Cost = model.Total;
            userRequirement.Status = 20;
            await _userRequirementService.Update(userRequirement);
            return Ok();
        }

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadExcelReport(Guid? dependencyId = null, int? filterValue = null, string code = null)
        {
            var UserRequirementIndex = 0;

            if (User.IsInRole(ConstantHelpers.ROLES.COST_CENTER))
            {

                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.COST_CENTER;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PROGRAMMING_UNIT))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PROGRAMMING_UNIT;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.BUDGET_OFFICE))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.BUDGET_OFFICE;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PROCUREMENTS_UNIT))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PROCUREMENTS_UNIT;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.LOGISTIC))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.LOGISTIC;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_A))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.MARKET_RESEARCH_PROGRAMMING_A;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_B))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.MARKET_RESEARCH_PROGRAMMING_B;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_C))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.MARKET_RESEARCH_PROGRAMMING_C;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_D))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.MARKET_RESEARCH_PROGRAMMING_D;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.QUOTATIONS))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.QUOTATIONS;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.COMPARISON_CHART_QUOTES))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.COMPARATIVE_CHART_QUOTATIONS;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_A))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PURCHASE_ORDERS_A;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_B))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PURCHASE_ORDERS_B;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_C))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PURCHASE_ORDERS_C;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_D))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PURCHASE_ORDERS_D;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PREVIOUS_CONTROL))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PREVIOUS_CONTROL;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.REQUIREMENT_RECORD))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.REQUIREMENT_RECORD;
            }
            else
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.SELECTION_PROCESS_UNIT;
            }

            var result = await _userRequirementService.GetRequirementDatatableToReport(UserRequirementIndex, dependencyId, filterValue, code);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };
            var cont = 0;
            dt.Columns.Add("Nro");
            dt.Columns.Add("Año");
            dt.Columns.Add("Fecha");
            dt.Columns.Add("Nro Oficio");
            dt.Columns.Add("Objeto");
            dt.Columns.Add("ID");
            dt.Columns.Add("Denominación");
            dt.Columns.Add("Medida");
            dt.Columns.Add("Detalle");
            dt.Columns.Add("Cantidad");
            dt.Columns.Add("Precio");
            dt.Columns.Add("Es PAC");
            dt.Columns.Add("Fte.Fto");
            dt.Columns.Add("Meta");
            dt.Columns.Add("Clasif.");
            dt.Columns.Add("ID UUsuaria");
            dt.Columns.Add("Dependencia");
            dt.Columns.Add("Actividad");
            dt.Columns.Add("Elaborado por");
            dt.Columns.Add("ID Usuario");

            dt.Columns.Add("Asunto");
            dt.Columns.Add("Estado");
            dt.Columns.Add("Área");
            dt.Columns.Add("Programa");
            dt.Columns.Add("ProdPry");
            dt.Columns.Add("Actividad Obra");
            dt.Columns.Add("Funcion");
            dt.Columns.Add("Division Funcion");
            dt.Columns.Add("Descripcion");

            foreach (var item in result)
                dt.Rows.Add(
                    cont++,
                    item.Anio,
                    item.UpdatedAt,
                    item.Code,
                    item.TypeItem,
                    item.CodeItem,
                    item.Item,
                    item.UnitMeasurementItem,
                    item.CommentItem,
                    item.QuantityItem,
                    item.ValueItem,
                    item.IsPac,
                    "FALTA",
                    item.SecFunction,
                    item.Classifier,
                    item.CodeDependency,
                    item.Dependency,
                    item.Activity,
                    item.UserName,
                    item.UserId,

                    item.Subject,
                    item.Status,
                    item.Area,
                    item.Program,
                    item.ProdPry,
                    item.ActWork,
                    item.Function,
                    item.DivisionFunc,
                    item.Meta
                    );

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + @"/logo-report.png");

            string fileName = $"Reporte de Requerimientos de Usuario.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Requerimientos de Usuario", img);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("asignar-requerimiento/{id}")]
        public IActionResult SupplierAsign(Guid id)
        {
            ViewBag.UserRequirementId = id;

            return View();
        }

        [HttpGet("pdf-requerimientos")]
        public async Task<IActionResult> DownloadPdfReport(Guid? dependencyId = null, int? filterValue = null, string code = null)
        {
            var UserRequirementIndex = 0;

            if (User.IsInRole(ConstantHelpers.ROLES.COST_CENTER))
            {

                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.COST_CENTER;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PROGRAMMING_UNIT))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PROGRAMMING_UNIT;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.BUDGET_OFFICE))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.BUDGET_OFFICE;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PROCUREMENTS_UNIT))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PROCUREMENTS_UNIT;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.LOGISTIC))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.LOGISTIC;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_A))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.MARKET_RESEARCH_PROGRAMMING_A;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_B))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.MARKET_RESEARCH_PROGRAMMING_B;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_C))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.MARKET_RESEARCH_PROGRAMMING_C;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_D))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.MARKET_RESEARCH_PROGRAMMING_D;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.QUOTATIONS))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.QUOTATIONS;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.COMPARISON_CHART_QUOTES))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.COMPARATIVE_CHART_QUOTATIONS;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_A))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PURCHASE_ORDERS_A;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_B))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PURCHASE_ORDERS_B;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_C))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PURCHASE_ORDERS_C;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_D))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PURCHASE_ORDERS_D;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PREVIOUS_CONTROL))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PREVIOUS_CONTROL;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.REQUIREMENT_RECORD))
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.REQUIREMENT_RECORD;
            }
            else
            {
                UserRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.SELECTION_PROCESS_UNIT;
            }

            var result = await _userRequirementService.GetRequirementDatatableToReport(UserRequirementIndex, dependencyId, filterValue, code);

            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();
            var model = new UserRequirementExportPdfViewModel()
            {
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month],
                Year = $"{normalizedDate.Year}",
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js/lib/jsbarcode/JsBarcode.all.min.js"),
                UsersRequirementTemplate = await Task.WhenAll(result.Select(async x => new UserRequirementTemplateViewModel
                {

                    Code = x.Code,
                    Subject = x.Subject,
                    UpdatedAt = x.UpdatedAt,
                    Area = x.Area,
                    Dependency = x.Dependency,
                    Status = x.Status,
                    Item = x.Item,
                    Meta = x.Meta,
                    SecFunction = x.SecFunction,
                    Program = x.Program,
                    ProdPry = x.ProdPry,
                    ActWork = x.ActWork,
                    Function = x.Function,
                    DivisionFunc = x.DivisionFunc,
                    CommentItem = x.CommentItem

                }))

            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/RequerimientosPdf.cshtml", model);
            var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css\pages\pdf\statsreport.css");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8",
                    UserStyleSheet = cssPath,
                    EnableJavascript = true
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf");
        }

        [HttpGet("clasificador/get")]
        public async Task<IActionResult> GetClassifier()
        {
            var classifier = await _classifierService.GetAll();
            var result = classifier
                .Where(x => x.Code.StartsWith("2") && !x.ParentId.HasValue)
                .Select(x => new
                {
                    id = x.Id,
                    text = $"{x.Code} - {x.Name}"
                })
                .OrderBy(x => x.text)
                .ToList();
            return Ok(new { items = result });
        }

        [HttpGet("actividades/get")]
        public async Task<IActionResult> GetCatalogActivity()
        {
            var activity = await _catalogActivityService.GetAllCatalogActivitys();
            var result = activity.Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).ToList();
            return Ok(new { items = result });
        }

    }
}
