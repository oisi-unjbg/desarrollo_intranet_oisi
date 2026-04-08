using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CareerAccreditationViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN+ "," +
        ConstantHelpers.ROLES.DEAN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY)]
    [Area("Admin")]
    [Route("admin/acreditaciones-carreras")]
    public class CareerAccreditationController : BaseController
    {
        private readonly ICareerService _careerService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ICloudStorageService _cloudStorageService;
        private readonly ICareerLicensureService _careerLicensureService;
        private readonly ICareerAccreditationService _careerAccreditationService;
        private readonly IDataTablesService _dataTablesService;

        public CareerAccreditationController(
            ICareerService careerService,
            IWebHostEnvironment webHostEnvironment,
            ICloudStorageService cloudStorageService,
            ICareerLicensureService careerLicensureService,
            ICareerAccreditationService careerAccreditationService,
            IDataTablesService dataTablesService
            )
        {
            _careerService = careerService;
            _webHostEnvironment = webHostEnvironment;
            _cloudStorageService = cloudStorageService;
            _careerLicensureService = careerLicensureService;
            _careerAccreditationService = careerAccreditationService;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index()
            => View();

        /// <summary>
        /// Obtiene el listado de carreras en base a los siguientes parámetros
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="withAcreditationsActive">Con acreditaciones activas</param>
        /// <returns>Devuelve un objeto con la informacion de las carreras para ser usado en tablas.</returns>
        [HttpGet("get-carreras")]
        public async Task<IActionResult> GetCareers(string searchValue, bool withAcreditationsActive = false)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _careerService.GetCareersDatatableByClaim(parameters, User, searchValue, withAcreditationsActive);
            return Ok(result);
        }

        /// <summary>
        /// Vista en donde se detallan las acreditaciones vencidas y activas.
        /// </summary>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <returns>Returna la vista</returns>
        [HttpGet("{careerId}/acreditaciones")]
        public async Task<IActionResult> CareerAccreditation(Guid careerId)
        {
            var career = await _careerService.Get(careerId);
            ViewBag.CareerId = careerId;
            ViewBag.CareerName = career.Name;
            return View();
        }

        /// <summary>
        /// Obtiene el historial de acreditacion en base a los parámetros
        /// </summary>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Devuelve un objeto con los datos de las acreditaciones para ser usado en tablas.</returns>
        [HttpGet("get-historial")]
        public async Task<IActionResult> GetHistory(Guid careerId, string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _careerAccreditationService.GetCareerAcreditationsHistoryDatatable(parameters, careerId, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el historial de acreditacion en base a los parámetros
        /// </summary>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Devuelve un objeto con los datos de las acreditaciones para ser usado en tablas.</returns>
        [HttpGet("get-historial-licenciamientos")]
        public async Task<IActionResult> GetHistoryLicensure(Guid careerId, string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _careerLicensureService.GetCareerLicensureHistoryDatatable(parameters, careerId, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Agrega una nueva acreditacion
        /// </summary>
        /// <param name="model">Objeto que contiene los datos para crear una acreditacion</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no insertar la acareditacion.</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> Add(CareerAccreditationViewModel model)
        {
            var entity = new CareerAccreditation
            {
                CareerId = model.CareerId,
                Description = model.Description,
                EndDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate),
                StartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate),
            };

            string extension = Path.GetExtension(model.File.FileName);
            entity.ResolutionFile = await _cloudStorageService.UploadFile(model.File.OpenReadStream(),
                                                    ConstantHelpers.CONTAINER_NAMES.CAREER_ACCREDITATION,
                                                    extension,
                                                    CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TEACHING_MANAGEMENT);

            await _careerAccreditationService.Insert(entity);
            return Ok();
        }

        [HttpPost("agregar-licenciamiento")]
        public async Task<IActionResult> AddLicensure(CareerAccreditationViewModel model)
        {
            var entity = new CareerLicensure
            {
                CareerId = model.CareerId,
                Description = model.Description,
                EndDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate),
                StartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate),
            };

            string extension = Path.GetExtension(model.File.FileName);
            entity.ResolutionFile = await _cloudStorageService.UploadFile(model.File.OpenReadStream(),
                                                    ConstantHelpers.CONTAINER_NAMES.CAREER_ACCREDITATION,
                                                    extension,
                                                    CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TEACHING_MANAGEMENT);

            await _careerLicensureService.Insert(entity);
            return Ok();
        }

        /// <summary>
        /// Obtiene los datos de una acreditacion
        /// </summary>
        /// <param name="id">Id del parametro</param>
        /// <returns>Devuelve un objeto con la informacion de la acreditacion</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid id)
        {
            var entity = await _careerAccreditationService.Get(id);
            var data = new
            {
                entity.Id,
                startDate = entity.StartDate.ToLocalDateFormat(),
                endDate = entity.EndDate.ToLocalDateFormat(),
                entity.Description,
                entity.ResolutionFile
            };
            return Ok(data);
        }

        [HttpGet("get-licenciamiento")]
        public async Task<IActionResult> GetLicensure(Guid id)
        {
            var entity = await _careerLicensureService.Get(id);
            var data = new
            {
                entity.Id,
                startDate = entity.StartDate.ToLocalDateFormat(),
                endDate = entity.EndDate.ToLocalDateFormat(),
                entity.Description,
                entity.ResolutionFile
            };
            return Ok(data);
        }

        /// <summary>
        /// Eliminar una acreditacion
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar la acreditacion.</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _careerAccreditationService.Get(id);
            await _careerAccreditationService.Delete(entity);
            return Ok();
        }

        /// <summary>
        /// Listado de acreditaciones
        /// </summary>
        /// <returns>Devuelve un archivo en formato EXCEL</returns>
        [HttpGet("get-reporte-excel")]
        public async Task<IActionResult> GetReportExcel()
        {
            var data = await _careerAccreditationService.GetDataList();
            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Carrera");
            dt.Columns.Add("Descripción");
            dt.Columns.Add("Fec. Inicio");
            dt.Columns.Add("Fec. Fin");

            foreach (var item in data)
                dt.Rows.Add(item.Career.Name,item.Description,item.StartDate.ToLocalDateFormat(),item.EndDate.ToLocalDateFormat());

            dt.AcceptChanges();

            var img = Path.Combine(_webHostEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Listado de Acreditaciones.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Acreditaciones", null);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
