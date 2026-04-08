using AKDEMIC.COMPUTERSMANAGEMENT.Controllers;
using AKDEMIC.COMPUTERSMANAGEMENT.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.ComputerManagement.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.COMPUTER_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/reportes")]
    public class ReportController : BaseController
    {
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IComputerService _computerService;
        private readonly IEquipmentService _equipmentService;

        public ReportController(
            IConverter dinkConverter,
            IWebHostEnvironment environment,
            IViewRenderService viewRenderService,
            IComputerService computerService,
            IEquipmentService equipmentService,
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> _userManager
        ): base(dataTablesService , _userManager)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _computerService = computerService;
            _equipmentService = equipmentService;
        }

        //public IActionResult Index()
        //{
        //    return View();
        //}

        #region Computers
        [HttpGet("computadoras")]
        public IActionResult ComputerReport()
        {
            return View();
        }

        [HttpGet("computadoras/datatable/get")]
        public async Task<IActionResult> GetComputersReport(Guid? dependencyId = null, Guid? type = null, Guid? state = null, string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _computerService.GetComputerReportDatatable(sentParameters, dependencyId,type,state,searchValue);
            return Ok(result);
        }

        [HttpGet("computadoras/chart")]
        public async Task<IActionResult> GetComputersReportChart(Guid? dependencyId = null, Guid? type = null, Guid? state = null)
        {
            var result = await _computerService.GetComputerReportChart(dependencyId, type, state);
            return Ok(result);
        }


        #endregion

        #region Equipments

        [HttpGet("equipos")]
        public IActionResult EquipmentReport()
        {
            return View();
        }

        [HttpGet("equipos/datatable/get")]
        public async Task<IActionResult> GetEquipmentsReport(Guid? dependencyId = null, Guid? equipmentTypeId = null, Guid? state = null , string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _equipmentService.GetEquipmentReportDatatable(sentParameters, dependencyId,equipmentTypeId ,state,searchValue);
            return Ok(result);
        }

        [HttpGet("equipos/chart")]
        public async Task<IActionResult> GetEquipmentsReportChart(Guid? dependencyId = null, Guid? equipmentTypeId = null, Guid? state = null)
        {
            var result = await _equipmentService.GetEquipmentReportChart(dependencyId, equipmentTypeId, state);
            return Ok(result);
        }

        #endregion

        #region ByDepdency

        [HttpGet("por-dependencia")]
        public IActionResult DependecyReport()
            => View();

        [HttpGet("por-dependencia/chart")]
        public async Task<IActionResult> GetDependencyReportChart()
            => Ok(await _computerService.GetReportByDependencyChart());

        #endregion


        //[Route("inventory/get")]
        //public async Task<IActionResult> Inventory()
        //{
        //    var query = _context.Dependencies
        //                        .AsQueryable()
        //                        .AsNoTracking()
        //                        .Include(x => x.Computers)
        //                        .ToList();

        //    var result = query.Select(x => new
        //                              {
        //                                  Dependency = x.Name,
        //                                  Total = x.Computers.Count(),
        //                                  TotalNew = x.Computers.Count(y => y.ComputerState == ConstantHelpers.CURRENT_STATES.NEW),
        //                                  TotalOld = x.Computers.Count(y => y.ComputerState == ConstantHelpers.CURRENT_STATES.OLD),
        //                                  TotalDamaged = x.Computers.Count(y => y.ComputerState == ConstantHelpers.CURRENT_STATES.MALOGRAPHED),
        //                                  TotalLost = x.Computers.Count(y => y.ComputerState == ConstantHelpers.CURRENT_STATES.LOST),
        //                              }).ToList();

        //    return Ok(result);

        //}

        //[Route("inventory/pdf")]
        //public async Task<IActionResult> InventoryPDF()
        //{

        //    var model = new InventoryReportViewModel();

        //    var query = _context.Dependencies;


        //    var result = query.Select(x => new InventoryViewModel
        //    {
        //        Dependency = x.Name,
        //        Total = x.Computers.Count(),
        //        TotalNew = x.Computers.Count(y => y.ComputerState == ConstantHelpers.CURRENT_STATES.NEW),
        //        TotalOld = x.Computers.Count(y => y.ComputerState == ConstantHelpers.CURRENT_STATES.OLD),
        //        TotalDamaged = x.Computers.Count(y => y.ComputerState == ConstantHelpers.CURRENT_STATES.MALOGRAPHED),
        //        TotalLost = x.Computers.Count(y => y.ComputerState == ConstantHelpers.CURRENT_STATES.LOST),
        //    }).ToList();

        //    model.List = result;

        //    model.Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + GeneralHelpers.GetTheme() + "/logo-report.png");

        //    var globalSettings = new DinkToPdf.GlobalSettings
        //    {
        //        ColorMode = DinkToPdf.ColorMode.Color,
        //        Orientation = DinkToPdf.Orientation.Landscape,
        //        PaperSize = DinkToPdf.PaperKind.A4,
        //        Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
        //        DocumentTitle = $"Reporte Historial de Prestamos"
        //    };

        //    var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/Format/LoanHistory.cshtml", model);
        //    var objectSettings = new DinkToPdf.ObjectSettings
        //    {
        //        PagesCount = true,
        //        HtmlContent = viewToString,
        //        WebSettings = { DefaultEncoding = "utf-8" },
        //    };
        //    var pdf = new DinkToPdf.HtmlToPdfDocument()
        //    {
        //        GlobalSettings = globalSettings,
        //        Objects = { objectSettings }
        //    };
        //    var fileByte = _dinkConverter.Convert(pdf);
        //    return File(fileByte, "application/pdf");
        //}
    }
}