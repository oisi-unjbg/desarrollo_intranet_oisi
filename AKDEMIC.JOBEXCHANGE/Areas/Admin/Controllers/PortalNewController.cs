// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.PortalNewViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
    [Area("Admin")]
    [Route("admin/noticias")]
    public class PortalNewController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IPortalNewService _portalNewService;

        public PortalNewController(
            IDataTablesService dataTablesService,
            IPortalNewService portalNewService,
            ICloudStorageService cloudStorageService
        ) : base(cloudStorageService)
        {
            _dataTablesService = dataTablesService;
            _portalNewService = portalNewService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetPortalNewsDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _portalNewService.GetPortalNewsDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        [HttpGet("agregar")]
        public IActionResult AddPortalNew()
        {
            var model = new PortalNewViewModel();
            return View(model);
        }

        [HttpPost("crear/post")]
        public async Task<IActionResult> CreatePortalNew(PortalNewViewModel viewModel)
        {
            if (viewModel.Picture == null)
            {
                return BadRequest("Debe subir una imagen para la noticia");
            }

            if (viewModel.Picture.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.IMAGE.GENERIC)
            {
                return BadRequest($"El tamaño de la imagen '{viewModel.Picture.FileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.IMAGE.GENERIC / 1024 / 1024}MB");
            }

            var portalNew = new PortalNew
            {
                Title = viewModel.Title,
                Description = viewModel.Description,
                System = ConstantHelpers.Solution.JobExchange
            };

            try
            {
                var publishDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.PublishDate);
                string extension = Path.GetExtension(viewModel.Picture.FileName);
                var picturePath = await _cloudStorageService.UploadFile(viewModel.Picture.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.GENERAL_PORTAL_NEWS,
                    extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);

                portalNew.PublishDate = publishDate;
                portalNew.Picture = picturePath;
            }
            catch (Exception e)
            {
                return BadRequest("Sucedio un error");
            }

            await _portalNewService.Insert(portalNew);

            return Ok();
        }

        [HttpGet("editar/{id}")]
        public async Task<IActionResult> EditPortalNew(Guid id)
        {
            var portalNew = await _portalNewService.Get(id);
            if (portalNew == null)
            {
                return NotFound();
            }

            var viewModel = new PortalNewViewModel
            {
                Id = portalNew.Id,
                Title = portalNew.Title,
                Description = portalNew.Description,
                PictureUrl = portalNew.Picture,
                PublishDate = portalNew.PublishDate.ToLocalDateFormat()
            };

            return View(viewModel);
        }

        [AllowAnonymous]
        [HttpGet("obtener/{id}")]
        public async Task<IActionResult> _PortalNewModal(Guid id)
        {
            var portalNew = await _portalNewService.Get(id);
            var result = new PortalNewViewModel
            {
                Title = portalNew.Title,
                Description = portalNew.Description,
                PublishDate = portalNew.PublishDate.ToLocalDateFormat(),
                PictureUrl = portalNew.Picture
            };
            return View(result);
        }

        [HttpPost("editar/post")]
        public async Task<IActionResult> SavePortalNew(PortalNewViewModel viewModel)
        {
            var portalNew = await _portalNewService.Get(viewModel.Id);

            if (portalNew == null)
                return BadRequest("Sucedio un error");

            if (viewModel.Picture != null)
            {
                if (viewModel.Picture.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.IMAGE.GENERIC)
                {
                    return BadRequest($"El tamaño de la imagen '{viewModel.Picture.FileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.IMAGE.GENERIC / 1024 / 1024}MB");
                }

                string extension = Path.GetExtension(viewModel.Picture.FileName);
                var picturePath = await _cloudStorageService.UploadFile(viewModel.Picture.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.GENERAL_PORTAL_NEWS,
                    extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);

                portalNew.Picture = picturePath;
            }

            var publishDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.PublishDate);

            portalNew.Title = viewModel.Title;
            portalNew.Description = viewModel.Description;
            portalNew.PublishDate = publishDate;
            portalNew.System = ConstantHelpers.Solution.JobExchange;

            await _portalNewService.Update(portalNew);

            return Ok();
        }

        [HttpPost("eliminar/post")]
        public async Task<IActionResult> DeletePortalNew(Guid id)
        {
            var portalNew = await _portalNewService.Get(id);

            if (portalNew == null)
                return BadRequest();

            await _portalNewService.Delete(portalNew);

            return Ok();
        }
    }
}
