using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ConfigurationViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DocumentFormat.OpenXml.VariantTypes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.WindowsAzure.Storage.Auth;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
    [Area("Admin")]
    [Route("admin/configuracion")]
    public class ConfigurationController : BaseController
    {
        private readonly IConfigurationService _configurationService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public ConfigurationController(
            IOptions<CloudStorageCredentials> storageCredentials,
            IConfigurationService configurationService
        )
        {
            _storageCredentials = storageCredentials;
            _configurationService = configurationService;
        }

        /// <summary>
        /// Obtiene la vista inicial de la configuración del sistema
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            var values = await _configurationService.GetDataDictionary();
            var minimumCycle = int.Parse(GetConfigurationValue(values, ConstantHelpers.Configuration.JobExchangeManagement.MINIMUM_CYCLE));
            var graduatedSurveyEnabled = bool.Parse(GetConfigurationValue(values, ConstantHelpers.Configuration.JobExchangeManagement.GRADUATEDSURVEYENABLED));
            var unitLogo = GetConfigurationValue(values, ConstantHelpers.Configuration.JobExchangeManagement.UNIT_LOGO);

            var model = new ConfigurationViewModel()
            {
                MinimumCycle = minimumCycle,
                GraduatedSurveyEnabled = graduatedSurveyEnabled,
                UnitLogoPath = unitLogo,
            };
            return View(model);
        }
        /// <summary>
        /// Actualiza la configuracion de bolsa
        /// </summary>
        /// <param name="model">Modelo de la configuracion a actualizar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateConfigurations(ConfigurationViewModel model)
        {
            await _configurationService.UpdateConfigurationValue(ConstantHelpers.Configuration.JobExchangeManagement.MINIMUM_CYCLE, model.MinimumCycle.ToString());
            await _configurationService.UpdateConfigurationValue(ConstantHelpers.Configuration.JobExchangeManagement.GRADUATEDSURVEYENABLED, model.GraduatedSurveyEnabled.ToString());

            var storage = new CloudStorageService(_storageCredentials);

            if (model.UnitLogoImage != null)
            {
                var fileUrl = await storage.UploadFile(model.UnitLogoImage.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION,
                Path.GetExtension(model.UnitLogoImage.FileName));
                await _configurationService.UpdateConfigurationValue(ConstantHelpers.Configuration.JobExchangeManagement.UNIT_LOGO, fileUrl);
            }

            return Ok();
        }

        /// <summary>
        /// Obtiene el valor de la llave indicada dentro de la lista
        /// </summary>
        /// <param name="list">Diccionario de valores</param>
        /// <param name="key">Identificador de la llave que se busca</param>
        /// <returns></returns>
        private string GetConfigurationValue(Dictionary<string, string> list, string key)
        {
            return list.ContainsKey(key) ? list[key] :

                ConstantHelpers.Configuration.JobExchangeManagement.DEFAULT_VALUES.ContainsKey(key) ?
                ConstantHelpers.Configuration.JobExchangeManagement.DEFAULT_VALUES[key] : "";
        }

    }
}
