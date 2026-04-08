using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.ConfigurationViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/configuracion")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    public class ConfigurationController : BaseController
    {
        private readonly IConfigurationService _configurationService;
        public ConfigurationController(
            IConfigurationService configurationService
        ) : base()
        {
            _configurationService = configurationService;
        }

        /// <summary>
        /// Vista de la configuracion dentro del sistema
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Index()
        {

            var viewModel = new ConfigurationViewModel
            {
                MaxLicenseDays = 0
            };

            int maxDays = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.ScaleConfiguration.LICENSE_MAX_DAYS));
            string law30220 = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.ScaleConfiguration.LAW_30220);
            string licenseInstitutionDate = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.ScaleConfiguration.LICENSE_INSTITUTION_DATE);


            viewModel.MaxLicenseDays = maxDays;
            viewModel.Law30220 = law30220;
            viewModel.LicenseInstitutionDate = licenseInstitutionDate;
            return View(viewModel);
        }

        /// <summary>
        /// Actualiza la variables de configuracion de la vista de configuración
        /// </summary>
        /// <param name="model">Modelo de las variables de configuracion</param>
        /// <returns></returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateConfigurations(ConfigurationViewModel model)
        {
            await UpdateConfigurationValue(ConstantHelpers.Configuration.ScaleConfiguration.LICENSE_MAX_DAYS, model.MaxLicenseDays.ToString());
            await UpdateConfigurationValue(ConstantHelpers.Configuration.ScaleConfiguration.LAW_30220, model.Law30220.ToString());
            await UpdateConfigurationValue(ConstantHelpers.Configuration.ScaleConfiguration.LICENSE_INSTITUTION_DATE, model.LicenseInstitutionDate.ToString());
            return Ok();
        }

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
    }
}
