using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.ESCALAFON.Controllers;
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
    [Route("reportes/resoluciones")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class ResolutionReportController : BaseController
    {
        private readonly IScaleResolutionService _resolutionService;
        private readonly IScaleResolutionTypeService _resolutionTypeService;
        private readonly IScaleSectionService _scaleSectionService;

        public ResolutionReportController(IScaleResolutionService resolutionService,
            IScaleResolutionTypeService resolutionTypeService,
            IScaleSectionService scaleSectionService,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials)
        {
            _resolutionService = resolutionService;
            _resolutionTypeService = resolutionTypeService;
            _scaleSectionService = scaleSectionService;
        }

        /// <summary>
        /// Obtiene la vista inicial del reporte de resoluciones
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        public IActionResult Index() => View();

        #region Resolution Type Report

        /// <summary>
        /// Obtiene la lista de los tipos de resoluciones con su cantidad según el reporte
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("tipos")]
        public async Task<IActionResult> GetResolutionTypes(string search)
        {
            var paginationParameter = GetDataTablePaginationParameter(search);
            var data = await _resolutionTypeService.GetResolutionTypeQuantityReportByPaginationParameters(paginationParameter);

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
        /// Crea un reporte de las resoluciones en formato excel
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un archivo reporte en formato excel</returns>
        [HttpGet("tipos/reporte")]
        public async Task<FileResult> GetResolutionTypeReport(string search)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                CreateHeaderRow(worksheet);
                await LoadResolutionTypeInformation(worksheet, search);

                worksheet.RangeUsed().SetAutoFilter();

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Nro. de Resoluciones por Tipo de Resolución.xlsx");
                }
            }
        }

        /// <summary>
        /// Carga la información del reporte de resoluciones en la Hoja Excel
        /// </summary>
        /// <param name="worksheet">Hoja Excel</param>
        /// <param name="search">Texto de busqueda</param>
        [NonAction]
        private async Task LoadResolutionTypeInformation(IXLWorksheet worksheet, string search)
        {
            var resolutionTypes = await _resolutionTypeService.GetResolutionTypeQuantityReport(search);

            var row = 2;
            const int namePosition = 1;
            const int quantityPosition = 2;

            foreach (var item in resolutionTypes)
            {
                SetInformationStyle(worksheet, row, namePosition, item.Item1);
                SetInformationStyle(worksheet, row, quantityPosition, item.Item2.ToString());

                row++;
            }
        }

        #endregion

        #region Resolution Section Report

        /// <summary>
        /// Obtiene la lista de secciones y su cantidad de registros
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("secciones")]
        public async Task<IActionResult> GetResolutionSections(string search)
        {
            var paginationParameter = GetDataTablePaginationParameter(search);
            var data = await _scaleSectionService.GetScaleSectionQuantityReportByPaginationParameters(paginationParameter);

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
        /// Genera el reporte en formato excel
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un archivo excel</returns>
        [HttpGet("secciones/reporte")]
        public async Task<FileResult> GetResolutionSectionReport(string search)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                CreateHeaderRow(worksheet);
                await LoadResolutionSectionInformation(worksheet, search);

                worksheet.RangeUsed().SetAutoFilter();

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Nro. de Resoluciones por Secciones.xlsx");
                }
            }
        }

        /// <summary>
        /// Llena la hoja Excel con el reporte
        /// </summary>
        /// <param name="worksheet">Hoja excel</param>
        /// <param name="search">Texto de busqueda</param>
        [NonAction]
        private async Task LoadResolutionSectionInformation(IXLWorksheet worksheet, string search)
        {
            var scaleSections = await _scaleSectionService.GetScaleSectionQuantityReport(search);

            var currentPosition = 2;
            const int namePosition = 1;
            const int quantityPosition = 2;

            foreach (var item in scaleSections)
            {
                SetInformationStyle(worksheet, currentPosition, namePosition, item.Item1);
                SetInformationStyle(worksheet, currentPosition, quantityPosition, item.Item2.ToString());

                currentPosition++;
            }
        }

        #endregion

        #region Resolution User Report

        /// <summary>
        /// Obtiene una lista de usuarios con cantidad de resoluciones segun filtros
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="dedicationId">Identificador de Dedicación Laboral</param>
        /// <param name="conditionId">Identificador de Condición Laboral</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("usuarios")]
        public async Task<IActionResult> GetUserResolution(string search, Guid? dedicationId, Guid? conditionId)
        {
            var paginationParameter = GetDataTablePaginationParameter(search);
            var data = await _resolutionService.GetUserResolutionsQuantityReportByPaginationParameters(paginationParameter, dedicationId, conditionId);

            var pagedList = data.Item2
                .Select(x => new
                {
                    userName = x.Item1.UserName,
                    name = x.Item1.Name,
                    paternalSurname = x.Item1.PaternalSurname,
                    maternalSurname = x.Item1.MaternalSurname,
                    dni = x.Item1.Dni,
                    roles = x.Item1.ConcatenatedRoles,
                    quantity = x.Item2
                }).ToList();

            var result = GetDataTablePaginationObject(data.Item1, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// General un reporte en excel
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un archivo Excel</returns>
        [HttpGet("usuarios/reporte")]
        public async Task<FileResult> GetUserResolutionReport(string search)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                CreateUserResolutionsHeaderRow(worksheet);
                await LoadUserResolutionInformation(worksheet, search);

                worksheet.RangeUsed().SetAutoFilter();

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Nro. de Resoluciones por Usuario.xlsx");
                }
            }
        }

        /// <summary>
        /// Crea la cabecera del reporte excel
        /// </summary>
        /// <param name="worksheet">Hoja de excel</param>
        [NonAction]
        private static void CreateUserResolutionsHeaderRow(IXLWorksheet worksheet)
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
            SetHeaderRowStyle(worksheet, "Roles", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "Resoluciones", column);

            worksheet.SheetView.FreezeRows(position);
        }

        /// <summary>
        /// Llena la informacion del reporte en la hoja excel
        /// </summary>
        /// <param name="worksheet">Hoja excel</param>
        /// <param name="search">Texto de busqueda</param>
        [NonAction]
        private async Task LoadUserResolutionInformation(IXLWorksheet worksheet, string search)
        {
            var scaleSections = await _resolutionService.GetUserResolutionsQuantityReport(search);

            var currentPosition = 2;
            var columnPosition = 0;

            foreach (var item in scaleSections)
            {
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Item1.UserName);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Item1.PaternalSurname);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Item1.MaternalSurname);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Item1.Name);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Item1.Dni);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Item1.ConcatenatedRoles);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Item2.ToString());

                currentPosition++;
                columnPosition = 0;
            }
        }

        #endregion
    }
}
