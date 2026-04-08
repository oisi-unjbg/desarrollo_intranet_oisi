using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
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
    [Route("reportes/informes")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR+","+Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class PermitController : BaseController
    {
        private readonly IScalePermitAuthorizationService _permitAuthorizationService;
        private readonly IScaleVacationAuthorizationService _vacationAuthorizationService;
        private readonly IScaleLicenseAuthorizationService _licenseAuthorizationService;

        public PermitController(IScalePermitAuthorizationService permitAuthorizationService,
            IScaleVacationAuthorizationService vacationAuthorizationService,
            IScaleLicenseAuthorizationService licenseAuthorizationService,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials)
        {
            _permitAuthorizationService = permitAuthorizationService;
            _vacationAuthorizationService = vacationAuthorizationService;
            _licenseAuthorizationService = licenseAuthorizationService;
        }

        /// <summary>
        /// Obtiene la vista inicial del reporte de permisos
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        #region Permit

        /// <summary>
        /// Obtiene una lista de permisos registrados a los usuarios
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("permisos")]
        public async Task<IActionResult> GetPermitAuthorizations(string search)
        {
            var paginationParameter = GetDataTablePaginationParameter(search);
            var data = await _permitAuthorizationService.GetPermitAuthorizationsReportByPaginationParameters(paginationParameter, User);

            var result = GetDataTablePaginationObject(data.Item1, data.Item2);

            return Ok(result);
        }

        /// <summary>
        /// Generar un report en excel de los permisos
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un archivo excel</returns>
        [HttpGet("permisos/reporte")]
        public async Task<FileResult> GetPermitAuthorizationsReport(string search)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                CreatePermitAuthorizationsHeaderRow(worksheet);
                await LoadPermitAuthorizationsInformation(worksheet, search);

                worksheet.RangeUsed().SetAutoFilter();

                Response.Cookies.Append("fileDownload", "true", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddHours(1) });

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Reporte de Permisos.xlsx");
                }
            }
        }

        /// <summary>
        /// Crea la cabecera del excel para el reporte de permisos 
        /// </summary>
        /// <param name="worksheet">Hoja de excel</param>
        [NonAction]
        private static void CreatePermitAuthorizationsHeaderRow(IXLWorksheet worksheet)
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
            SetHeaderRowStyle(worksheet, "Número de Resolución", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Resolución", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Tipo", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Con goce de remuneración", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Horas de Permiso", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Fecha de Expedición", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Fecha de Inicio", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Fecha de Fin", column);

            worksheet.SheetView.FreezeRows(position);
        }

        /// <summary>
        /// Carga la informacion del reporte de permisos en la hoja de excel
        /// </summary>
        /// <param name="worksheet">Hoja de excel</param>
        /// <param name="search">Texto de busqueda</param>
        [NonAction]
        private async Task LoadPermitAuthorizationsInformation(IXLWorksheet worksheet, string search)
        {
            var permits = await _permitAuthorizationService.GetPermitAuthorizationsReport(search);

            var currentPosition = 2;
            var columnPosition = 0;

            foreach (var item in permits)
            {
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.User.UserName);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.User.PaternalSurname);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.User.MaternalSurname);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Reason);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.User.Dni);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.ResolutionNumber);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Reason);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.LicenseResolutionType.Name);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.IsRemunerated ? "Sí" : "No");
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.PermitHour.ToString());
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.ExpeditionFormattedDate);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.FormattedBeginDate);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.FormattedEndDate);

                currentPosition++;
                columnPosition = 0;
            }
        }

        #endregion


        #region Vacation

        /// <summary>
        /// Obtiene una lista de vacaciones de los usuarios
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("vacaciones")]
        public async Task<IActionResult> GetVacationAuthorizations(string search)
        {
            var paginationParameter = GetDataTablePaginationParameter(search);
            var data = await _vacationAuthorizationService.GetVacationAuthorizationsReportByPaginationParameters(paginationParameter, User);

            var result = GetDataTablePaginationObject(data.Item1, data.Item2);

            return Ok(result);
        }

        /// <summary>
        /// Genera un reporte excel de las vacaciones de los usuarios
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un archivo excel</returns>
        [HttpGet("vacaciones/reporte")]
        public async Task<FileResult> GetVacationAuthorizationsReport(string search)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                CreateVacationAuthorizationsHeaderRow(worksheet);
                await LoadVacationAuthorizationsInformation(worksheet, search);

                worksheet.RangeUsed().SetAutoFilter();

                Response.Cookies.Append("fileDownload", "true", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddHours(1) });

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Reporte de Vacaciones.xlsx");
                }
            }
        }

        /// <summary>
        /// Genera la cabecera del reporte de vacaciones
        /// </summary>
        /// <param name="worksheet">Hoja de excel</param>
        [NonAction]
        private static void CreateVacationAuthorizationsHeaderRow(IXLWorksheet worksheet)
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
            SetHeaderRowStyle(worksheet, "Número de Resolución", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Resolución", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Tipo", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Fecha de Expedición", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Fecha de Inicio", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Fecha de Fin", column);

            worksheet.SheetView.FreezeRows(position);
        }

        /// <summary>
        /// Carga la informacion de las vacaciones de lso usuarios en la hoja de excel
        /// </summary>
        /// <param name="worksheet">Hoja de excel</param>
        /// <param name="search">Texto de busqueda</param>
        [NonAction]
        private async Task LoadVacationAuthorizationsInformation(IXLWorksheet worksheet, string search)
        {
            var permits = await _vacationAuthorizationService.GetVacationAuthorizationsReport(search,User);

            var currentPosition = 2;
            var columnPosition = 0;

            foreach (var item in permits)
            {
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.User.UserName);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.User.PaternalSurname);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.User.MaternalSurname);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Reason);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.User.Dni);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.ResolutionNumber);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Reason);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.LicenseResolutionType.Name);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.ExpeditionFormattedDate);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.FormattedBeginDate);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.FormattedEndDate);

                currentPosition++;
                columnPosition = 0;
            }
        }

        #endregion
    }
}
