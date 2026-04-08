using AKDEMIC.ADMISSION.Areas.Admission.ViewModels.OrdinaryAdmissionViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admission.Controllers
{
    [Area("Admission")]
    [Route("admision/ordinaria")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    public class OrdinaryAdmissionController : BaseController
    {
        private readonly IPostulantService _postulantService;
        private readonly IApplicationTermAdmissionFileService _applicationTermAdmissionFileService;
        private readonly IAdmissionTypeService _admissionType;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public OrdinaryAdmissionController(IDataTablesService dataTablesService,
            IPostulantService postulantService,
            IWebHostEnvironment environment,
             IOptions<CloudStorageCredentials> storageCredentials,
            IApplicationTermAdmissionFileService applicationTermAdmissionFileService,
            IConfigurationService configurationService, IAdmissionTypeService admissionType) : base(configurationService, dataTablesService)
        {
            _storageCredentials = storageCredentials;
            _postulantService = postulantService;
            _hostingEnvironment = environment;
            _applicationTermAdmissionFileService = applicationTermAdmissionFileService;
            _admissionType = admissionType;
        }

        /// <summary>
        /// Obtiene la vista inicial de la admisión ordinaria
        /// </summary>
        /// <returns>Retorna uan vista</returns>
        public async Task<IActionResult> Index()
        {
            var resultsType = byte.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.AdmissionManagement.ORDINARY_ADMISSION_RESULTS_TYPE));
            ViewData["formatType"] = resultsType;
            return View();
        }

        /// <summary>
        /// Obtiene los postulantes de admisión regular/ordinaria segun los filtros
        /// </summary>
        /// <param name="applicationtermId">Identificador del periodo de aplicación</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("postulantes/get")]
        public async Task<IActionResult> GetPostulants(Guid applicationtermId, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _postulantService.GetRegularAdmissionDatatableClientSide(sentParameters, applicationtermId, search);

            return Ok(result);
        }

        /// <summary>
        /// Sube los resultados según el archivo excel
        /// </summary>
        /// <param name="model">Modelo que contiene el archivo excel a subir</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("subir/resultados")]
        public async Task<IActionResult> UploadResults(ResultViewModel model)
        {
            var resultsType = byte.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.AdmissionManagement.ORDINARY_ADMISSION_RESULTS_TYPE));
            var validCells = resultsType == ConstantHelpers.Admission.ExamResultTypes.MANUAL ? 3 : 2;
            var rowIndex = 2;
            var postulants = await _postulantService.GetPostulantApplicationTermId(model.ApplicationTermId);
            postulants = postulants
                .Where(x => x.PaidAdmission && x.IsVerified
                && !x.AdmissionType.IsCepreAdmissionType)
                .ToList();

            using (var spreadsheetDocument = SpreadsheetDocument.Open(model.FormattedFile.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;

                var test = workbookPart.Workbook;

                foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                        continue;

                    foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        var cells = row.Elements<Cell>();
                        if (cells.Count() < validCells) continue;

                        var postulantCode = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                        var finalScore = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));

                        if (string.IsNullOrEmpty(postulantCode))
                            continue;

                        //var postulant = await _postulantService.GetPostulantByCode(postulantCode, model.ApplicationTermId);
                        var postulant = postulants.FirstOrDefault(x => x.Code == postulantCode);
                        if (postulant == null /*|| postulant.AdmissionType.Type != CORE.Helpers.ConstantHelpers.ADMISSION_MODE.ORDINARY*/) continue;

                        var isDecimal = decimal.TryParse(finalScore, out decimal decimalFinalScore);

                        if (!isDecimal)
                            return BadRequest($"Fila {rowIndex}: Se encontraron puntajes con formato no válido.");

                        postulant.FinalScore = decimalFinalScore;

                        if (resultsType == ConstantHelpers.Admission.ExamResultTypes.MANUAL)
                        {
                            var entryState = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                            if (!string.IsNullOrEmpty(entryState))
                            {
                                switch (entryState.ToUpper())
                                {
                                    case "SI":
                                    case "SÍ":
                                        postulant.AdmissionState = ConstantHelpers.Admission.Postulant.AdmissionState.ADMITTED;
                                        break;
                                    default:
                                        postulant.AdmissionState = ConstantHelpers.Admission.Postulant.AdmissionState.NOT_ADMITTED;
                                        break;
                                }
                            }
                        }

                        if (cells.Count() > validCells)
                        {
                            var admissionTypeString = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(validCells));
                            var admissionType = await _admissionType.GetNameByCellExcel(admissionTypeString);

                            if (admissionType == null) return BadRequest($"Fila {rowIndex}: No se encontró la Modalidad de Admisión '{admissionTypeString}'");

                            postulant.AdmissionTypeId = admissionType.Id;
                        }

                        rowIndex++;
                    }
                }
            }

            await _postulantService.UpdateRange(postulants);

            if (resultsType == ConstantHelpers.Admission.ExamResultTypes.AUTOMATIC)
                await _postulantService.ProcessOrdinaryPostulantsResults(model.ApplicationTermId);

            var storage = new CloudStorageService(_storageCredentials);
            var files = new List<ApplicationTermAdmissionFile>
            {
                new ApplicationTermAdmissionFile
                {
                    Type = ConstantHelpers.ADMISSION_FILE.FORMATTED_FILE,
                    Url = await storage.UploadFile(model.FormattedFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.ADMISSIONTERMFILES, Path.GetExtension(model.FormattedFile.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ADMISSION),
                    ApplicationTermId = model.ApplicationTermId
                },
                new ApplicationTermAdmissionFile
                {
                    Type = ConstantHelpers.ADMISSION_FILE.ORIGINAL,
                    Url = await storage.UploadFile(model.OriginalFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.ADMISSIONTERMFILES, Path.GetExtension(model.OriginalFile.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ADMISSION),
                    ApplicationTermId = model.ApplicationTermId
                }
            };

            await _applicationTermAdmissionFileService.InsertRange(files);

            return Ok();
        }
    }
}
