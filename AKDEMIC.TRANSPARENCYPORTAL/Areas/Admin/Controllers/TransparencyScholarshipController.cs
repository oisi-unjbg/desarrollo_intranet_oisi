using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Portal;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.TransparencyScholarshipViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Route("admin/becas-otorgadas")]
    [Area("Admin")]
    public class TransparencyScholarshipController : BaseController
    {
        private readonly ITransparencyScholarshipService _transparencyScholarshipService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IConfigurationService _configurationService;

        public TransparencyScholarshipController(
            ITransparencyScholarshipService transparencyScholarshipService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IDataTablesService dataTablesService,
            IConfigurationService configurationService
            ) : base(storageCredentials)
        {
            _transparencyScholarshipService = transparencyScholarshipService;
            _dataTablesService = dataTablesService;
            _configurationService = configurationService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(string searchvalue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _transparencyScholarshipService.GetScholarshipDatatable(parameters, searchvalue);
            return Ok(result);
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var entity = await _transparencyScholarshipService.Get(id);
            var result = new
            {
                entity.Id,
                entity.IsFile,
                entity.Title,
                entity.Url
            };

            return Ok(result);
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(TransparencyScholarshipViewModel model)
        {
            var entity = await _transparencyScholarshipService.Get(model.Id.Value);
            var storage = new CloudStorageService(_storageCredentials);

            if (model.IsFile)
            {
                if (model.File != null)
                {
                    string extension = Path.GetExtension(model.File.FileName);

                    var fileUrl = await storage.UploadFile(model.File.OpenReadStream(),
                        CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_SCHOLARSHIP,
                        extension,
                        CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);

                    if (entity.IsFile)
                        await storage.TryDelete(entity.Url, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_SCHOLARSHIP);

                    entity.Url = fileUrl;
                }
            }
            else
            {
                if (entity.IsFile)
                    await storage.TryDelete(entity.Url, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_SCHOLARSHIP);

                entity.Url = model.Url;
            }

            entity.IsFile = model.IsFile;
            entity.Title = model.Title;

            await _transparencyScholarshipService.Update(entity);

            return Ok();
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(TransparencyScholarshipViewModel model)
        {
            var entity = new TransparencyScholarship
            {
                IsFile = model.IsFile,
                Title = model.Title
            };

            if (model.IsFile)
            {
                if (model.File is null)
                    return BadRequest("Es necesario ingresar el archivo.");

                string extension = Path.GetExtension(model.File.FileName);
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadFile(model.File.OpenReadStream(), 
                        CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_SCHOLARSHIP,
                        extension,
                        CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);

                entity.Url = fileUrl;
            }
            else
            {
                entity.Url = model.Url;
            }

            await _transparencyScholarshipService.Insert(entity);
            return Ok();
        }


        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _transparencyScholarshipService.Get(id);
            var storage = new CloudStorageService(_storageCredentials);
            if (entity.IsFile)
                await storage.TryDelete(entity.Url, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_SCHOLARSHIP);

            await _transparencyScholarshipService.Delete(entity);
            return Ok();
        }

        [HttpGet("get-detalles")]
        public async Task<IActionResult> GetTitle()
        {
            var title = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TransparencyPortalManagement.SCHOLARSHIP_FOOTER);
            return Ok(title);
        }

        [HttpGet("editar-detalles")]
        public async Task<IActionResult> EditTitle(string footer)
        {
            var confi = await _configurationService.GetByKey(ConstantHelpers.Configuration.TransparencyPortalManagement.SCHOLARSHIP_FOOTER);
            if (confi is null)
            {
                confi = new ENTITIES.Models.Configuration
                {
                    Key = ConstantHelpers.Configuration.TransparencyPortalManagement.SCHOLARSHIP_FOOTER,
                    Value = footer
                };

                await _configurationService.Insert(confi);
            }
            else
            {
                confi.Value = footer;
                await _configurationService.Update(confi);
            }

            return Ok();
        }
    }
}
