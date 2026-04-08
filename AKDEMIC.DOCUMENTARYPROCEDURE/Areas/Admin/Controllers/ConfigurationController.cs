using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.ConfigurationViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/configuracion")]
    public class ConfigurationController : BaseController
    {
        private readonly IConfigurationService _configurationService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public ConfigurationController(
            IConfigurationService configurationService,
            IOptions<CloudStorageCredentials> storageCredentials
            )
        {
            _storageCredentials = storageCredentials;
            _configurationService = configurationService;
        }

        /// <summary>
        /// Vista principal donde se cargan las variables de configuracion del sistema
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            var values = await _configurationService.GetDataDictionary();
            var paymentConfiguration = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.PAYMENT_CONFIGURATION));
            var derivationTypeConfiguration = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DERIVATION_CONFIGURATION));
            var durationInternalProcedure = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DURATION_INTERNAL_PROCEDURE));

            var startTime = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DOCUMENT_RECEPTION_START_TIME);
            var endTime = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DOCUMENT_RECEPTION_END_TIME);

            var emailUserName = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.EMAIL_USERNAME);
            var emailPassword = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.EMAIL_PASSWORD);
            var smtpDomain = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.EMAIL_SMTP_DOMAIN);
            var smtpPort = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.EMAIL_SMTP_PORT));

            var externalUserRegisterMessage = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.EXTERNAL_USER_REGISTER_MESSAGE);
            var externalUserTermsAndConditions = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.EXTERNAL_USER_TERMS_AND_CONDITIONS);

            var enableTupa = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.ENABLE_TUPA));
            var tupaReadonly = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.TUPA_READONLY));

            var procedurePaymentType = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.PROCEDURE_PAYMENT_TYPE);
            var procedurePreviousPaymentType = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.PROCEDURE_PREVIOUS_PAYMENT_TYPE);

            var loginBackgroundImagePath = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.LOGIN_BACKGROUND_IMAGE);

            var procedureMaxFileSizeMB = decimal.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.PROCEDURE_MAX_FILE_SIZE_MB));

            var model = new ConfigurationViewModel
            {
                DerivationType = derivationTypeConfiguration,
                HasPayment = paymentConfiguration,
                DurationInternalProcedure = durationInternalProcedure,
                DocumentReceptionStartTime = startTime,
                DocumentReceptionEndTime = endTime,

                EmailUserName = emailUserName,
                EmailPassword = emailPassword,
                EmailSmtpDomain = smtpDomain,
                EmailSmtpPort = smtpPort,

                ExternalUserRegisterMessage = externalUserRegisterMessage,
                ExternalUserTermsAndConditions = externalUserTermsAndConditions,

                EnabledTupa = enableTupa,
                Tupa_Readonly = tupaReadonly,

                DocumentaryProcedureLoginBackgroundImagePath = loginBackgroundImagePath,

                ProcedureMaxFileSizeMB = procedureMaxFileSizeMB
            };

            if (!string.IsNullOrEmpty(procedurePaymentType))
            {
                var tryParseByteProcedurePaymentType = byte.TryParse(procedurePaymentType, out var byteProcedurePaymentType);

                if (tryParseByteProcedurePaymentType)
                    model.ProcedurePaymentType = byteProcedurePaymentType;
            }

            if (!string.IsNullOrEmpty(procedurePreviousPaymentType))
            {
                var tryParseProcedurePreviousPaymentType = byte.TryParse(procedurePreviousPaymentType, out var byteProcedurePreviousPaymentType);

                if (tryParseProcedurePreviousPaymentType)
                    model.ProcedurePreviousPaymentType = byteProcedurePreviousPaymentType;
            }

            return View(model);
        }

        /// <summary>
        /// Actualiza las variables de configuracion
        /// </summary>
        /// <param name="model">Objeto que contiene las variables de configuracion actualizadas</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no actualizar las variables de configuracion.</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateConfigurations(ConfigurationViewModel model)
        {
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DERIVATION_CONFIGURATION, model.DerivationType.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.PAYMENT_CONFIGURATION, model.HasPayment.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DURATION_INTERNAL_PROCEDURE, model.DurationInternalProcedure.ToString());

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DOCUMENT_RECEPTION_START_TIME, model.DocumentReceptionStartTime);
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DOCUMENT_RECEPTION_END_TIME, model.DocumentReceptionEndTime);

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.EMAIL_USERNAME, model.EmailUserName);
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.EMAIL_PASSWORD, model.EmailPassword);
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.EMAIL_SMTP_DOMAIN, model.EmailSmtpDomain);
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.EMAIL_SMTP_PORT, model.EmailSmtpPort.ToString());

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.EXTERNAL_USER_REGISTER_MESSAGE, model.ExternalUserRegisterMessage);
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.EXTERNAL_USER_TERMS_AND_CONDITIONS, model.ExternalUserTermsAndConditions);

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.PROCEDURE_PAYMENT_TYPE, model.ProcedurePaymentType.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.PROCEDURE_PREVIOUS_PAYMENT_TYPE, model.ProcedurePreviousPaymentType.ToString());

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.PROCEDURE_MAX_FILE_SIZE_MB, model.ProcedureMaxFileSizeMB.ToString());

            if (model.DocumentaryProcedureLoginBackgroundImage != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                var imagePath = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.LOGIN_BACKGROUND_IMAGE);

                if (!string.IsNullOrEmpty(imagePath))
                    await storage.TryDelete(imagePath, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION);

                var fileUrl = await storage.UploadFile(model.DocumentaryProcedureLoginBackgroundImage.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION,
                    Path.GetExtension(model.DocumentaryProcedureLoginBackgroundImage.FileName));

                await _configurationService.UpdateConfigurationValue(ConstantHelpers.Configuration.DocumentaryProcedureManagement.LOGIN_BACKGROUND_IMAGE, fileUrl);
            }


            return Ok();
        }

        /// <summary>
        /// Método para obtener el valor de la configuración
        /// </summary>
        /// <param name="list">Diccionario de variables de configuración</param>
        /// <param name="key">Identificador de la configuración</param>
        /// <returns>Retorna una cadena de texto </returns>
        private string GetConfigurationValue(Dictionary<string, string> list, string key)
        {
            return list.ContainsKey(key) ? list[key] :

                CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DEFAULT_VALUES.ContainsKey(key) ?
                CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DEFAULT_VALUES[key] :

                CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DEFAULT_VALUES[key];
        }
    }
}
