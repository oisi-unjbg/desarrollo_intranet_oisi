using AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.Gallery;
using AKDEMIC.ACADEMICEXCHANGE.Controllers;
using AKDEMIC.ACADEMICEXCHANGE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.AcademicExchange;
using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin/galeria")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_EXCHANGE_ADMIN)]
    public class GalleryController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IDataTablesService _dataTablesService;
        private readonly IGalleryService _galleryService;

        public GalleryController(
            IOptions<CloudStorageCredentials> storageCredentials,
            IDataTablesService dataTablesService,
            IGalleryService galleryService
            )
        {
            _storageCredentials = storageCredentials;
            _dataTablesService = dataTablesService;
            _galleryService = galleryService;
        }

        [HttpGet("{id}")]
        public IActionResult Index(Guid id, bool editing = false)
        {
            ViewBag.PublicationId = id;
            ViewBag.Editing = editing;
            return View();
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> Get(Guid id, int? page, string search)
        {
            if (page == null)
                page = 0;

            Thread.CurrentThread.CurrentCulture = new CultureInfo("es-ES");

            ViewBag.Page = page;

            var result = await _galleryService.GetAllServerSideByScholarshipId(page.Value, id, search);
            ViewBag.Total = result.TotalRecords;
            var images = result.Gallery
                .Select(x => new ItemGalleryViewModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    Url = x.ImageUrl,
                    ScholarshipId = x.ScholarshipId
                }).ToList();

            return PartialView("_Gallery", images);
        }

        [HttpGet("registrar/{id}")]
        public IActionResult Add(Guid id)
        {
            //id ---> publication id
            ViewDataAddAction();
            return View("AddEdit", new GalleryViewModel { ScholarshipId = id });
        }

        [HttpPost("registrar/{id}")]
        public async Task<IActionResult> Add(Guid id, GalleryViewModel model)
        {
            ViewDataAddAction();

            if (!ModelState.IsValid)
            {
                return View("AddEdit", model);
            }
            if (string.IsNullOrEmpty(model.VideoUrl) && model.File == null)
            {
                ModelState.AddModelError("GalleryViewModel.VideoUrl", "Imágen o url de Video Requerido");
                return View("AddEdit", model);
            }

            var newItem = new Gallery
            {
                ScholarshipId = id,
                Name = model.Name,
            };

            bool isAnotherWithThisName = await _galleryService.ExistName(model.Name);
            if (isAnotherWithThisName)
            {
                ModelState.AddModelError("GalleryViewModel.Name", "Ya existe un elemento en la galería con este nombre");
                return View("AddEdit", model);
            }

            if (!string.IsNullOrEmpty(model.VideoUrl))
                newItem.ImageUrl = model.VideoUrl;

            //image
            if (model.File != null)
            {
                int MaxContentLength = 1024 * 1024 * 100; //Max 100 MB file
                if (model.File.Length > MaxContentLength)
                {
                    ModelState.AddModelError("PublicationViewModel.ImageUrl", "El archivo excede los 100 MB");
                    return View("AddEdit", model);
                }
                var storage = new CloudStorageService(_storageCredentials);
                var extension = Path.GetExtension(model.File.FileName).ToLower();
                var fileUrl = await storage.UploadFile(model.File.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.SCHOLARSHIP_GALLERY,
                    extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ACADEMIC_EXCHANGE);
                newItem.ImageUrl = fileUrl;
            }

            await _galleryService.Insert(newItem);

            SuccessToastMessage();
            return RedirectToAction("Index", new { id = id });
        }

        [HttpPost("eliminar/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _galleryService.DeleteById(id);
            return Ok();
        }

        #region PRIVATE
        private void ViewDataAddAction()
        {
            ViewData["Action"] = ConstantHelpers.Actions.Add;
            ViewData["FormAction"] = nameof(ConstantHelpers.Actions.Add);
        }

        #endregion
    }
}