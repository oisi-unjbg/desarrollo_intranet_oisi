using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutoringPlanViewModels;
using AKDEMIC.TUTORING.Areas.Coordinator.ViewModels.TutoringPlanViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TUTORING.Areas.Coordinator.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TUTORING_COORDINATOR + "," + ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN)]
    [Area("Coordinator")]
    [Route("coordinador/plan")]
    public class TutoringPlanController : BaseController
    {
        private readonly ITutoringPlanService _tutoringPlanService;
        private readonly ITutoringPlanHistoryService _tutoringPlanHistoryService;
        private readonly ITutoringCoordinatorService _tutoringCoordinatorService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IConfigurationService _configurationService;

        public TutoringPlanController(ITutoringPlanService tutoringPlanService,
            ITutoringCoordinatorService tutoringCoordinatorService,
            ITutoringPlanHistoryService tutoringPlanHistoryService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IUserService userService,
            IConfigurationService configurationService)
            : base(userService)
        {
            _tutoringPlanService = tutoringPlanService;
            _tutoringPlanHistoryService = tutoringPlanHistoryService;
            _tutoringCoordinatorService = tutoringCoordinatorService;
            _storageCredentials = storageCredentials;
            _configurationService = configurationService;
        }

        /// <summary>
        /// Obtiene la vista inicial del plan de la escuela del coordinador de tutoría
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentUserAsync();
            var tutoringCoordinator = await _tutoringCoordinatorService.Get(user.Id);

            var tutoringPlan = await _tutoringPlanService.GetByCareerId(tutoringCoordinator.CareerId);

            var result = new PlanViewModel();
            var name = "";
            var nameCareer = "";
            var model = new TutoringPlanViewModel();
            if (Directory.Exists("wwwroot/files/"))
            {
                var files = Directory.GetFiles($"wwwroot/files/", $"{ConstantHelpers.TUTORING_PLAN.TEMPLATE_FILE_NAME}.*");
                result.ResultPlan = files?.Any() ?? false;
                if (result.ResultPlan)
                    name = $"{ConstantHelpers.TUTORING_PLAN.TEMPLATE_FILE_NAME}";
            }

            if(tutoringPlan != null)
            {
                result.ResultCareer = !string.IsNullOrEmpty(tutoringPlan?.Url);
                if (result.ResultCareer)
                    nameCareer = $"{ConstantHelpers.TUTORING_PLAN.TEMPLATE_FILE_NAME_CAREER}";
            }


            ViewBag.Name = name;
            ViewBag.nameCareer = nameCareer;
            return View(result);
        }

        /// <summary>
        /// Descarga la plantilla inicial del plan de la escuela profesional del coordinador logeado
        /// </summary>
        /// <returns>Retorna un archivo</returns>
        [HttpGet("descargar-plantilla")]
        public async Task<IActionResult> DownloadTemplate()
        {
            Dictionary<string, string> values = await _configurationService.GetDataDictionary();
            var file = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Tutoring.TUTORING_PLAN_ADMIN);
            //var file = Directory.GetFiles($"wwwroot/files/", $"{ConstantHelpers.TUTORING_PLAN.TEMPLATE_FILE_NAME}.*")?[0];

            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                var storageName = file.Split('/').Last();

                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TUTORING_PLANS, file);

                // Download file
                var fileName = $"{ConstantHelpers.TUTORING_PLAN.TEMPLATE_FILE_NAME} {Path.GetExtension(file)}";

                var text = $"attachment;filename=\"{fileName}\"";

                HttpContext.Response.Headers["Content-Disposition"] = text;
                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                mem.Position = 0;
                return File(mem.ToArray(), "application/octet-stream", fileName);
            }
        }

        /// <summary>
        /// Sube un plan de tutoría
        /// </summary>
        /// <param name="formFile">Archivo que contiene el plan de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("subir-plan/post")]
        public async Task<IActionResult> UploadPlan(IFormFile formFile)
        {

            var extension = Path.GetExtension(formFile.FileName);
            var allowedExtensions = new[] { ".doc", ".docx", ".pdf" };

            if (formFile == null)
                return BadRequest("Debe subir un archivo");

            if (formFile.Length > (5 * 1024 * 1024))
                return BadRequest("Excede a 5MB.");

            if (!allowedExtensions.Contains(extension.ToLower()))
                return BadRequest("El archivo debe ser un documento Word o PDF");

            var user = await GetCurrentUserAsync();
            var tutoringCoordinator = await _tutoringCoordinatorService.Get(user.Id);
            var tutoringPlan = await _tutoringPlanService.GetByCareerId(tutoringCoordinator.CareerId);

            var storage = new CloudStorageService(_storageCredentials);
            var fileUrl = await storage.UploadFile(formFile.OpenReadStream(),
                 CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TUTORING_PLANS, Path.GetExtension(formFile.FileName), ConstantHelpers.FileStorage.SystemFolder.TUTORING);


            if (tutoringPlan == null)
            {
                tutoringPlan = new TutoringPlan
                {
                    CareerId = tutoringCoordinator.CareerId,
                    TutoringCoordinatorId = user.Id,
                    Url = fileUrl
                };
                await _tutoringPlanService.AddAsync(tutoringPlan);

                var tutoringPlanHistory = new TutoringPlanHistory
                {
                    TutoringPlanId = tutoringPlan.Id,
                    Url = fileUrl
                };

                await _tutoringPlanHistoryService.AddAsync(tutoringPlanHistory);

                await _tutoringPlanService.SaveChangesAsync();
            }
            else
            {

                var tutoringPlanHistory = new TutoringPlanHistory
                {
                    TutoringPlanId = tutoringPlan.Id,
                    Url = tutoringPlan.Url
                };

                await _tutoringPlanHistoryService.AddAsync(tutoringPlanHistory);

                tutoringPlan.Url = fileUrl;
                await _tutoringPlanService.SaveChangesAsync();
            }

            return Ok();
        }

        /// <summary>
        /// Descarga el plan de la escuela profesional del coordinador logeado
        /// </summary>
        /// <returns>Retorna un archivo</returns>
        [HttpGet("descargar-plan")]
        public async Task<IActionResult> DownloadPlan()
        {
            var user = await GetCurrentUserAsync();
            var tutoringCoordinator = await _tutoringCoordinatorService.Get(user.Id);
            var tutoringPlan = await _tutoringPlanService.GetByCareerId(tutoringCoordinator.CareerId);
            if (tutoringPlan == null || string.IsNullOrEmpty(tutoringPlan.Url))
                return BadRequest("No se encontró el plan de tutorías de la escuela.");

            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                

                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TUTORING_PLANS, tutoringPlan.Url);

                // Download file
                var fileName = $"Plan de Tutorias - {tutoringPlan.Career.Name.RemoveAccents().RemoveDiacritics()} {Path.GetExtension(tutoringPlan.Url)}";

                var text = $"attachment;filename=\"{fileName}\"";

                HttpContext.Response.Headers["Content-Disposition"] = text;
                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                mem.Position = 0;
                return File(mem.ToArray(), "application/octet-stream", fileName);
            }
        }

        /// <summary>
        /// Función privada que obtiene el valor de configuración de la llave especificada
        /// </summary>
        /// <param name="list">Lista de los valores de configuración</param>
        /// <param name="key">Llave de la configuración</param>
        /// <returns>Retorna el valor de la configuración</returns>
        private string GetConfigurationValue(Dictionary<string, string> list, string key)
        {
            return list.ContainsKey(key) ? list[key] :
                CORE.Helpers.ConstantHelpers.Configuration.Tutoring.DEFAULT_VALUES.ContainsKey(key) ?
                CORE.Helpers.ConstantHelpers.Configuration.Tutoring.DEFAULT_VALUES[key] :

                CORE.Helpers.ConstantHelpers.Configuration.General.DEFAULT_VALUES[key];
        }
    }
}
