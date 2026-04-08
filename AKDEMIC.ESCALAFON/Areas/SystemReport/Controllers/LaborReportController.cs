using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ESCALAFON.Areas.SystemReport.ViewModels.LaborReport;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.Scale.Implementations;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.Controllers
{
    [Area("SystemReport")]
    [Route("reportes/laborales")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin+","+Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class LaborReportController : BaseController
    {
        private readonly IScaleResolutionService _resolutionService;
        private readonly IScaleResolutionTypeService _resolutionTypeService;
        private readonly IWorkerLaborRegimeService _laborRegimeService;
        private readonly IWorkerLaborInformationService _laborInformationService;

        public LaborReportController(IScaleResolutionService resolutionService,
            IScaleResolutionTypeService resolutionTypeService,
            IWorkerLaborRegimeService laborRegimeService,
            IWorkerLaborInformationService laborInformationService,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials,
            IDataTablesService dataTablesService) :
            base(sharedLocalizer, storageCredentials, dataTablesService)
        {
            _resolutionService = resolutionService;
            _resolutionTypeService = resolutionTypeService;
            _laborRegimeService = laborRegimeService;
            _laborInformationService = laborInformationService;
        }

        /// <summary>
        /// Obtiene la vista inicial para los reportes laborales
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var viewModel = new LaborReportViewModel
                {
                    LstRetirementSystems = await GetRetirementSystems()
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Index", "Home");
            }
        }

        #region Labor Regime Report

        /// <summary>
        /// Obtiene una lista de los Cantidad de registros por regimen laboral
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("regimenes")]
        public async Task<IActionResult> GetLaborRegimes(string search)
        {
            var paginationParameter = GetDataTablePaginationParameter(search);
            var data = await _laborRegimeService.GetWorkerLaborRegimeQuantityReportByPaginationParameters(paginationParameter);

            var pagedList = data.Item2
                .Select(x => new
                {
                    name = x.Item1,
                    quantity = x.Item2
                }).ToList();

            var result = GetDataTablePaginationObject(data.Item1, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene un reporte en excel de los regimens laborales
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un archivo excel</returns>
        [HttpGet("regimenes/reporte")]
        public async Task<FileResult> GetLaborRegimesReport(string search)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                CreateHeaderRow(worksheet);
                await LoadLaborRegimesInformation(worksheet, search);

                worksheet.RangeUsed().SetAutoFilter();

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Nro. de Usuarios por Régimen Laboral.xlsx");
                }
            }
        }

        /// <summary>
        /// Carga en la hoja excel el reporte de los regimens laborales
        /// </summary>
        /// <param name="worksheet">Hoja de excel</param>
        /// <param name="search">Texto de busqueda</param>
        [NonAction]
        private async Task LoadLaborRegimesInformation(IXLWorksheet worksheet, string search)
        {
            var laborRegimes = await _laborRegimeService.GetWorkerLaborRegimeQuantityReport(search);

            var row = 2;
            const int namePosition = 1;
            const int quantityPosition = 2;

            foreach (var item in laborRegimes)
            {
                SetInformationStyle(worksheet, row, namePosition, item.Item1);
                SetInformationStyle(worksheet, row, quantityPosition, item.Item2.ToString());

                row++;
            }
        }

        #endregion

        #region Worker Retirement System

        /// <summary>
        /// Obtiene los tipos de sistema de retiro de pensiones
        /// </summary>
        /// <returns>Retorna una lista para el reporte del sistema de pensiones</returns>
        private async Task<List<Tuple<string, int>>> GetRetirementSystems()
        {
            var retirementSystems = new List<Tuple<string, byte>>
            {
                new Tuple<string, byte>(
                    ConstantHelpers.RETIREMENT_SYSTEM.VALUES[ConstantHelpers.RETIREMENT_SYSTEM.AFP],
                    ConstantHelpers.RETIREMENT_SYSTEM.AFP),
                new Tuple<string, byte>(
                    ConstantHelpers.RETIREMENT_SYSTEM.VALUES[ConstantHelpers.RETIREMENT_SYSTEM.ONP],
                    ConstantHelpers.RETIREMENT_SYSTEM.ONP)
            };

            return await _laborRegimeService.GetRetirementSystemReport(retirementSystems);
        }

        /// <summary>
        /// Crea un reporte excel 
        /// </summary>
        /// <returns>Retorna un archivo excel</returns>
        [HttpGet("sistema-pensionario/reporte")]
        public async Task<FileResult> GetRetirementSystemsReport()
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                CreateHeaderRow(worksheet);
                await LoadRetirementSystemsInformation(worksheet);

                worksheet.RangeUsed().SetAutoFilter();

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Nro. de Usuarios por Sistema de Pensión.xlsx");
                }
            }
        }

        /// <summary>
        /// Carga en la hoja excel la informacion del reporte del sistema de pensiones
        /// </summary>
        /// <param name="worksheet">Hoja de excel</param>
        [NonAction]
        private async Task LoadRetirementSystemsInformation(IXLWorksheet worksheet)
        {
            var retirementSystems = await GetRetirementSystems();

            var row = 2;
            const int namePosition = 1;
            const int quantityPosition = 2;

            foreach (var item in retirementSystems)
            {
                SetInformationStyle(worksheet, row, namePosition, item.Item1);
                SetInformationStyle(worksheet, row, quantityPosition, item.Item2.ToString());

                row++;
            }
        }

        #endregion

        #region Labor User Report

        /// <summary>
        /// Obtiene una lista de los usuarios con la información de su sistema de pensiones
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("usuarios")]
        public async Task<IActionResult> GetUserLabor(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _laborInformationService.GetLaborUserDatatable(sentParameters, search);
            return Ok(result);
        }

        /// <summary>
        /// Generaun excel con la informacion laboral de los usuarios
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un archivo excel</returns>
        [HttpGet("usuarios/reporte")]
        public async Task<FileResult> GetUserLaborReport(string search)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                CreateUserLaborHeaderRow(worksheet);
                await LoadUserLaborInformation(worksheet, search);

                worksheet.RangeUsed().SetAutoFilter();

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Listado de Personal.xlsx");
                }
            }
        }

        /// <summary>
        /// Crea la cabecera para el excel del reporte de informacion laboral
        /// </summary>
        /// <param name="worksheet">Hoja del excel</param>
        [NonAction]
        private static void CreateUserLaborHeaderRow(IXLWorksheet worksheet)
        {
            const int position = 1;
            var column = 0;

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Usuario", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Apellido Paterno", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Apellido Materno", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Nombre", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "DNI", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Fecha de Ingreso", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Régimen Laboral", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Sistema de Pensión", column);

            worksheet.SheetView.FreezeRows(position);
        }

        /// <summary>
        /// Carga la informacion laboral en una hoja excel
        /// </summary>
        /// <param name="worksheet">Hoja excel</param>
        /// <param name="search">Texto de busqueda</param>
        [NonAction]
        private async Task LoadUserLaborInformation(IXLWorksheet worksheet, string search)
        {
            var scaleSections = await _laborInformationService.GetUserLaborReport(search);

            var currentPosition = 2;
            var columnPosition = 0;

            foreach (var item in scaleSections)
            {
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.UserName);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.PaternalSurname);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.MaternalSurname);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Name);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Dni);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.EntryDate);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.LaborRegime);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.RetirementSystem);

                currentPosition++;
                columnPosition = 0;
            }
        }

        #endregion
    }
}
