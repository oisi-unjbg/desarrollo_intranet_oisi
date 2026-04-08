using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TUTORING.Areas.Admin.Models.ConfigurationViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AKDEMIC.TUTORING.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TUTORING_ADMIN)]
    [Route("admin/configuracion")]
    public class ConfigurationController : Controller
    {
        private readonly IConfigurationService _configurationService;
        public ConfigurationController(IConfigurationService configurationService)
        {
            _configurationService = configurationService;
        }
        /// <summary>
        /// Obtiene la vista inicial de configuración
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            Dictionary<string, string> values = await _configurationService.GetDataDictionary();

            ConfigurationViewModel model = new ConfigurationViewModel
            {
                QuantityTutoringSession = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Tutoring.QUANTITY_TUTORING_SESSION)),
                GreenPassPercentage = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Tutoring.GREEN_PASS_PERCENTAGE)),
                YellowPassPercentage = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Tutoring.YELLOW_PASS_PERCENTAGE)),
                QuantityCurrentAcademicYear = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Tutoring.QUANTITY_CURRENT_ACADEMIC_YEAR)),
                TutoringWelfareIntegrated = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Tutoring.TUTORING_WELFARE_INTEGRATED)),
                //YellowPassPercentage = int.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Tutoring.YELLOW_PASS_PERCENTAGE)),
                TutorTeacherWithOutAcademicCharge = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Tutoring.TUTOR_TEACHER_WITHOUT_ACADEMICCHARGE)),
                PermitCrossSchedule = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Tutoring.PERMIT_CROSS_SCHEDULE)),
            };

            var psychologySupportOfficeConfi = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Tutoring.PSYCHOLOGY_SUPPORT_OFFICE);
            if (Guid.TryParse(psychologySupportOfficeConfi, out var psychologySupportOffice))
                model.PsychologySupportOffice = psychologySupportOffice;

            return View(model);
        }

        /// <summary>
        /// Actualiza los parametros de configuración del sistema
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros de configuración del sistema</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateConfigurations(ConfigurationViewModel model)
        {
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.QUANTITY_TUTORING_SESSION, model.QuantityTutoringSession.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.GREEN_PASS_PERCENTAGE, model.GreenPassPercentage.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.YELLOW_PASS_PERCENTAGE, model.YellowPassPercentage.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.QUANTITY_CURRENT_ACADEMIC_YEAR, model.QuantityCurrentAcademicYear.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.TUTORING_WELFARE_INTEGRATED, model.TutoringWelfareIntegrated.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.TUTOR_TEACHER_WITHOUT_ACADEMICCHARGE, model.TutorTeacherWithOutAcademicCharge.ToString());
            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.PERMIT_CROSS_SCHEDULE, model.PermitCrossSchedule.ToString());

            if (model.PsychologySupportOffice.HasValue && model.PsychologySupportOffice != Guid.Empty)
            {
                await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.PSYCHOLOGY_SUPPORT_OFFICE, model.PsychologySupportOffice.ToString());
            }
            else
            {
                await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.PSYCHOLOGY_SUPPORT_OFFICE, "");
            }


            return Ok();
        }

        /// <summary>
        /// Actualiza el valor de llave de configuración
        /// </summary>
        /// <param name="key">Identificador de llave</param>
        /// <param name="value">Valor de llave</param>
        /// <returns>Actualiza el valor</returns>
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
        /// Obtiene el valor de configuracion de la llave
        /// </summary>
        /// <param name="list">Diccionar con las llaves y sus valores</param>
        /// <param name="key">Identificador de la llave</param>
        /// <returns>Retorna el valor de configuración de la llave</returns>
        private string GetConfigurationValue(Dictionary<string, string> list, string key)
        {
            return list.ContainsKey(key) ? list[key] :
                CORE.Helpers.ConstantHelpers.Configuration.Tutoring.DEFAULT_VALUES.ContainsKey(key) ?
                CORE.Helpers.ConstantHelpers.Configuration.Tutoring.DEFAULT_VALUES[key] :
                CORE.Helpers.ConstantHelpers.Configuration.General.DEFAULT_VALUES[key];
        }
    }
}
