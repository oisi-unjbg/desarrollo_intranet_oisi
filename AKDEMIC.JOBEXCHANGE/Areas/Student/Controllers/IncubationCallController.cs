using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.JOBEXCHANGE.Areas.Company.ViewModels.IncubationCallViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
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
using AKDEMIC.SERVICE.Services.Generals.Interfaces;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.STUDENTS)]
    [Area("Student")]
    [Route("alumno/documentos-de-convocatoria-de-incubacion")]
    public class IncubationCallController : BaseController
    {
        public IConverter _dinkConverter;
        private readonly IDataTablesService _dataTablesService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IIncubationCallService _incubationCallService;        
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        public IncubationCallController(IViewRenderService viewRenderService,
            IWebHostEnvironment environment, 
            IConverter dinkConverter,
            UserManager<ApplicationUser> userManager,
            IRoleService roleService,
            IDataTablesService dataTablesService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IIncubationCallService incubationCallService) : base(userManager,roleService)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _storageCredentials = storageCredentials;
            _incubationCallService = incubationCallService;
            _dataTablesService = dataTablesService;
        }

        /// <summary>
        /// Obtiene la vista inicial de la convocatoria de incubacion
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }


        /// <summary>
        /// Obtiene la vista inicial para la subida de documentos de convocatoria de incubacion
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("subida-de-documentos")]
        public IActionResult UploadDocument()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de documentos de convocatoria de incubacion
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="rolId">Identificador del rol</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-documentos")]
        public async Task<IActionResult> GetDocuments(string searchValue, string rolId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _incubationCallService.GetIncubationCallAceptedDatatable(sentParameters,rolId,searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Descarga el archivo de la convocatoria de incubacion
        /// </summary>
        /// <param name="cid">Identificador de la convocatoria de incubacion</param>
        /// <returns>Retorna una archivo</returns>
        [HttpGet("descargar/{cid}")]
        public async Task Donwload(Guid cid)
        {

            var incubationCall = await _incubationCallService.Get(cid);
            var fileName = incubationCall.Document;
            await GeneralHelpers.GetFileForDownload(HttpContext, _storageCredentials, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.INCUBATION_CALL_FILES, fileName);

        }

        /// <summary>
        /// Obtiene una lista de roles para estudiante o empresa en formato para un select
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-roles")]
        public async Task<IActionResult> GetRoles()
        {
            var result = await _roleService.GetAllAsSelect2ByStudentAndEnterpriseClientSide();            
            return Ok(result);
        }

        /// <summary>
        /// Guarda el documento de incubacion
        /// </summary>
        /// <param name="model">Retorna el modelo de documento de incubacion</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar-documento")]
        public async Task<IActionResult> SaveDocument(IncubationCallViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Formato inválido para la subida de archivo");
            }
            if (model.Document.Length > (ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC/20) * 2)
            {
                return BadRequest($"El tamaño del archivo '{model.Document.FileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024 / 10}MB");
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
        /// Obtiene una lista de las convocatoria de incubacion del admin
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-documentos-admin")]
        public async Task<IActionResult> GetIncubationCallAdmin(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _incubationCallService.GetIncubationCallAdmin2Datatable(sentParameters, searchValue);
            return Ok(result);
        }
    }
}
