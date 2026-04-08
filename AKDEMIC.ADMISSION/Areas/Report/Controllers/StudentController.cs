// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ADMISSION.Areas.Admission.ViewModels.AdmittedViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.ENTITIES.Models.Admission;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using AKDEMIC.CORE.Options;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf;
using Microsoft.AspNetCore.Authorization;

namespace AKDEMIC.ADMISSION.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Report")]
    [Route("reporte/estudiantes-ingresantes")]
    public class StudentController : BaseController
    {
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly ITextSharpService _textSharpService;

        private readonly IPostulantService _postulantService;
        private readonly IStudentService _studentService;
        private readonly IConfigurationService _configurationService;
        private readonly IAdmissionRequirementService _admissionRequirementService;
        private readonly IPostulantAdmissionRequirementService _postulantAdmissionRequirementService;

        private readonly IOptions<CloudStorageCredentials> _storageCredentials;


        public StudentController(IDataTablesService dataTablesService,
            IViewRenderService viewRenderService,
            IConverter dinkConverter,
            ITextSharpService textSharpService,
            IWebHostEnvironment hostingEnvironment,
            IPostulantService postulantService,
            IStudentService studentService,
            IConfigurationService configurationService,
            IAdmissionRequirementService admissionRequirementService,
            IPostulantAdmissionRequirementService postulantAdmissionRequirementService,
            IOptions<CloudStorageCredentials> storageCredentials) : base(dataTablesService)
        {
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _hostingEnvironment = hostingEnvironment;
            _textSharpService = textSharpService;

            _postulantService = postulantService;
            _studentService = studentService;
            _configurationService = configurationService;
            _admissionRequirementService = admissionRequirementService;
            _postulantAdmissionRequirementService = postulantAdmissionRequirementService;

            _storageCredentials = storageCredentials;
        }

        /// <summary>
        /// Obtiene la vista del reporte de estudiantes ingresantes
        /// </summary>
        /// <returns>Retorna unan vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene la lista de los estudiantes ingresantes segun los filtros
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="careerId">Identificador de la Escuela Profesional</param>
        /// <param name="facultyId">Identificador de la Facultad</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetDatatable(Guid termId, Guid? careerId = null, Guid? facultyId = null, string search = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentsByAdmissionTermDatatable(sentParameters, termId, careerId, facultyId, search);
            return Ok(result);
        }

        [HttpGet("constancia-bloque")]
        public async Task<IActionResult> DownloadBlockIncomeCertificate(Guid termId, Guid? careerId = null, Guid? facultyId = null)
        {
            var result = await _studentService.GetStudentsComprobantInscriptionsTemplateByFilters(termId, careerId, facultyId);

            var Settings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 0, Left = 0, Right = 10 }
            };

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            var header = await _configurationService.GetByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.HEADER_ADMISSION_RECORD);
            var subheader = await _configurationService.GetByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.SUBHEADER_ADMISSION_RECORD);

            var model = result
                .Select(x => new ComprobantInscriptionViewModels
                {
                    Name = x.Name,
                    LastNames = x.LastNames,
                    Code = x.UserName,
                    Faculty = x.Faculty,
                    Careers = x.Career,
                    Document = x.Document,
                    DocumentType = x.DocumentType,
                    ConstanceAdmited = x.AdmissionTermYear,
                    Modality = x.ModalityName,
                    OrderMeritBySchool = x.OrderMeritBySchool != null && x.OrderMeritBySchool > 0 ? x.OrderMeritBySchool.ToString() : "--",
                    OrderMeritGeneral = x.OrderMeritGeneral != null && x.OrderMeritGeneral > 0 ? x.OrderMeritGeneral.ToString() : "--",
                    Logo = img,
                    Score = x.Score != null ? x.Score.Value.ToString("0.00") : "--",
                    Image = string.IsNullOrEmpty(x.Picture) ? Path.Combine(_hostingEnvironment.WebRootPath, $@"images/demo/user.png") : GeneralHelpers.GetImageForStringPartialView(_storageCredentials, x.Picture).Result,
                    Resolution = x.AdmissionTypeResolution,
                    LocationDate = $"{CORE.Helpers.GeneralHelpers.GetInstitutionLocation().ToUpper()},{DateTime.Now.Day} {ConstantHelpers.MONTHS.VALUES[DateTime.Now.Month].ToUpper()} {DateTime.Now.Year}",
                    Header = header.Value,
                    SubHeader = subheader.Value
                })
                .ToList();

            using (var outPdf = new PdfDocument())
            {
                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                foreach (var postulantModel in model)
                {
                    var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admission/Views/Admitted/ComprobantInscription.cshtml", postulantModel);
                    var cssPtah = Path.Combine(_hostingEnvironment.WebRootPath, @"css/pages/pdf/comprobantinscriptionreport.css");
                    var objectSettings = new ObjectSettings()
                    {
                        PagesCount = true,
                        HtmlContent = viewToString,
                        WebSettings =
                        {
                            DefaultEncoding = "utf-8",
                            UserStyleSheet = cssPtah
                        }
                    };

                    var pdf = new HtmlToPdfDocument()
                    {
                        GlobalSettings = Settings,
                        Objects = { objectSettings }
                    };

                    var fileByte = _dinkConverter.Convert(pdf);
                    var partialPdf = PdfReader.Open(new MemoryStream(fileByte), PdfDocumentOpenMode.Import);
                    CopyPages(partialPdf, outPdf);
                }

                if (outPdf.PageCount == 0)
                    return BadRequest("No hay registros para imprimir");

                var stream = new MemoryStream();
                outPdf.Save(stream, false);
                var bytess = stream.ToArray();

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                _textSharpService.AddWatermarkToAllPages(ref bytess, ConstantHelpers.Institution.Abbreviations[ConstantHelpers.GENERAL.Institution.Value], 130, 0);
                return File(bytess, "application/pdf", "ComprobanteS de inscripcion.pdf");
            }
        }

        /// <summary>
        /// Descarga la constancia de inscripcion del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [Route("constancia/{id}")]
        public async Task<IActionResult> DownloadIncomeCertificate(Guid id)
        {
            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            var student = await _studentService.GetStudentComprobantInscriptionTemplate(id);

            {
                var header = await _configurationService.GetByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.HEADER_ADMISSION_RECORD);
                var subheader = await _configurationService.GetByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.SUBHEADER_ADMISSION_RECORD);

                var model = new ComprobantInscriptionViewModels
                {
                    Name = student.Name,
                    LastNames = student.LastNames,
                    Code = student.UserName,
                    Faculty = student.Faculty,
                    Careers = student.Career,
                    Document = student.Document,
                    DocumentType = student.DocumentType,
                    ConstanceAdmited = student.AdmissionTermYear,
                    Modality = student.ModalityName,
                    OrderMeritBySchool = student.OrderMeritBySchool != null && student.OrderMeritBySchool > 0 ? student.OrderMeritBySchool.ToString() : "--",
                    OrderMeritGeneral = student.OrderMeritGeneral != null && student.OrderMeritGeneral > 0 ? student.OrderMeritGeneral.ToString() : "--",
                    Logo = img,
                    Score = student.Score != null ? student.Score.Value.ToString("0.00") : "--",
                    Image = string.IsNullOrEmpty(student.Picture) ? Path.Combine(_hostingEnvironment.WebRootPath, $@"images/demo/user.png") : GeneralHelpers.GetImageForStringPartialView(_storageCredentials, student.Picture).Result,
                    Resolution = student.AdmissionTypeResolution,
                    LocationDate = $"{CORE.Helpers.GeneralHelpers.GetInstitutionLocation().ToUpper()},{DateTime.Now.Day} {ConstantHelpers.MONTHS.VALUES[DateTime.Now.Month].ToUpper()} {DateTime.Now.Year}",
                    Header = header.Value,
                    SubHeader = subheader.Value
                };

                var Settings = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 10, Bottom = 0, Left = 0, Right = 10 }
                };

                var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admission/Views/Admitted/ComprobantInscription.cshtml", model);
                var cssPtah = Path.Combine(_hostingEnvironment.WebRootPath, @"css/pages/pdf/comprobantinscriptionreport.css");
                var objectSettings = new ObjectSettings()
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings =
                    {
                        DefaultEncoding = "utf-8",
                        UserStyleSheet = cssPtah
                    }
                };

                var pdf = new HtmlToPdfDocument()
                {
                    GlobalSettings = Settings,
                    Objects = { objectSettings }
                };

                var fileByte = _dinkConverter.Convert(pdf);
                _textSharpService.AddWatermarkToAllPages(ref fileByte, ConstantHelpers.Institution.Abbreviations[ConstantHelpers.GENERAL.Institution.Value], 130, 0);

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                return File(fileByte, "application/pdf", "Comprobante de inscripcion.pdf");
            }
        }

        /// <summary>
        /// Obtiene la información del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{id}/requisitos")]
        public async Task<IActionResult> Requirements(Guid id)
        {
            var student = await _studentService.GetWithIncludes(id);
            var postulant = await _postulantService.GetByStudent(student.Id);

            if (postulant == null)
                postulant = await _postulantService.CreatePostulantFromStudent(student.Id);

            var model = new RequirementsViewModel
            {
                Id = postulant.Id,
                FullName = postulant.FullName,
                Career = student.Career.Name,
                Faculty = student.Career.Faculty.Name,
                Code = student.User.UserName
            };

            return View(model);
        }

        /// <summary>
        /// obtiene una lista de los requisitos de admision para el postulante
        /// </summary>
        /// <param name="id">Identificador del postulante</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("{id}/requisitos/get")]
        public async Task<IActionResult> GetPostulantRequirements(Guid id)
        {
            var postulant = await _postulantService.GetPostulantById(id);
            var result = await _admissionRequirementService.GetPostulantRequiremtns(postulant.AdmissionTypeId, postulant.Id);
            return Ok(result);
        }

        /// <summary>
        /// Carga los requisitos de admision
        /// </summary>
        /// <param name="postulantId">Identificador del postulante</param>
        /// <param name="requirementId">Identificador del requisito</param>
        /// <param name="file">Archivo de los requisitos del postulante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("requisitos/cargar")]
        public async Task<IActionResult> UploadAdmissionRequirement(Guid postulantId, Guid requirementId, IFormFile file)
        {
            var postulantRequirement = await _postulantAdmissionRequirementService.GetPostulantAndAdmissionRequirement(postulantId, requirementId);

            if (postulantRequirement == null)
            {
                postulantRequirement = new PostulantAdmissionRequirement
                {
                    AdmissionRequirementId = requirementId,
                    PostulantId = postulantId
                };
                await _postulantAdmissionRequirementService.InsertPostulantAdmissionRequirement(postulantRequirement);
            }

            if (file != null)
            {
                var storage = new CloudStorageService(_storageCredentials);

                if (postulantRequirement.File != null)
                    await storage.TryDelete(postulantRequirement.File, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.POSTULANT_REQUIREMENTS);

                var fileUrl = await storage.UploadFile(file.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.POSTULANT_REQUIREMENTS, Path.GetExtension(file.FileName),
                    CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ADMISSION);
                postulantRequirement.File = fileUrl;
            }

            await _postulantAdmissionRequirementService.UpdatePostulantAdmissionRequirement(postulantRequirement);
            return Ok();
        }

        /// <summary>
        /// Descarga el requisito del postulante
        /// </summary>
        /// <param name="postulantId">Identificador del postulante</param>
        /// <param name="requirementId">Identificador del requisito</param>
        /// <returns>Retorna un archivo</returns>
        [HttpGet("{postulantId}/requisitos/{requirementId}/descargar")]
        public async Task DownloadAdmissionRequirement(Guid postulantId, Guid requirementId)
        {
            var postulantRequirement = await _postulantAdmissionRequirementService.GetPostulantAndAdmissionRequirement(postulantId, requirementId);

            if (postulantRequirement == null)
            {
                ErrorToastMessage("No presenta archivo para descargar");
            }
            else
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.POSTULANT_REQUIREMENTS, postulantRequirement.File.Split('/').Last()); // term.ResolutionFile.Split('/').Last());

                    // Download file
                    var fileName = $"{postulantRequirement.AdmissionRequirement.Name}{Path.GetExtension(postulantRequirement.File)}";
                    var text = $"attachment;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";

                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    HttpContext.Response.Headers["Content-Disposition"] = text;

                    mem.Position = 0;
                    mem.CopyTo(HttpContext.Response.Body);
                }
            }
        }


        private void CopyPages(PdfDocument from, PdfDocument to)
        {
            for (int i = 0; i < from.PageCount; i++)
            {
                to.AddPage(from.Pages[i]);
            }
        }

        private string GetBarCode(string str)
        {
            if (string.IsNullOrEmpty(str))
                return null;

            using (var barCode = new BarcodeLib.Barcode())
            {
                using (var barcodeImage = barCode.Encode(BarcodeLib.TYPE.CODE128, str, 300, 40))
                {
                    using (var ms = new MemoryStream())
                    {
                        barcodeImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                        byte[] imageBytes = ms.ToArray();
                        barcodeImage.Dispose();

                        return string.Format("data:image/png;base64,{0}", Convert.ToBase64String(imageBytes));
                    }
                }
            }
        }
    }
}
