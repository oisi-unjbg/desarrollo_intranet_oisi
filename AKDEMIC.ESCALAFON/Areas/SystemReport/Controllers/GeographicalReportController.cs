using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.Controllers
{
    [Area("SystemReport")]
    [Route("reportes/geograficos")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class GeographicalReportController : BaseController
    {
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;

        public GeographicalReportController(
            IDataTablesService dataTablesService,
            IUserService userService,
            IDepartmentService departmentService,
            IProvinceService provinceService,
            IDistrictService districtService,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(dataTablesService, sharedLocalizer, storageCredentials, userService)
        {
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
        }

        /// <summary>
        /// Obtiene la vista inicial de reporte geografico
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        public IActionResult Index() => View();

        #region Departments Report

        /// <summary>
        /// Obtiene una lista de los departamentos
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("departamentos")]
        public async Task<IActionResult> GetDepartments(string search)
        {
            var paginationParameter = GetDataTablePaginationParameter(search);
            var data = await _departmentService.GetDepartmentsQuantityReportByPaginationParameters(paginationParameter);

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
        /// Obtiene un reporte en excel de departamentos
        /// </summary>
        /// <param name="search">texto de busqueda</param>
        /// <returns>Retorna una archivo en formato excel</returns>
        [HttpGet("departamentos/reporte")]
        public async Task<FileResult> GetDepartmentsReport(string search)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                CreateHeaderRow(worksheet);
                await LoadDepartmentsInformation(worksheet, search);

                worksheet.RangeUsed().SetAutoFilter();

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Nro. de Usuarios por Departamento.xlsx");
                }
            }
        }

        /// <summary>
        /// Funcion privada que carga los departamentos en la hoja de excel
        /// </summary>
        /// <param name="worksheet">Hoja de excel</param>
        /// <param name="search">texto de busqueda</param>
        [NonAction]
        private async Task LoadDepartmentsInformation(IXLWorksheet worksheet, string search)
        {
            var departments = await _departmentService.GetDepartmentsTypeQuantityReport(search);

            var row = 2;
            const int namePosition = 1;
            const int quantityPosition = 2;

            foreach (var item in departments)
            {
                SetInformationStyle(worksheet, row, namePosition, item.Item1);
                SetInformationStyle(worksheet, row, quantityPosition, item.Item2.ToString());

                row++;
            }
        }

        #endregion

        #region Provinces Report

        /// <summary>
        /// Obtiene una lista de las provincias
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("provincias")]
        public async Task<IActionResult> GetProvinces(string search)
        {
            var paginationParameter = GetDataTablePaginationParameter(search);
            var data = await _provinceService.GetProvincesQuantityReportByPaginationParameters(paginationParameter);

            var pagedList = data.Item2
                .Select(x => new
                {
                    department = x.Item1,
                    province = x.Item2,
                    quantity = x.Item3
                }).ToList();

            var result = GetDataTablePaginationObject(data.Item1, pagedList);

            return Ok(result);
        }


        /// <summary>
        /// Obtiene un reporte en excel de provincias
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna una archivo en formato excel</returns>
        [HttpGet("provincias/reporte")]
        public async Task<FileResult> GetProvincesReport(string search)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                CreateProvincesHeaderRow(worksheet);
                await LoadProvincesInformation(worksheet, search);

                worksheet.RangeUsed().SetAutoFilter();

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Nro. de Usuarios por Provincia.xlsx");
                }
            }
        }

        /// <summary>
        /// Formatea la cabecera de la Hoja excel
        /// </summary>
        /// <param name="worksheet">Hoja Excel</param>
        [NonAction]
        private static void CreateProvincesHeaderRow(IXLWorksheet worksheet)
        {
            const int position = 1;
            var column = 0;

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Departamento", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Provincia", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "Cantidad", column);

            worksheet.SheetView.FreezeRows(position);
        }

        /// <summary>
        /// Carga informacion de las provincias a la hoja excel
        /// </summary>
        /// <param name="worksheet">Hoja Excel</param>
        /// <param name="search">Texto de busqueda</param>
        [NonAction]
        private async Task LoadProvincesInformation(IXLWorksheet worksheet, string search)
        {
            var departments = await _provinceService.GetProvincesTypeQuantityReport(search);

            var row = 2;
            const int departmentPosition = 1;
            const int provincePosition = 2;
            const int quantityPosition = 3;

            foreach (var item in departments)
            {
                SetInformationStyle(worksheet, row, departmentPosition, item.Item1);
                SetInformationStyle(worksheet, row, provincePosition, item.Item2);
                SetInformationStyle(worksheet, row, quantityPosition, item.Item3.ToString());

                row++;
            }
        }

        #endregion

        #region User District Report

        /// <summary>
        /// Obtiene una lista con los usuarios y su informacion geografica
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("usuarios")]
        public async Task<IActionResult> GetUserUbication(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _userService.GetScaleGeographicalUsersDatatable(sentParameters, search);
            return Ok(result);
        }

        /// <summary>
        /// Genera un excel con la información geografica de los usuarios
        /// </summary>
        /// <returns>Retorna un archivo excel</returns>
        [HttpGet("usuarios/reporte")]
        public async Task<FileResult> GetUserUbicationReport()
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                CreateUserUbicationHeaderRow(worksheet);
                await LoadUserUbicationInformation(worksheet);

                worksheet.RangeUsed().SetAutoFilter();

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Ubicación Geográfica por Usuario.xlsx");
                }
            }
        }

        /// <summary>
        /// Crea la cabecera para el reporte excel de ubicacion geografica de los usuarios
        /// </summary>
        /// <param name="worksheet">Hoja excel</param>
        [NonAction]
        private static void CreateUserUbicationHeaderRow(IXLWorksheet worksheet)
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
            SetHeaderRowStyle(worksheet, "Tipo Documento", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Documento", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Teléfono", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Estado Civil", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Fecha de Nacimiento", column); 

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Pais", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Departamento", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Provincia", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Distrito", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Dirección", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Campus", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Pabellón", column);

            worksheet.SheetView.FreezeRows(position);
        }

        /// <summary>
        /// Carga la informacion geografica de los usuarios en una hoja excel
        /// </summary>
        /// <param name="worksheet">Hoja Excel</param>
        [NonAction]
        private async Task LoadUserUbicationInformation(IXLWorksheet worksheet)
        {
            var users = await _userService.GetScaleGeographicalUsersReport();

            var currentPosition = 2;
            var columnPosition = 0;

            foreach (var item in users)
            {
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.UserName);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.PaternalSurname);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.MaternalSurname);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Name);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.DocumentType);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Document);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.PhoneNumber);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.CivilStatus);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.BirthDate);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Country);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Department);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Province);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.District);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Address);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Campus);
                SetInformationStyle(worksheet, currentPosition, ++columnPosition, item.Building);


                currentPosition++;
                columnPosition = 0;
            }
        }

        #endregion
    }
}
