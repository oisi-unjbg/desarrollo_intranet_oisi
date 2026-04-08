// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.ADMISSION.Areas.Admission.ViewModels.AssistControlViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ADMISSION.Areas.Admission.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Admission")]
    [Route("admision/control-asistencia")]
    public class AssistControlController : BaseController
    {
        private readonly IPostulantService _postulantService;
        private readonly IConfigurationService _configurationService;
        private readonly IAdmissionExamClassroomPostulantService _admissionExamClassroomPostulantService;

        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly ITextSharpService _pdfSharpService;

        public AssistControlController(IOptions<CloudStorageCredentials> storageCredentials,
            IPostulantService postulantService,
            IAdmissionExamClassroomPostulantService admissionExamClassroomPostulantService,
            IConfigurationService configurationService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            ITextSharpService textSharpService) : base(storageCredentials)
        {
            _postulantService = postulantService;
            _admissionExamClassroomPostulantService = admissionExamClassroomPostulantService;
            _configurationService = configurationService;

            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _pdfSharpService = textSharpService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("buscar/{document}")]
        public async Task<IActionResult> GetUserInfo(Guid examId, string document)
        {
            var postulant = await _admissionExamClassroomPostulantService.GetStudentClassroomInformation(examId, document);
            if (postulant == null) return BadRequest("El postulante no existe en el proceso o no tiene aula asignada");

            var folderForUserImages = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES);
            var folderForUserImagesPath = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES_PATH);
            var folderForUserImagesExtension = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES_EXTENSION);

            var picture = bool.Parse(folderForUserImages) && !string.IsNullOrEmpty(postulant.Picture) ? $"/imagenes/{folderForUserImagesPath}{postulant.Document}{folderForUserImagesExtension}" : string.IsNullOrEmpty(postulant.Picture) ? "/images/demo/user.png" : $"/imagenes/{postulant.Picture}";

            return Ok(new
            {
                document = postulant.Document,
                name = postulant.Name,
                picture = picture,
                admissionType = postulant.AdmissionType,
                applicationTerm = postulant.ApplicationTerm,
            });
        }

        [HttpGet("imprimir/{document}")]
        public async Task<IActionResult> Pdf(Guid examId, string document)
        {
            var postulant = await _admissionExamClassroomPostulantService.GetStudentClassroomInformation(examId, document);
            if (postulant == null) return BadRequest("El postulante no existe en el proceso o no tiene aula asignada");

            var model = new PostulantInformationViewModel
            {
                AdmissionType = postulant.AdmissionType,
                ApplicationTerm = postulant.ApplicationTerm,
                Document = document,
                Building = postulant.Building,
                Campus = postulant.Campus,
                Classroom = postulant.Classroom,
                Floor = postulant.Floor,
                Name = postulant.Name,
                Faculty = postulant.Faculty,
            };

            var institutionName = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.INSTITUTION_NAME);

            model.InstitutionName = institutionName;
            model.OfficeHeader = "DIRECCIÓN DE ADMISIÓN";
            model.OfficeSubheader = "CECA";

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Grayscale,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.Number9Envelope,
                //PaperSize = new PechkinPaperSize("72mm", "132mm"),
                Margins = new DinkToPdf.MarginSettings { Top = 0, Bottom = 0, Left = 0, Right = 0 },
                DocumentTitle = $"CA - {model.Document}"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admission/Views/AssistControl/PostulantPdf.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            //var filename = $"{globalSettings.DocumentTitle}.pdf";
            //return File(fileByte, "application/pdf", filename);
            return File(fileByte, "application/pdf");

        }
    }
}
