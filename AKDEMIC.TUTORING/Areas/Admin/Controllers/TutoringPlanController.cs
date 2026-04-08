using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.TUTORING.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutoringPlanViewModels;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.CORE.Extensions;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Office2013.PowerPoint.Roaming;
using AKDEMIC.ENTITIES.Models;
using AKDEMIC.ENTITIES.Models.Tutoring;

namespace AKDEMIC.TUTORING.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TUTORING_ADMIN)]
    [Area("Admin")]
    [Route("admin/plan")]
    public class TutoringPlanController : BaseController
    {
        private readonly ITutoringPlanService _tutoringPlanService;
        private readonly ITutoringCoordinatorService _tutoringCoordinatorService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IDataTablesService _dataTablesService;
        private readonly IConfigurationService _configurationService;

        public TutoringPlanController(ITutoringPlanService tutoringPlanService,
            IOptions<CloudStorageCredentials> storageCredentials,
             ITutoringCoordinatorService tutoringCoordinatorService,
            IUserService userService,
            IDataTablesService dataTablesService,
            IConfigurationService configurationService) :base(userService)
        {
            _tutoringPlanService = tutoringPlanService;
            _storageCredentials = storageCredentials;
            _tutoringCoordinatorService = tutoringCoordinatorService;
            _dataTablesService = dataTablesService;
            _configurationService = configurationService;

        }

        /// <summary>
        /// Obtiene la vista del plan de tutoría
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            var name = "";
            Dictionary<string, string> values = await _configurationService.GetDataDictionary();

            var model = new ConfigurationViewModel
            {
                PlanTutoring = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Tutoring.TUTORING_PLAN_ADMIN)
            };

            model.ResultPlan = model.PlanTutoring == "false" ? false : true;
            if (model.ResultPlan)
                name = $"{ConstantHelpers.TUTORING_PLAN.TEMPLATE_FILE_NAME}";
            ViewBag.Name = name;
            return View(model);
        }

        /// <summary>
        /// Obtiene una lista de los planes de tutoría
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetPlans(string search = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutoringPlanService.GetPlansDatatable(sentParameters, search);
            return Ok(result);
        }

        /// <summary>
        /// Sube una plantilla de plan de tutoría
        /// </summary>
        /// <param name="file">Archivo del plan de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("subir-plantilla")]
        public async Task<IActionResult> UploadTemplate(IFormFile file)
        {
            if (file == null)
                return BadRequest("Debe subir una plantilla");

            var extension = Path.GetExtension(file.FileName);
            var allowedExtensions = new[] { ".doc", ".docx", ".pdf" };

            if (!allowedExtensions.Contains(extension.ToLower()))
            {
                return BadRequest("El archivo debe ser Word o PDF");
            }

            if (file.Length > (5 * 1024 * 1024))
            {
                return BadRequest("Excede a 5MB.");
            }


            var storage = new CloudStorageService(_storageCredentials);

            var fileUrl = await storage.UploadFile(file.OpenReadStream(),
                CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TUTORING_PLANS, Path.GetExtension(file.FileName), ConstantHelpers.FileStorage.SystemFolder.TUTORING);
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.TUTORING_PLAN_ADMIN, fileUrl);

            return Ok();
        }

        /// <summary>
        /// Descarga la plantilla del plan de tutoría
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
        /// Descarga el plan de tutoría
        /// </summary>
        /// <param name="id">Identificador del plan de tutoría</param>
        /// <returns>Retorna un archivo</returns>
        [HttpGet("descargar-plan/{id}")]
        public async Task<IActionResult> DownloadPlan(Guid id)
        {
            var tutoringPlan = await _tutoringPlanService.GetWithData(id);


            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                var storageName = tutoringPlan.Url.Split('/').Last();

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

        [HttpPost("crear")]
        public async Task<IActionResult> CreatePlan(TutorPlanViewModel viewModel)
        {
            if (viewModel.PlanFile == null)
                return BadRequest("Debe subir un plan de tutoria");

            var extension = Path.GetExtension(viewModel.PlanFile.FileName);
            var allowedExtensions = new[] { ".doc", ".docx", ".pdf" };

            if (!allowedExtensions.Contains(extension.ToLower()))
            {
                return BadRequest("El plan debe ser un pdf o word");
            }

            if (viewModel.PlanFile.Length > (5 * 1024 * 1024))
            {
                return BadRequest("Excede a 5MB.");
            }

            var storage = new CloudStorageService(_storageCredentials);
            string fileUrl = await storage.UploadFile(viewModel.PlanFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TUTORING_PLANS,
                            Path.GetExtension(viewModel.PlanFile.FileName), ConstantHelpers.FileStorage.SystemFolder.TUTORING);


            var tutoringPlanExist = await _tutoringPlanService.AnyByCareer(viewModel.CareerId);
            if (tutoringPlanExist)
                return BadRequest("Ya existe un plan asociado a esta Escuela profesional");

            var tutoringPlan = new TutoringPlan
            {
                CareerId = viewModel.CareerId,
                Url = fileUrl
            };

            await _tutoringPlanService.Insert(tutoringPlan);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> DeletePlan(Guid id)
        {
            var tutorPlan = await _tutoringPlanService.Get(id);
            if (tutorPlan == null)
                return BadRequest("Sucedio un error");

            await _tutoringPlanService.Delete(tutorPlan);

            return Ok();
        }

        /// <summary>
        /// Actualiza un valor de una variable de configuración
        /// </summary>
        /// <param name="key">Llave de la variable de configuración</param>
        /// <param name="value">Valor de la variable de configuración</param>
        private async Task UpdateConfigurationValue(string key, string value)
        {
            if (value != null)
            {
                Configuration configuration = await _configurationService.GetByKey(key);

                if (configuration != null)
                {
                    configuration.Value = value;
                }
                else
                {
                    configuration = new Configuration
                    {
                        Key = key,
                        Value = value
                    };
                    await _configurationService.Add(configuration);
                }

                await _configurationService.Update(configuration);
            }
        }
        /// <summary>
        /// Obtiene el valor de configuración de la llave especificada
        /// </summary>
        /// <param name="list">Lista de las variables de configuración y sus valores</param>
        /// <param name="key">Llave de la variable de configuración</param>
        /// <returns>Retorna el valor de la llave</returns>
        private string GetConfigurationValue(Dictionary<string, string> list, string key)
        {
            return list.ContainsKey(key) ? list[key] :
                CORE.Helpers.ConstantHelpers.Configuration.Tutoring.DEFAULT_VALUES.ContainsKey(key) ?
                CORE.Helpers.ConstantHelpers.Configuration.Tutoring.DEFAULT_VALUES[key] :

                CORE.Helpers.ConstantHelpers.Configuration.General.DEFAULT_VALUES[key];
        }
    }
}
