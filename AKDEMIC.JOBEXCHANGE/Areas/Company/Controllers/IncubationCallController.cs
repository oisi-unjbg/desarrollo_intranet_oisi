using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.JOBEXCHANGE.Areas.Company.ViewModels.IncubationCallViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.JOBEXCHANGE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.JobExchange;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using AKDEMIC.CORE.Extensions;

namespace AKDEMIC.JOBEXCHANGE.Areas.Company.Controllers
{
    [Area("Company")]
    [Route("empresa/documentos-de-convocatoria-de-incubacion")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.ENTERPRISE)]
    public class IncubationCallController : BaseController
    {
        public IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IIncubationCallService _incubationCallService;
        private readonly IDataTablesService _dataTablesService;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        public IncubationCallController(IViewRenderService viewRenderService,
            IWebHostEnvironment environment,
            IConverter dinkConverter,
            UserManager<ApplicationUser> userManager,
            IOptions<CloudStorageCredentials> storageCredentials,
            IDataTablesService dataTablesService,
            IIncubationCallService incubationCallService) : base(userManager)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _storageCredentials = storageCredentials;
            _incubationCallService = incubationCallService;
            _dataTablesService = dataTablesService;
        }

        /// <summary>
        /// Vista inicial de convocatoria de incubacion
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Descarga el documento de incubacion por el rol de superadmin
        /// </summary>
        /// <returns>Retorna un archivo</returns>
        [HttpGet("descargar")]
        public async Task Donwload()
        {
            var incubationCall = await _incubationCallService.IncubationCallAdmin();
            var fileName = incubationCall.Document;
            await AKDEMIC.CORE.Helpers.GeneralHelpers.GetFileForDownload(HttpContext, _storageCredentials, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.INCUBATION_CALL_FILES, fileName);
        }

        /// <summary>
        /// Descarga el documento especificado
        /// </summary>
        /// <param name="id">Identificador de la convocatoria de incubacion</param>
        /// <returns>Retorna un archivo</returns>
        [HttpGet("descargar-documento/{id}")]
        public async Task DonwloadDocumentEnterprise(Guid id)
        {
            var incubationCall = await _incubationCallService.Get(id);
            var fileName = incubationCall.Document;
            await AKDEMIC.CORE.Helpers.GeneralHelpers.GetFileForDownload(HttpContext, _storageCredentials, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.INCUBATION_CALL_FILES, fileName);

        }
        /// <summary>
        /// Guaard un archivo de convocatoria de incubacion
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros de la convocatoria de incubacion</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar-documento")]
        public async Task<IActionResult> SaveDocument(IncubationCallViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Formato inválido para la subida de archivo");
            }
            if (model.Document.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC)
            {
                return BadRequest($"El tamaño del archivo '{model.Document.FileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024}MB");
            }

            if (!model.Document.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
            {
                return BadRequest($"El contenido del archivo '{model.Document.FileName}' es inválido");
            }
            var userId = _userManager.GetUserId(User);
            var storage = new CloudStorageService(_storageCredentials);
            var entity = new IncubationCall()
            {
                UserId = userId,
                Extension = Path.GetExtension(model.Document.FileName),
                Description = model.Description,
                FileName = model.Document.FileName
            };
            entity.Document = await storage.UploadFile(model.Document.OpenReadStream(),
                ConstantHelpers.CONTAINER_NAMES.INCUBATION_CALL_FILES, Path.GetExtension(model.Document.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            await _incubationCallService.Insert(entity);
            return Ok(entity.Document);
        }

        /// <summary>
        /// Obtiene una lista de las convocatorias de incubacion
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-documentos-admin")]
        public async Task<IActionResult> GetIncubationCall(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _incubationCallService.GetIncubationCallAdmin2Datatable(sentParameters,searchValue);
            return Ok(result);
        }
    }
}
