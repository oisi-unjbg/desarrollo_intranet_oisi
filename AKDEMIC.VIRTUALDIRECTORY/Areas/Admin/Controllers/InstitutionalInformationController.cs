using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.VirtualDirectory;
using AKDEMIC.SERVICE.Services.VirtualDirectory.Interfaces;
using AKDEMIC.VIRTUALDIRECTORY.Areas.Admin.Models.InstitutionalInformationViewModels;
using AKDEMIC.VIRTUALDIRECTORY.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.VIRTUALDIRECTORY.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.VIRTUAL_DIRECTORY_ADMIN)]
    [Area("Admin")]
    [Route("admin/informacion-institucional")]
    public class InstitutionalInformationController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IDataTablesService _dataTablesService;
        private readonly IInstitutionalInformationService _institutionalInformationService;

        public InstitutionalInformationController(IOptions<CloudStorageCredentials> storageCredentials,
            IDataTablesService dataTablesService,
            IInstitutionalInformationService institutionalInformationService) 
        {
            _storageCredentials = storageCredentials;
            _dataTablesService = dataTablesService;
            _institutionalInformationService = institutionalInformationService;
        }

        public IActionResult Index() => View();

        /// <summary>
        /// Retorna la lista completa de tipos de eventos/actividad/noticias publicadas
        /// </summary>
        /// <returns></returns>
        [Route("get")]
        public async Task<IActionResult> GetInformation(int? itid, Guid? areaid, string date, string search)
        {
            var parameter = _dataTablesService.GetSentParameters();

            DateTime? publishDate = null;

            if (!string.IsNullOrEmpty(date))
                publishDate = ConvertHelpers.DatepickerToDatetime(date);

            if(areaid == Guid.Empty)
                areaid = null;

            var result = await _institutionalInformationService.GetInstitutionalInformationDatatable(parameter, itid,areaid, publishDate, search);
            return Ok(result);
        }

        /// <summary>
        /// Retorna el detalle de una area y cargo registrado en el directorio virtual
        /// </summary>
        /// <param name="id">Id del directorioDependendcia.</param>
        /// <returns></returns>
        [HttpGet("detail/{id}/get")]
        public async Task<IActionResult> GetInformationDetail(Guid id)
        {
            var model = await _institutionalInformationService.Get(id);
            var result = new
            {
                id = model.Id,
                dependencyId = model.DependencyId,
                name = model.Name,
                description = model.Description,
                typeId = model.Type,
                publishDate = model.PublishDate.ToString("dd/MM/yyyy")
            };

            return Ok(result);
        }

        /// <summary>
        /// Retorna el detalle editable de una area y cargo registrado en el directorio virtual
        /// </summary>
        /// <param name="id">Id del directorioDependendcia.</param>
        /// <returns></returns>
        [HttpGet("edit/{id}/get")]
        public async Task<IActionResult> GetInformation(Guid id)
        {
            var model = await _institutionalInformationService.Get(id);
            var result = new
            {
                id = model.Id,
                dependencyId = model.DependencyId,
                name = model.Name,
                description = model.Description,
                typeId = model.Type
            };

            return Ok(result);
        }

        [HttpPost("registrar/post")]
        public async Task<IActionResult> AddInstitutionalInformation(InstitutionalInformationFieldsViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (model.InformationFile == null)
            {
                return BadRequest("Debe ingresar un archivo PDF");
            }

            var NewInstitutionalInformation = new InstitutionalInformation
            {
                Name = model.Name,
                Description = model.Description,
                DependencyId = model.DependencyId,
                PublishDate = DateTime.UtcNow,
                Type = model.TypeId,
            };

            var storage = new CloudStorageService(_storageCredentials);
            var fileUrl = await storage.UploadProductBinary(model.InformationFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_INFORMATION);

            NewInstitutionalInformation.FileUrl = fileUrl;

            await _institutionalInformationService.Insert(NewInstitutionalInformation);
            return Ok();
        }


        [HttpPost("editar/post")]
        public async Task<IActionResult> EditInstitutionalInformation(InstitutionalInformationViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var institutionalInformation = await _institutionalInformationService.Get(model.Id);

            if ( model.Fields.InformationFile != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                _ = await storage.TryDelete(institutionalInformation.FileUrl.Split('/').Last(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_INFORMATION);
                institutionalInformation.FileUrl = await storage.UploadProductBinary(model.Fields.InformationFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_INFORMATION);
            }

            institutionalInformation.DependencyId = model.Fields.DependencyId;
            institutionalInformation.Description = model.Fields.Description;
            institutionalInformation.Name = model.Fields.Name;
            institutionalInformation.Type = model.Fields.TypeId;

            await _institutionalInformationService.Update(institutionalInformation);
            return Ok();
        }


        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var institutionalInformation = await _institutionalInformationService.Get(id);
            await _institutionalInformationService.Delete(institutionalInformation);
            return Ok();
        }


        [HttpGet("descargar/{id}")]
        public async Task DownloadInformationFile(Guid id)
        {
            var intitutionalInformation = await _institutionalInformationService.Get(id);
            if (!string.IsNullOrEmpty(intitutionalInformation.FileUrl))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_INFORMATION, intitutionalInformation.FileUrl.Split('/').Last());

                    // Download file             
                    var fileName = $"{intitutionalInformation.FileUrl.Split('/').Last()}.pdf";
                    var text = $"attachment;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                    HttpContext.Response.Headers["Content-Disposition"] = text;
                    mem.Position = 0;
                    mem.CopyTo(HttpContext.Response.Body);
                }
            }
        }

    }
}
