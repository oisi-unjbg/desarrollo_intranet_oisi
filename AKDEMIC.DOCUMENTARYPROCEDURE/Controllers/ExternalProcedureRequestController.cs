// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.ExternalProcedureRequestViewModels;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Controllers
{
    [Route("solicitud-tramite-externo")]
    public class ExternalProcedureRequestController : BaseController
    {
        private readonly IExternalProcedureService _externalProcedureService;
        private readonly ITermService _termService;
        private readonly IPaymentService _paymentService;
        private readonly IViewRenderService _viewRenderService;
        private readonly AkdemicContext _context;
        private readonly IConverter _converter;
        private readonly IExternalUserService _externalUserService;
        private readonly IDocumentaryRecordTypeService _documentaryRecordTypeService;
        private readonly IUserExternalProcedureRecordService _userExternalProcedureRecordService;
        private readonly IUserExternalProcedureService _userExternalProcedureService;
        private readonly ICloudStorageService _cloudStorageService;
        private readonly IConfigurationService _configurationService;

        public ExternalProcedureRequestController(
            IExternalProcedureService externalProcedureService,
            ITermService termService,
            IPaymentService paymentService,
            IViewRenderService viewRenderService,
            AkdemicContext context,
            IConverter converter,
            IExternalUserService ExternalUserService,
            IDocumentaryRecordTypeService documentaryRecordTypeService,
            IUserExternalProcedureRecordService userExternalProcedureRecordService,
            IUserExternalProcedureService userExternalProcedureService,
            ICloudStorageService cloudStorageService,
            IConfigurationService configurationService
            )
        {
            _externalProcedureService = externalProcedureService;
            _termService = termService;
            _paymentService = paymentService;
            _viewRenderService = viewRenderService;
            _context = context;
            _converter = converter;
            _externalUserService = ExternalUserService;
            _documentaryRecordTypeService = documentaryRecordTypeService;
            _userExternalProcedureRecordService = userExternalProcedureRecordService;
            _userExternalProcedureService = userExternalProcedureService;
            _cloudStorageService = cloudStorageService;
            _configurationService = configurationService;
        }

        public async Task<IActionResult> Index()
        {
            var maxFileSizeMB = Convert.ToDecimal(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.PROCEDURE_MAX_FILE_SIZE_MB));
            var maxFileSizeBytes = 1048576M * maxFileSizeMB;
            var attentionStartTime = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.DOCUMENT_RECEPTION_START_TIME);
            var attentionEndTime = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.DOCUMENT_RECEPTION_END_TIME);

            ViewBag.MaxFileSizeBytes = maxFileSizeBytes;
            ViewBag.MaxFileSizeMB = maxFileSizeMB;
            ViewBag.AttentionTimeRange = $"{attentionStartTime} - {attentionEndTime}";

            return View();
        }

        [HttpPost("enviar")]
        public async Task<IActionResult> Send(UserExternalProcedureViewModel model)
        {
            var externalProcedure = await _externalProcedureService.Get(model.ExternalProcedureId);

            var term = await _termService.GetActiveTerm();

            var userExternalProcedure = new UserExternalProcedure
            {
                DependencyId = externalProcedure.DependencyId,
                Status = ConstantHelpers.USER_EXTERNAL_PROCEDURES.STATUS.REQUESTED,
                ExternalProcedureId = externalProcedure.Id,
                TermId = term?.Id
            };

            if (!model.ExternalUser.ExternalUserId.HasValue)
            {
                var externaluserRegistered = await _externalUserService.GetByDocument(model.ExternalUser.DocumentType, model.ExternalUser.Document);

                if (externaluserRegistered != null)
                {
                    userExternalProcedure.ExternalUserId = externaluserRegistered.Id;
                }
                else
                {
                    if (model.ExternalUser.DocumentType == ConstantHelpers.DOCUMENT_TYPES.DNI)
                    {
                        if (model.ExternalUser.Document.Length != 8)
                            return BadRequest("Ingresar un Documento válido");
                    }
                    else if (model.ExternalUser.DocumentType == ConstantHelpers.DOCUMENT_TYPES.RUC)
                    {
                        if (model.ExternalUser.Document.Length != 11)
                            return BadRequest("Ingresar un Documento válido");
                    }

                    var externalUser = new ExternalUser
                    {
                        Name = model.ExternalUser.Name,
                        PaternalSurname = model.ExternalUser.PaternalSurname,
                        MaternalSurname = model.ExternalUser.MaternalSurname,
                        DocumentNumber = model.ExternalUser.Document,
                        DocumentType = model.ExternalUser.DocumentType,
                        Address = model.ExternalUser.Address,
                        Email = model.ExternalUser.Email,
                        PhoneNumber = model.ExternalUser.PhoneNumber,
                        FullName = model.ExternalUser.DocumentType == ConstantHelpers.DOCUMENT_TYPES.DNI ? $"{model.ExternalUser.PaternalSurname} {model.ExternalUser.MaternalSurname} {model.ExternalUser.Name}" : model.ExternalUser.BusinessName,
                        BusinessName = model.ExternalUser.BusinessName
                    };

                    await _externalUserService.Add(externalUser);

                    userExternalProcedure.ExternalUserId = externalUser.Id;
                }
            }
            else
            {
                userExternalProcedure.ExternalUserId = model.ExternalUser.ExternalUserId.Value;
            }

            if (externalProcedure.Cost > 0)
            {
                var igvAmount = externalProcedure.Cost * ConstantHelpers.PAYMENT.IGV;

                userExternalProcedure.Payment = new Payment
                {
                    EntityId = userExternalProcedure.Id,
                    Type = ConstantHelpers.PAYMENT.TYPES.EXTERNAL_PROCEDURE,
                    Description = externalProcedure.Name,
                    IgvAmount = igvAmount,
                    SubTotal = externalProcedure.Cost,
                    Total = externalProcedure.Cost + igvAmount
                };
            }

            var recordType = (await _documentaryRecordTypeService.GetAll()).FirstOrDefault();

            if (recordType == null)
            {
                recordType = new DocumentaryRecordType
                {
                    Code = "A",
                    Name = "Tipo A"
                };

                await _documentaryRecordTypeService.Add(recordType);
            }

            var recordNumber = await _userExternalProcedureRecordService.GetNextRecordNumberByDocumentaryRecordTypeId(recordType.Id);

            await _userExternalProcedureService.Add(userExternalProcedure);

            var userExternalProcedureRecord = new UserExternalProcedureRecord
            {
                RecordNumber = recordNumber,
                FullRecordNumber = $"EXT-ADM-{recordNumber}",
                DocumentaryRecordTypeId = recordType.Id,
                EntryDate = DateTime.UtcNow,
                Attachments = model.Files != null ? model.Files.Count() : 0,
                Pages = model.Pages,
                RecordSubjectTypeId = model.RecordSubjectTypeId,
                Subject = model.Subject,
                DocumentTypeId = model.DocumentTypeId,
                UserExternalProcedureId = userExternalProcedure.Id,
                UserExternalProcedureRecordDocuments = new List<UserExternalProcedureRecordDocument>()
            };

            if (model.Files != null && model.Files.Any())
            {
                foreach (var item in model.Files)
                {
                    userExternalProcedureRecord.UserExternalProcedureRecordDocuments.Add(new UserExternalProcedureRecordDocument
                    {
                        Name = item.File.FileName,
                        DocumentBytesSize = item.File.Length,
                        DocumentUrl = await _cloudStorageService.UploadFile(item.File.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.USER_PROCEDURE_RECORD_DOCUMENTS,
                            Path.GetExtension(item.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.DOCUMENTARY_PROCEDURE),
                        UserExternalProcedureRecordId = userExternalProcedureRecord.Id
                    });
                }
            }

            await _userExternalProcedureRecordService.Insert(userExternalProcedureRecord);
            return Ok(userExternalProcedureRecord.Id);
        }

        [HttpGet("get-pdf/{userExternalProcedureRecordId}")]
        public async Task<IActionResult> ResultPdf(Guid userExternalProcedureRecordId)
        {
            var record = await _context.UserExternalProcedureRecords.Where(x => x.Id == userExternalProcedureRecordId)
                .Select(x => new RequestPdfVieWModel
                {
                    FullRecordNumber = x.FullRecordNumber,
                    ExternalUser = x.UserExternalProcedure.ExternalUser.FullName,
                    CreatedAt = x.CreatedAt,
                    UserExternalProcedureId = x.UserExternalProcedureId,
                    //Dependency = x.UserExternalProcedure.Dependency.Name,
                    Pages = x.Pages,
                    Subject = x.Subject,
                    Id = x.Id
                })
                .FirstOrDefaultAsync();

            record.QR = GetImageQR(record.UserExternalProcedureId);

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/ExternalProcedureRequest/RequestPdf.cshtml", record);

            var objectSettings = new ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "UTF-8" }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Margins = new MarginSettings
                    {
                        Bottom = 15,
                        Left = 15,
                        Right = 15,
                        Top = 10,
                    },
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4
                },
                Objects = { objectSettings }
            };

            var result = _converter.Convert(htmlToPdfDocument);
            return File(result, "application/pdf", $"{record.FullRecordNumber}.pdf");
        }

        private string GetImageQR(Guid recordId)
        {
            var bitMap = GenerarQv2(recordId);
            var finalQR = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(bitMap));
            return finalQR;
        }

        private byte[] GenerarQv2(Guid recordId)
        {
            QRCoder.QRCodeGenerator qrGenerator = new QRCoder.QRCodeGenerator();
            var URLAbsolute = Url.GenerateLink(nameof(UserExternalProcedureController.Detail), "UserExternalProcedure", Request.Scheme, new { id = recordId });
            QRCoder.QRCodeData qrCodeData = qrGenerator.CreateQrCode(URLAbsolute, QRCoder.QRCodeGenerator.ECCLevel.Q);
            var qrCode = new QRCoder.PngByteQRCode(qrCodeData);
            return qrCode.GetGraphic(5);
        }

    }
}
