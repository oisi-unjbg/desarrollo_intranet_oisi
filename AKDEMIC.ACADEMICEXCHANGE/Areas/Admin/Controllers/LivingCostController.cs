using AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.LivingCost;
using AKDEMIC.ACADEMICEXCHANGE.Controllers;
using AKDEMIC.ACADEMICEXCHANGE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading.Tasks;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin/costo-de-vida")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_EXCHANGE_ADMIN)]
    public class LivingCostController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ILivingCostService _livingCostService;

        public LivingCostController(IDataTablesService dataTablesService, ILivingCostService livingCostService, ICloudStorageService cloudStorageService) : base(cloudStorageService)
        {
            _dataTablesService = dataTablesService;
            _livingCostService = livingCostService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost("nuevo")]
        public async Task<IActionResult> Add(LivingCostViewModel model)
        {
            if (await _livingCostService.AnyByName(model.Description))
                return BadRequest($"Existe un archivo con el nombre '{model.Description}'");

            var entity = new LivingCost
            {
                Description = model.Description
            };

            if (model.DocumentFile != null)
            {
                int MaxContentLength = 1024 * 1024 * 50; //Max 50 MB file
                if (model.DocumentFile.Length > MaxContentLength)
                    return BadRequest("El tamaño del archivo no puede ser mayor a 50MB.");

                var extension = Path.GetExtension(model.DocumentFile.FileName).ToLower();
                var url = await _cloudStorageService.UploadFile(model.DocumentFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.LIVING_COST, 
                    extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ACADEMIC_EXCHANGE);
                entity.UrlFile = url;
            }

            await _livingCostService.Insert(entity);
            return Ok();
        }
        
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _livingCostService.GetLivingCostDataTable(parameters, search);
            return Ok(result);
        }

        [HttpGet("detalles/get/{id}")]
        public async Task<IActionResult> GetDetails(Guid id)
        {
            var document = await _livingCostService.Get(id);
            return Ok(document);
        }

        [HttpPost("eliminar/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _livingCostService.DeleteById(id);
            return Ok();
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(LivingCostViewModel model)
        {
            if (await _livingCostService.AnyByName(model.Description, model.Id))
                return BadRequest($"Existe un archivo con el nombre '{model.Description}'");

            var entity = await _livingCostService.Get(model.Id);
            if (entity is null)
                return BadRequest("No se encontro la entidad seleccionada.");

            if (!string.IsNullOrEmpty(model.Description))
                entity.Description = model.Description;

            if (model.DocumentFile != null)
            {
                int MaxContentLength = 1024 * 1024 * 50; //Max 50 MB file
                if (model.DocumentFile.Length > MaxContentLength)
                    return BadRequest("El tamaño del archivo no puede ser mayor a 50MB.");

                var extension = Path.GetExtension(model.DocumentFile.FileName).ToLower();
                var url = await _cloudStorageService.UploadFile(model.DocumentFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.LIVING_COST, 
                    extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ACADEMIC_EXCHANGE);
                entity.UrlFile = url;
            }

            await _livingCostService.Update(entity);
            return Ok(entity.UrlFile);
        }
    }
}
