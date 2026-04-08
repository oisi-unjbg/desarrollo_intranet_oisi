using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.IncubationCallViewModels;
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
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/documentos-de-convocatoria-de-incubacion")]
    public class IncubationCallController : BaseController
    {
        public IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IIncubationCallService _incubationCallService;
        private readonly IDataTablesService _dataTablesService;

        public IncubationCallController(
            IIncubationCallService incubationCallService,
            IDataTablesService dataTablesService,
            IViewRenderService viewRenderService,
            IWebHostEnvironment environment,
            IConverter dinkConverter,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IOptions<CloudStorageCredentials> storageCredentials
        ) : base( userManager, roleManager)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _storageCredentials = storageCredentials;
            _incubationCallService = incubationCallService;
            _dataTablesService = dataTablesService;
        }

        /// <summary>
        /// Obtiene la vista inicial de convocatoria de incubacion
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene la vista del listado de documentos
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("listado-de-documentos")]
        public IActionResult DocumentList() => View();

        /// <summary>
        /// Obtiene los roles que son estudiantes o empresas
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("obtener-roles")]
        public async Task<IActionResult> GetRoles()
        {
            var roles = _roleManager.Roles;
            var result = await roles.Where(x => x.Name == ConstantHelpers.ROLES.STUDENTS || x.Name == ConstantHelpers.ROLES.ENTERPRISE)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();
            result.Insert(0, new { id = "", text = "Todas" });
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de documentos de evaluacion por rol
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="rolId">Rol</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-documentos-de-evaluacion")]
        public async Task<IActionResult> GetDocumentsToEvaluate(string searchValue, string rolId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _incubationCallService.GetIncubationCallNotAdminDatatable(sentParameters, rolId, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de documentos de evaluacion solo empresas
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-documentos-empresa")]
        public async Task<IActionResult> GetAbilites(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _incubationCallService.GetIncubationCallEnterpriseDatatable(sentParameters, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Guarda un documento nuevo
        /// </summary>
        /// <param name="model">Modelo que contiene una lista de documentos</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar-documentos")]
        public async Task<IActionResult> SaveDocument(List<IncubationCallViewModel> model)
        {
            var documentFiles = model;
            var userId = _userManager.GetUserId(User);
            if (documentFiles != null)
            {
                foreach (var documentFile in documentFiles)
                {
                    var fileName = documentFile.DocumentFile.DocumentFile.FileName;

                    if (documentFile.DocumentFile.DocumentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC)
                    {
                        return BadRequest($"El tamaño del archivo '{fileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024}MB");
                    }

                    if (!documentFile.DocumentFile.DocumentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
                    {
                        return BadRequest($"El contenido del archivo '{fileName}' es inválido");
                    }
                }

                var cloudStorageService = new CloudStorageService(_storageCredentials);
                var incubationCallFiles = new List<IncubationCall>();

                foreach (var documentFile in documentFiles)
                {
                    try
                    {
                        var uploadFilePath = await cloudStorageService.UploadFile(documentFile.DocumentFile.DocumentFile.OpenReadStream(), 
                            ConstantHelpers.CONTAINER_NAMES.INCUBATION_CALL_FILES, Path.GetExtension(documentFile.DocumentFile.DocumentFile.FileName), 
                            ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);

                        incubationCallFiles.Add(new IncubationCall
                        {
                            UserId = userId,
                            Extension = Path.GetExtension(documentFile.DocumentFile.DocumentFile.FileName),
                            Document = uploadFilePath,
                            Description = documentFile.Description,
                            FileName = documentFile.DocumentFile.DocumentFile.FileName,
                            IsAccepted = true
                        });
                    }
                    catch (Exception)
                    {
                        return BadRequest($"Hubo un problema al subir el archivo '{documentFile.DocumentFile.DocumentFile.FileName}'");
                    }
                }
                await _incubationCallService.InsertRange(incubationCallFiles);
                return Ok();
            }
            else
            {
                return BadRequest("Hubo un error");
            }
        }

        /// <summary>
        /// Aprueba el documento en caso no este aprobado
        /// </summary>
        /// <param name="id">Identificador de incubacion</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("cambiar-estado")]
        public async Task<IActionResult> ChangeStatus(Guid id)
        {
            var incubationCall = await _incubationCallService.Get(id);
            if (incubationCall == null)
            {
                return BadRequest("No se pudo encontrar el documento a aprobar");
            }
            if (!incubationCall.IsAccepted)
            {
                incubationCall.IsAccepted = true;
                await _incubationCallService.Update(incubationCall);
                return Ok();
            }
            else
            {
                return BadRequest("El documento ya se encuentra aprobado");
            }
        }

        /// <summary>
        /// Descarga el archivo
        /// </summary>
        /// <returns>Retorna el archivo</returns>
        [HttpGet("descargar")]
        public async Task Donwload()
        {
            var userId = _userManager.GetUserId(User);
            var fileName = "documento de convocatoria de incubacion";
            var fileNameToDownload = "";
            var incubationCall = await _incubationCallService.GetByUser(userId);
            if (!string.IsNullOrEmpty(incubationCall.Document))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.INCUBATION_CALL_FILES, incubationCall.Document.Split('/').Last());

                    // Download file         
                    if (!String.IsNullOrEmpty(incubationCall.Description))
                    {
                        fileNameToDownload = $"{incubationCall.Description}";
                    }
                    else
                    {
                        fileNameToDownload = $"{fileName}{incubationCall.Extension}";
                    }

                    var text = $"attachment;filename=\"{fileNameToDownload.Normalize().Replace(' ', '_')}\"";
                    HttpContext.Response.Headers["Content-Disposition"] = text;
                    mem.Position = 0;
                    mem.CopyTo(HttpContext.Response.Body);
                }
            }

        }

        /// <summary>
        /// Descarga el documento del registro especificado
        /// </summary>
        /// <param name="id">Identificador de incubacion</param>
        /// <returns>Retorna el documento</returns>
        [HttpGet("descargar-documento/{id}")]
        public async Task DonwloadDocumentEnterprise(Guid id)
        {
            var incubationCall = await _incubationCallService.Get(id);
            var fileName = incubationCall.Document;
            await GeneralHelpers.GetFileForDownload(HttpContext, _storageCredentials, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.INCUBATION_CALL_FILES, fileName);

        }

        /// <summary>
        /// Obtiene la lista de incubaciones de administrador
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-documentos-admin")]
        public async Task<IActionResult> GetIncubationCall(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _incubationCallService.GetIncubationCallAdminDatatable(sentParameters, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Elimina el documento
        /// </summary>
        /// <param name="id">Identificador de documento</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar-documento/{id}")]
        public async Task<IActionResult> DeleteIncubationCall(Guid id)
        {
            var incubationCall = await _incubationCallService.Get(id);
            if (incubationCall == null)
            {
                return BadRequest("No se pudo encontrar el documento");
            }
            else
            {
                await _incubationCallService.Delete(incubationCall);
            }
            return Ok();
        }
    }
}
