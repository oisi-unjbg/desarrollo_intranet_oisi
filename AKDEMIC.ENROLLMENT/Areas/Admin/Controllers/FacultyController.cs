using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.FacultyViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD)]
    [Area("Admin")]
    [Route("admin/facultades")]
    public class FacultyController : BaseController
    {
        private readonly IFacultyService _facultyService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;

        public FacultyController(
            IConverter dinkConverter,
            IFacultyService facultyService,
            IDataTablesService dataTablesService,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IOptions<CloudStorageCredentials> storageCredentials) : base(dataTablesService)
        {
            _dinkConverter = dinkConverter;
            _facultyService = facultyService;
            _viewRenderService = viewRenderService;
            _storageCredentials = storageCredentials;
            _hostingEnvironment = hostingEnvironment;
        }

        /// <summary>
        /// Retorna la vista inicial de Facultades.
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Retorna la lista completa de Facultades existentes.
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de facultades</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            return Ok(await _facultyService.GetFacultiesDatatable(_dataTablesService.GetSentParameters(), search));
        }

        /// <summary>
        /// Método para crear una nueva Facultad
        /// </summary>
        /// <param name="model">Objeto con los datos de la Facultad.</param>
        /// <returns>Código de estado HTTP</returns>
        [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
        [HttpPost("crear")]
        public async Task<IActionResult> Create([Bind(Prefix = "Add")] FacultyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var a = await _facultyService.GetAll();
            var lastFaculty = (await _facultyService.GetAll()).OrderByDescending(x => x.Code.Length).ThenByDescending(x => x.Code).FirstOrDefault();

            var lastCode = 0;
            if (lastFaculty != null)
            {
                if (int.TryParse(lastFaculty.Code, out int result))
                {
                    lastCode = result;
                }
            }

            var faculty = new Faculty
            {
                Name = model.Name,
                IsValid = model.IsValid,
                DecanalResolutionNumber = model.DecanalResolution,
                RectoralResolutionNumber = model.RectoralResolution,
                Abbreviation = model.Abbreviation,
                Code = (lastCode + 1).ToString().PadLeft(2, '0'),
                SuneduCode = model.SuneduCode
            };

            var storage = new CloudStorageService(_storageCredentials);
            if (model.DecanalResolutionFile != null)
            {
                var fileUrl = await storage.UploadFile(model.DecanalResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, Path.GetExtension(model.DecanalResolutionFile.FileName));
                faculty.DecanalResolutionFile = fileUrl;
            }

            if (model.RectoralResolutionFile != null)
            {
                var fileUrl = await storage.UploadFile(model.RectoralResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, Path.GetExtension(model.RectoralResolutionFile.FileName));
                faculty.RectoralResolutionFile = fileUrl;
            }

            await _facultyService.Insert(faculty);
            return Ok();
        }
        /// <summary>
        /// Retorna la información de la facultad
        /// </summary>
        /// <param name="id">Id de la facultad</param>
        /// <returns>Objeto con la inforamción de la facultad</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> GetFaculty(Guid id)
        {
            return Ok(await _facultyService.GetFaculty(id));
        }

        /// <summary>
        /// Método para actualizar la información de una facultad
        /// </summary>
        /// <param name="model">Objeto con los datos de la Facultad.</param>
        /// <returns>Entidad de la facultad</returns>
        [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
        [HttpPost("editar")]
        public async Task<IActionResult> Edit([Bind(Prefix = "Edit")] FacultyViewModel model)
        {
            var faculty = await _facultyService.Get(model.Id.Value);

            faculty.Name = model.Name;
            faculty.IsValid = model.IsValid;
            faculty.DecanalResolutionNumber = model.DecanalResolution;
            faculty.RectoralResolutionNumber = model.RectoralResolution;
            faculty.Abbreviation = model.Abbreviation;
            faculty.SuneduCode = model.SuneduCode;

            var storage = new CloudStorageService(_storageCredentials);
            if (model.DecanalResolutionFile != null)
            {
                var fileUrl = await storage.UploadFile(model.DecanalResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, Path.GetExtension(model.DecanalResolutionFile.FileName));
                faculty.DecanalResolutionFile = fileUrl;
            }
            if (model.RectoralResolutionFile != null)
            {
                var fileUrl = await storage.UploadFile(model.RectoralResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, Path.GetExtension(model.RectoralResolutionFile.FileName));
                faculty.RectoralResolutionFile = fileUrl;
            }

            await _facultyService.Update(faculty);
            return Ok(faculty);
        }

        /// <summary>
        /// Método para activar/desactivar una Facultad.
        /// </summary>
        /// <param name="id">Identificador único de la facultad a eliminar</param>
        /// <returns>Código de estado HTTP</returns>
        [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _facultyService.Delete(await _facultyService.Get(id));
            return Ok();
        }

        /// <summary>
        /// Método para descargar las facultades en formato Excel
        /// </summary>
        /// <returns>Documento Excel</returns>
        [HttpGet("facultades/excel")]
        public async Task<IActionResult> DownloadExcel()
        {
            IEnumerable<Faculty> faculties = await _facultyService.GetAll();
            faculties = faculties.OrderBy(x => x.Code);

            DataTable dt = new DataTable
            {
                TableName = "FACULTADES"
            };

            dt.Columns.Add("CÓDIGO");
            dt.Columns.Add("NOMBRE");
            dt.Columns.Add("RESOLUCIÓN");

            foreach (Faculty item in faculties)
            {
                dt.Rows.Add(item.Code, item.Name, item.DecanalResolutionNumber);
            }

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            var fileName = $"Facultades.xlsx";

            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                IXLWorksheet ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Facultades", null);
                //ws.AddHeaderToWorkSheet($"Facultades", img);

                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Método para descargar las facultades en formato PDF
        /// </summary>
        /// <returns>Documento PDF</returns>
        [HttpGet("facultades/pdf")]
        public async Task<IActionResult> DownloadPdf()
        {
            var faculties = await _facultyService.GetAll();

            faculties = faculties is null ? null : faculties.OrderBy(x => x.Code);

            var model = new FacultyViewModelPdf
            {
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                Faculties = faculties.Select(x => new FacultyViewModel
                {
                    Code = x.Code,
                    Name = x.Name,
                    DecanalResolution = x.DecanalResolutionNumber
                }).ToList()
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = $"Facultades"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/Faculty/ReportFacultyPdf.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);
            var filename = $"{globalSettings.DocumentTitle}.pdf";

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", filename);
        }
    }
}
