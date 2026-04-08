// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ADMISSION.Areas.Admin.ViewModels.UploadImagesViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ADMISSION.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Admin")]
    [Route("admin/subida-de-imagenes")]
    public class UploadImagesController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IConfigurationService _configureService;
        private readonly IUserService _userService;

        public UploadImagesController(AkdemicContext context,
            IOptions<CloudStorageCredentials> storageCredentials,
            IConfigurationService configureService,
            IUserService userService) : base(storageCredentials)
        {
            _context = context;
            _storageCredentials = storageCredentials;
            _configureService = configureService;
            _userService = userService;
        }
        /// <summary>
        /// Obtiene la vista inicial de la subida de imagenes
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }


        /// <summary>
        /// Carga imagenes de la carpeta de imagenes a los estudiantes
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("cargar-imagenes")]
        public async Task<ActionResult> LoadPostulantImages()
        {
            var canResolveAction = bool.Parse(await _configureService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES));
            if (!canResolveAction)
                return BadRequest("Habilitar la opción de carpeta de imágenes en la vista de configuración");

            var path = await _configureService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES_PATH);
            if (!Directory.Exists(path))
                return BadRequest("No se encontró la ruta establecida en la configuración");

            var fileExtension = await _configureService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES_EXTENSION);

            var storage = new CloudStorageService(_storageCredentials);
            var files = Directory.GetFiles(path, $"*{fileExtension}");

            var postulants = await _context.Postulants
                .Where(x => x.ApplicationTerm.Status == ConstantHelpers.TERM_STATES.ACTIVE)
                .ToListAsync();

            var errors = new List<UploadImageError>();

            var countRows = 0;
            var countRowIndex = 1;
            foreach (var file in files)
            {
                var info = new FileInfo(file);
                var document = Path.GetFileNameWithoutExtension(info.Name);

                var documentPostulants = postulants.Where(x => x.Document == document).ToList();
                if (!documentPostulants.Any())
                {
                    errors.Add(new UploadImageError
                    {
                        FileName = info.Name,
                        Error = $"No se encontró ningún postulante con documento: {document}",
                        IndexRow = countRowIndex.ToString()
                    });
                    countRowIndex++;
                }

                var uploadFilePath = await storage.UploadFile(info.OpenRead(), ConstantHelpers.CONTAINER_NAMES.POSTULANT_PHOTOS,
                    document, Path.GetExtension(info.Name), ConstantHelpers.FileStorage.SystemFolder.ADMISSION);

                foreach (var item in documentPostulants)
                {
                    if (!string.IsNullOrEmpty(item.Picture) && item.Picture != uploadFilePath)
                        await storage.TryDelete(item.Picture, ConstantHelpers.CONTAINER_NAMES.POSTULANT_PHOTOS);

                    item.Picture = uploadFilePath;
                }
                countRows++;
            }

            await _context.SaveChangesAsync();

            var result = new UploadImageErrorTemplate();
            result.ErrorList = errors;
            result.UploadRows = countRows;
            return Ok(result);
        }

        [HttpPost("cargar-huellas")]
        public async Task<ActionResult> LoadFingerprintImages()
        {
            var canResolveAction = bool.Parse(await _configureService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES));
            if (!canResolveAction)
                return BadRequest("Habilitar la opción de carpeta de imágenes en la vista de configuración");

            var path = await _configureService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_FINGERPRINT_IMAGES_PATH);
            if (!Directory.Exists(path))
                return BadRequest("No se encontró la ruta establecida en la configuración");

            var fileExtension = await _configureService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_FINGERPRINT_IMAGES_EXTENSION);

            var storage = new CloudStorageService(_storageCredentials);
            var files = Directory.GetFiles(path, $"*{fileExtension}");

            var postulants = await _context.Postulants
                .Where(x => x.ApplicationTerm.Status == ConstantHelpers.TERM_STATES.ACTIVE)
                .ToListAsync();

            var errors = new List<UploadImageError>();

            var countRows = 0;
            var countRowIndex = 1;
            foreach (var file in files)
            {
                var info = new FileInfo(file);
                var document = Path.GetFileNameWithoutExtension(info.Name);

                var documentPostulants = postulants.Where(x => x.Document == document).ToList();
                if (!documentPostulants.Any())
                {
                    errors.Add(new UploadImageError
                    {
                        FileName = info.Name,
                        Error = $"No se encontró ningún postulante con documento: {document}",
                        IndexRow = countRowIndex.ToString()
                    });
                    countRowIndex++;
                }

                var uploadFilePath = await storage.UploadFile(info.OpenRead(), ConstantHelpers.CONTAINER_NAMES.POSTULANT_FINGERPRINTS,
                    document, Path.GetExtension(info.Name), ConstantHelpers.FileStorage.SystemFolder.ADMISSION);

                foreach (var item in documentPostulants)
                {
                    if (!string.IsNullOrEmpty(item.FingerprintPicture))
                        await storage.TryDelete(item.FingerprintPicture, ConstantHelpers.CONTAINER_NAMES.POSTULANT_FINGERPRINTS);

                    item.FingerprintPicture = uploadFilePath;
                }
                countRows++;
            }

            await _context.SaveChangesAsync();

            var result = new UploadImageErrorTemplate();
            result.ErrorList = errors;
            result.UploadRows = countRows;
            return Ok(result);
        }
    }
}
