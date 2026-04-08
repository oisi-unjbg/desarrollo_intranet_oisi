using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.ConfigurationViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.INCOMES + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN)]
    [Route("admin/configuracion")]
    public class ConfigurationController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IConfigurationService _configurationService;
        public ConfigurationController(
            IConfigurationService configurationService,
            IOptions<CloudStorageCredentials> storageCredentials) : base()
        {
            _configurationService = configurationService;
            _storageCredentials = storageCredentials;
        }
        /// <summary>
        /// Retorna la vista de configuración de variables del sistema
        /// </summary>
        /// <returns>Vista de configuración</returns>
        public async Task<IActionResult> Index()
        {
            var integrated = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.INTEGRATED_SYSTEM);
            var entityCode = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.ENTITY_CODE);
            var partialPayment = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.PARTIAL_PAYMENT);
            var multiplePayments = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.MULTIPLE_PAYMENTS);
            var conceptToDocumentaryProcedure = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.ASSOCIATE_PROCEDURE_CONCEPT);
            var canEditTicket = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.CAN_EDIT_TICKET);
            var saleDocumentType = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.INTERNAL_SALE_DOCUMENT_TYPE));
            var includeSignature = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.INCLUDE_SIGNATURE_IN_DOCOUMENTS));
            var signatureFile = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.SIGNATURE_FILE);
            var validatePayments = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.VALIDATE_ONLY_ACTIVE_TERM_PAYMENTS));
            var dummieConcept = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.BANK_FILE_DUMMIE_CONCEPT);

            var loginBackgroundImagePath = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.EconomicManagement.ECO_LOGIN_BACKGROUND_IMAGE);
            var internalTicketTitle = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.EconomicManagement.INTERNAL_TICKET_TITLE);

            var ticketHeader = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.EconomicManagement.TICKET_HEADER);
            var ticketFontSize = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.EconomicManagement.TICKET_FONT_SIZE));

            var allowDependencySelection = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.EconomicManagement.ALLOW_DEPENDENCY_SELECTION_ON_SALE));

            var model = new ConfigurationViewModel
            {
                HasPartialPayment = bool.Parse(partialPayment),
                MultiplePayments = bool.Parse(multiplePayments),
                EntityCode = entityCode,
                ConceptToDocumentaryProcedure = bool.Parse(conceptToDocumentaryProcedure),
                CanEditTicket = bool.Parse(canEditTicket),
                InterSaleDocumentType = saleDocumentType,
                IncludeSignature = includeSignature,
                SignatureCurrentFile = signatureFile,
                ValidatePayments = validatePayments,
                BankFileDummieConcept = dummieConcept,

                EconomicManagementLoginBackgroundImagePath = loginBackgroundImagePath,
                TicketHeader = ticketHeader,
                TicketFontSize = ticketFontSize,

                InternalTicketTitle = internalTicketTitle,
                AllowDependencySelection = allowDependencySelection
            };

            ViewData["Integrated"] = bool.Parse(integrated);

            return View(model);
        }
        /// <summary>
        /// Retorna la vista de pagos en línea indicando si se permiten los pagos
        /// </summary>
        /// <returns>Vista de pagos en línea</returns>
        [HttpGet("pagos-en-linea")]
        public async Task<IActionResult> OnlinePayment()
        {

            var onlinePayment = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.ONLINE_PAYMENT);


            var model = new OnlinePaymentConfigurationViewModel
            {
                AllowOnlinePayment = bool.Parse(onlinePayment),
            };

            return View(model);
        }
        /// <summary>
        /// Método para actualizar la configuración de pagos en línea del sistema
        /// </summary>
        /// <param name="model">Modelo con los datos de configuración</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("pagos-en-linea/actualizar")]
        public async Task<IActionResult> UpdateOnlinePaymentConfiguration(OnlinePaymentConfigurationViewModel model)
        {
            await UpdateConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.ONLINE_PAYMENT, model.AllowOnlinePayment.ToString());
            return Ok();
        }
        /// <summary>
        /// Método para actualizar la configuración del sistema
        /// </summary>
        /// <param name="model">Modelo con la configuración actualizada</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateConfigurations(ConfigurationViewModel model)
        {
            await UpdateConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.PARTIAL_PAYMENT, model.HasPartialPayment.ToString());
            await UpdateConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.MULTIPLE_PAYMENTS, model.MultiplePayments.ToString());
            await UpdateConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.ENTITY_CODE, model.EntityCode);
            await UpdateConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.ASSOCIATE_PROCEDURE_CONCEPT, model.ConceptToDocumentaryProcedure.ToString());
            await UpdateConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.CAN_EDIT_TICKET, model.CanEditTicket.ToString());
            await UpdateConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.INTERNAL_SALE_DOCUMENT_TYPE, model.InterSaleDocumentType.ToString());
            await UpdateConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.INCLUDE_SIGNATURE_IN_DOCOUMENTS, model.IncludeSignature.ToString());
            await UpdateConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.VALIDATE_ONLY_ACTIVE_TERM_PAYMENTS, model.ValidatePayments.ToString());
            await UpdateConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.BANK_FILE_DUMMIE_CONCEPT, model.BankFileDummieConcept);
            await UpdateConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.TICKET_HEADER, model.TicketHeader);
            await UpdateConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.TICKET_FONT_SIZE, model.TicketFontSize.ToString());
            await UpdateConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.INTERNAL_TICKET_TITLE, model.InternalTicketTitle);

            if (model.EconomicManagementLoginBackgroundImage != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                var imagePath = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.ECO_LOGIN_BACKGROUND_IMAGE);

                if (!string.IsNullOrEmpty(imagePath))
                    await storage.TryDelete(imagePath, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION);

                var fileUrl = await storage.UploadFile(model.EconomicManagementLoginBackgroundImage.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION,
                    Path.GetExtension(model.EconomicManagementLoginBackgroundImage.FileName));

                await _configurationService.UpdateConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.ECO_LOGIN_BACKGROUND_IMAGE, fileUrl);
            }


            var signatureFile = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.SIGNATURE_FILE);

            if (model.IncludeSignature && model.SignatureFile != null)
            {
                var storage = new CloudStorageService(_storageCredentials);

                if (!string.IsNullOrEmpty(signatureFile))
                    await storage.TryDelete(signatureFile, ConstantHelpers.CONTAINER_NAMES.TREASURY_DOCUMENTS);

                var path = await storage.UploadFile(model.SignatureFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.TREASURY_DOCUMENTS,
                    Path.GetExtension(model.SignatureFile.FileName), ConstantHelpers.FileStorage.SystemFolder.ECONOMICMANAGEMENT);

                await UpdateConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.SIGNATURE_FILE, path);
            }
            else if (!model.IncludeSignature && signatureFile != "")
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDelete(signatureFile, ConstantHelpers.CONTAINER_NAMES.TREASURY_DOCUMENTS);
                await UpdateConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.SIGNATURE_FILE, "");
            }

            await UpdateConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.ALLOW_DEPENDENCY_SELECTION_ON_SALE, model.AllowDependencySelection.ToString());

            return Ok();
        }
        /// <summary>
        /// Método privado para realizar la actualizacion de la configuración. En caso no exista se creará.
        /// </summary>
        /// <param name="key">Identificador de la variable de configuración</param>
        /// <param name="value">Valor de la variable</param>
        private async Task UpdateConfigurationValue(string key, string value)
        {
            if (value != null)
            {
                var configuration = await _configurationService.GetByKey(key);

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
                    await _configurationService.Insert(configuration);
                }
                await _configurationService.Update(configuration);
            }
        }
    }
}
