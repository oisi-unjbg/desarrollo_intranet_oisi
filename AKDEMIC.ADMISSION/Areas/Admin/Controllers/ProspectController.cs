using AKDEMIC.ADMISSION.Areas.Admin.ViewModels.ProspectViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Admin")]
    [Route("admin/prospectos")]
    public class ProspectController : BaseController
    {
        private readonly IProspectService _prospectService;
        private readonly IPostulantService _postulantService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        public ProspectController(
            IDataTablesService dataTablesService,
            IProspectService prospectService,
            IPostulantService postulantService,
            IOptions<CloudStorageCredentials> storageCredentials
            ) : base(dataTablesService)
        {
            _prospectService = prospectService;
            _postulantService = postulantService;
            _storageCredentials = storageCredentials;
        }
        /// <summary>
        /// Obtiene la vista inicial de prospectos de admisión
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de prospectos de admisión
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetProspects()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _prospectService.GetDatatable(sentParameters);
            return Ok(result);
        }

        /// <summary>
        /// Crea un nuevo prospecto de admisión
        /// </summary>
        /// <param name="model">Modelo que contiene el nuevo prospecto de admisión</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Create(ProspectViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (model.Start >= model.End)
                return BadRequest("Inicio no puede ser mayor ni igual que Fin.");

            var exist = await _prospectService.AnyInRange(model.Start, model.End);
            if (exist)
                return BadRequest("El rango coincide con otro ya creado.");

            var file = "";
            if (model.File != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                file = await storage.UploadFile(model.File.OpenReadStream(),
                    "prospect",
                    Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ADMISSION);
            }

            await _prospectService.Insert(new Prospect
            {
                Start = model.Start,
                End = model.End,
                Status = 1,
                ConceptId = model.ConceptId,
                ApplicationTermId = model.ApplicationTermId,
                File = file
            });
            return Ok();
        }
        /// <summary>
        /// Desactiva el prospecto de admisión
        /// </summary>
        /// <param name="id">Identificador del prospecto de admisión</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("desactivar/{id}")]
        public async Task<IActionResult> Update(Guid id)
        {
            var prospect = await _prospectService.Get(id);
            prospect.Status = 0;
            await _prospectService.Update(prospect);
            return Ok();
        }
        /// <summary>
        /// Elimina el prospecto de admisión
        /// </summary>
        /// <param name="id">Identificador del prospecto de admisión</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var candelete = await _prospectService.CanDelete(id);
            if (candelete)
            {
                var prospect = await _prospectService.Get(id);
                await _prospectService.Delete(prospect);

                return Ok();
            }
            return BadRequest("Existe información relacionada");
        }
    }
}
