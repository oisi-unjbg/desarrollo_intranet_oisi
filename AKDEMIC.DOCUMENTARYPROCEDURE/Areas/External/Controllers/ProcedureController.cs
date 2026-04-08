// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.External.ViewModels.ProcedureViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.External.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.EXTERNAL_USER)]
    [Area("External")]
    [Route("externo/tramites")]
    public class ProcedureController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IProcedureService _procedureService;
        private readonly IUITService _uitService;
        private readonly IUserService _userService;
        private readonly ITermService _termService;
        private readonly IPaymentService _paymentService;
        private readonly IConceptService _conceptService;
        private readonly IConfigurationService _configurationService;
        private readonly IUserProcedureService _userProcedureService;
        private readonly ICloudStorageService _cloudStorageService;
        private readonly IProcedureRequirementService _procedureRequirementService;
        private readonly IProcedureDependencyService _procedureDependencyService;

        public ProcedureController(
            IDataTablesService dataTablesService,
            IProcedureService procedureService,
            IUITService uitService,
            IUserService userService,
            ITermService termService,
            IPaymentService paymentService,
            IConceptService conceptService,
            IConfigurationService configurationService,
            IUserProcedureService userProcedureService,
            ICloudStorageService cloudStorageService,
            IProcedureRequirementService procedureRequirementService,
            IProcedureDependencyService procedureDependencyService
            )
        {
            _dataTablesService = dataTablesService;
            _procedureService = procedureService;
            _uitService = uitService;
            _userService = userService;
            _termService = termService;
            _paymentService = paymentService;
            _conceptService = conceptService;
            _configurationService = configurationService;
            _userProcedureService = userProcedureService;
            _cloudStorageService = cloudStorageService;
            _procedureRequirementService = procedureRequirementService;
            _procedureDependencyService = procedureDependencyService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get-activos")]
        public async Task<IActionResult> GetProceduresDatatable(string search)
        {
            var user = await _userService.GetUserByClaim(User);
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _procedureService.GetProceduresDatatableByUser(parameters, user.Id, search);

            return Ok(result);
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var procedure = await _procedureService.GetProcedure(id);
            var requirements = await _procedureRequirementService.GetProcedureRequirementsByProcedure(id);

            var confiEnabledTupa = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.ENABLE_TUPA);
            var confiTupaReadOnly = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.TUPA_READONLY);
            var confiPaymentType = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.PROCEDURE_PAYMENT_TYPE);
            var confiPreviousPaymentType = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.PROCEDURE_PREVIOUS_PAYMENT_TYPE);

            var tryParseConfiPaymentType = byte.TryParse(confiPaymentType, out var paymentType);
            var tryParseConfiPreviousPaymentType = byte.TryParse(confiPreviousPaymentType, out var previousPaymentType);

            var model = new ProcedureViewModel
            {
                Id = procedure.Id,
                Code = procedure.Code,
                Concept = procedure.Concept?.Code,
                ConceptAmount = procedure.Concept?.Amount,
                StartDependencyEqualToDepedency = procedure.Dependency?.Id == procedure.StartDependency?.Id,
                Dependency = procedure.Dependency?.Name,
                StartDependency = procedure.StartDependency?.Name,
                Description = procedure.Description,
                Name = procedure.Name,
                LegalBase = procedure.LegalBase,
                Duration = procedure.Duration,
                NeedImage = procedure.HasPicture,
                Configuration = new ConfigurationViewModel
                {
                    EnableTupa = bool.Parse(confiEnabledTupa),
                    TupaReadOnly = bool.Parse(confiTupaReadOnly),
                    PaymentType = tryParseConfiPaymentType ? paymentType : (byte?)null,
                    PreviousPaymentType = tryParseConfiPreviousPaymentType ? previousPaymentType : (byte?)null
                },
                Requirements = requirements
                .Where(x => x.Type != ConstantHelpers.PROCEDURE_REQUIREMENTS.TYPE.SYSTEM_VALIDATION)
                .Select(x => new ProcedureRequirementViewModel
                {
                    Code = x.Code,
                    Cost = x.Type == ConstantHelpers.PROCEDURE_REQUIREMENTS.TYPE.COST ? x.Cost : (decimal?)null,
                    Name = x.Name,
                    Id = x.Id,
                    Type = x.Type
                }).ToList()
            };

            return View(model);
        }

        [HttpGet("{id}/solicitar")]
        public async Task<IActionResult> RequestProcedure(Guid id)
        {
            var procedure = await _procedureService.GetProcedure(id);
            var uit = await _uitService.GetCurrentUIT();
            var user = await _userService.GetUserByClaim(User);

            var confiEnabledTupa = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.ENABLE_TUPA);
            var confiTupaReadOnly = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.TUPA_READONLY);
            var confiPaymentType = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.PROCEDURE_PAYMENT_TYPE);
            var confiPreviousPaymentType = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.PROCEDURE_PREVIOUS_PAYMENT_TYPE);

            var tryParseConfiPaymentType = byte.TryParse(confiPaymentType, out var paymentType);
            var tryParseConfiPreviousPaymentType = byte.TryParse(confiPreviousPaymentType, out var previousPaymentType);

            var requirements = await _procedureRequirementService.GetProcedureRequirementsByProcedure(id);

            var model = new ProcedureViewModel
            {
                Id = procedure.Id,
                Code = procedure.Code,
                Concept = procedure.Concept?.Code,
                ConceptAmount = procedure.Concept?.Amount,
                StartDependencyEqualToDepedency = procedure.Dependency?.Id == procedure.StartDependency?.Id,
                Dependency = procedure.Dependency?.Name,
                StartDependency = procedure.StartDependency?.Name,
                Description = procedure.Description,
                Name = procedure.Name,
                LegalBase = procedure.LegalBase,
                Duration = procedure.Duration,
                NeedImage = procedure.HasPicture,
                ExternalUser = new ExternalUserViewModel
                {
                    Address = user.Address,
                    BirthDate = user.BirthDate.ToDateFormat(),
                    Document = user.Document,
                    DocumentType = user.DocumentType,
                    Email = user.Email,
                    MaternalSurname = user.MaternalSurname,
                    PaternalSurname = user.PaternalSurname,
                    Name = user.Name,
                    PhoneNumber = user.PhoneNumber,
                    UserId = user.Id
                },
                Configuration = new ConfigurationViewModel
                {
                    EnableTupa = bool.Parse(confiEnabledTupa),
                    TupaReadOnly = bool.Parse(confiTupaReadOnly),
                    PaymentType = tryParseConfiPaymentType ? paymentType : (byte?)null,
                    PreviousPaymentType = tryParseConfiPreviousPaymentType ? previousPaymentType : (byte?)null
                },
                Requirements = requirements.Select(x => new ProcedureRequirementViewModel
                {
                    Code = x.Code,
                    Cost = x.Type == ConstantHelpers.PROCEDURE_REQUIREMENTS.TYPE.COST ? x.Cost : (decimal?)null,
                    Name = x.Name,
                    Id = x.Id,
                    Type = x.Type
                }).ToList()
            };

            return View(model);
        }

        [HttpPost("iniciar-tramite")]
        public async Task<IActionResult> StartProcedure(ProcedureViewModel model)
        {
            var user = await _userService.GetUserByClaim(User);
            var procedure = await _procedureService.Get(model.Id);
            var term = await _termService.GetActiveTerm();

            var confiPaymentType = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.PROCEDURE_PAYMENT_TYPE);
            var confiPreviousPaymentType = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.PROCEDURE_PREVIOUS_PAYMENT_TYPE);

            var tryParseConfiPaymentType = byte.TryParse(confiPaymentType, out var paymentType);

            if (await _userProcedureService.AnyUserProcedurePending(user.Id, procedure.Id))
                return BadRequest($"Se encontró un trámite pendiente.");

            var userProcedureFiles = new List<UserProcedureFile>();

            if (!procedure.StartDependencyId.HasValue)
                return BadRequest("El trámite no tiene configurado su dependencia de inicio. Contactar con el administrador.");

            if (model.UserProcedureFiles != null)
            {
                foreach (var userFile in model.UserProcedureFiles)
                {
                    var fileName = userFile.File.FileName;

                    if (userFile.File.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.TEXT.GENERIC)
                        return BadRequest($"El tamaño del archivo '{fileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.TEXT.GENERIC / 1024 / 1024}MB");
                }

                foreach (var userFile in model.UserProcedureFiles)
                {
                    var path = await _cloudStorageService.UploadFile(
                        userFile.File.OpenReadStream(),
                        ConstantHelpers.CONTAINER_NAMES.USER_PROCEDURE_FILE,
                        Path.GetExtension(userFile.File.FileName),
                        CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.DOCUMENTARY_PROCEDURE
                        );

                    userProcedureFiles.Add(new UserProcedureFile
                    {
                        ProcedureRequirementId = userFile.Id,
                        FileName = userFile.File.FileName,
                        Path = path,
                        Size = userFile.File.Length,
                        Status = CORE.Helpers.ConstantHelpers.USER_PROCEDURES.FILE.STATUS.SENT
                    });
                }
            }

            var userProcedure = new UserProcedure
            {
                DependencyId = procedure?.StartDependencyId,
                ProcedureId = procedure.Id,
                TermId = term?.Id,
                UserId = user.Id,
                Comment = model.Comment,
                Status = ConstantHelpers.USER_PROCEDURES.STATUS.REQUESTED,
                UserProcedureFiles = userProcedureFiles
            };

            if (procedure.HasPicture)
            {
                try
                {
                    var pictureBase64Data = Regex.Match(model.UserCroppedImage, @"data:image/(?<type>.+?),(?<data>.+)").Groups["data"].Value;
                    var pictureBinData = Convert.FromBase64String(pictureBase64Data);
                    var pictureStream = new MemoryStream(pictureBinData);
                    userProcedure.UrlImage = await _cloudStorageService.UploadFile(pictureStream, ConstantHelpers.CONTAINER_NAMES.USER_PROCEDURE_FILE, ".png", ConstantHelpers.FileStorage.SystemFolder.DOCUMENTARY_PROCEDURE);
                }
                catch (Exception)
                {
                    return BadRequest("Error al guardar la foto adjunta.");
                }
            }

            await _userProcedureService.AddAsync(userProcedure);

            if (procedure.ConceptId.HasValue)
            {
                var concept = await _conceptService.GetConcept(procedure.ConceptId.Value);

                if (concept.Amount > 0)
                {
                    if (paymentType == ConstantHelpers.PROCEDURES.CONFIGURATION.PAYMENT_TYPE.PREVIOUS_PAYMENT)
                    {
                        if (model.Payment is null)
                            return BadRequest("Es obligatorio seleccionar el pago.");
                        var payment = await _paymentService.Get(model.Payment.Id);

                        if (payment is null)
                            return BadRequest("No se encontró el pago seleccionado.");

                        userProcedure.PaymentId = payment.Id;
                        payment.EntityId = userProcedure.Id;
                        payment.UserId = user.Id;
                        payment.WasBankPaymentUsed = true;
                    }
                    else if (paymentType == ConstantHelpers.PROCEDURES.CONFIGURATION.PAYMENT_TYPE.LATER_PAYMENT)
                    {
                        var total = concept.Amount;
                        var subtotal = total;
                        var igvAmount = 0.00M;

                        if (concept.IsTaxed)
                        {
                            subtotal = total / (1.00M + ConstantHelpers.PAYMENT.IGV);
                            igvAmount = total - subtotal;
                        }

                        var payment = new Payment
                        {
                            Description = procedure.Name,
                            EntityId = userProcedure.Id,
                            Type = ConstantHelpers.PAYMENT.TYPES.PROCEDURE,
                            UserId = user.Id,
                            SubTotal = subtotal,
                            IgvAmount = igvAmount,
                            Discount = 0.00M,
                            Total = total,
                            ConceptId = concept.Id,
                            TermId = term?.Id
                        };

                        userProcedure.Payment = payment;
                        userProcedure.Status = ConstantHelpers.USER_PROCEDURES.STATUS.PENDING_PAYMENT;
                    }
                }
            }

            await _userProcedureService.Insert(userProcedure);
            return Ok();
        }
    }
}
