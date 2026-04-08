using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CareerViewModel;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using ClosedXML.Excel;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/carreras")]
    public class CareerController : BaseController
    {
        private readonly ICloudStorageService _cloudStorageService;
        private readonly IUserService _userService;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IConverter _converter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public CareerController(
            ICloudStorageService cloudStorageService,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            ICareerService careerService,
            IUserService userService,
            IConverter converter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment
            ) : base(userManager, careerService)
        {
            _cloudStorageService = cloudStorageService;
            _userService = userService;
            _roleManager = roleManager;
            _converter = converter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
        }

        #region --- JSON ---

        [HttpGet("get")]
        public async Task<IActionResult> GetCareers(string search)
        {
            return Ok(await _careerService.GetAllAsModelA(search));
        }

        [HttpGet("{id}/coordinador/get")]
        public async Task<IActionResult> GetCoordinator(Guid id)
        {
            return Ok(await _careerService.GetCareerAcademicCoordinatorByCareerId(id));
        }

        [HttpGet("{id}/secretario/get")]
        public async Task<IActionResult> GetSecreatary(Guid id)
        {
            return Ok(await _careerService.GetCareerAcademicSecretaryByCareerId(id));
        }

        [HttpGet("{id}/director-departamento/get")]
        public async Task<IActionResult> GetDepartmentDirector(Guid id)
        {
            return Ok(await _careerService.GetCareerAcademicDepartmentDirectorByCareerId(id));
        }

        [HttpGet("{id}/director-carrera/get")]
        public async Task<IActionResult> GetCareerDirector(Guid id)
        {
            return Ok(await _careerService.GetCareerAcademicCareerDirectorByCareerId(id));
        }

        /// <summary>
        /// Listado de carreras detallando sus autoridades
        /// </summary>
        /// <returns>Devuelve un archivo en formato PDF</returns>
        [HttpGet("get/pdf")]
        public async Task<IActionResult> PrintPdfDataTable()
        {
            var user = (User.IsInRole(ConstantHelpers.ROLES.SUPERADMIN) || User.IsInRole(ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN) ?
                        null : await GetCurrentUserAsync());

            var data = await _careerService.GetAllAsModelA();

            var model = new CareerPdfViewModel();

            var newModel = data
                .Select(x =>
                new CareerModelAViewModel
                {
                    AcademicCoordinator = x.AcademicCoordinator,
                    CareerDirector = x.CareerDirector,
                    AcademicSecretary = x.AcademicSecretary,
                    AcademicDepartmentDirector = x.AcademicDepartmentDirector,
                    Name = x.Name
                })
                .ToList();

            model.careers = newModel;

            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Margins = new MarginSettings
                {
                    Bottom = 10,
                    Left = 10,
                    Right = 10,
                    Top = 10,
                },
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4
            };


            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Admin/Views/Career/Pdf/Careers.cshtml", model);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/pdf/pdf.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8", UserStyleSheet = userStyleSheet },
                FooterSettings = {
                        FontName = "Arial",
                        FontSize = 9,
                        Line = false,
                        Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                        Center = "",
                        Right = "Pag: [page]/[toPage]"
                }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _converter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Listado-de-responsables-por-escuelas.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        #endregion --- JSON ---

        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Editar autoridades de la carrera
        /// </summary>
        /// <param name="model">Objeto que contiene los datos para actualizar las autoridades de una carrera</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no actualizar las autoridades.</returns>
        [HttpPost("coordinator/update/post")]
        public async Task<IActionResult> UpdateCoordinator(NewCareerViewModel model)
        {
            await _roleManager.CreateAsync(new ApplicationRole { Name = ConstantHelpers.ROLES.ACADEMIC_COORDINATOR });
            await _roleManager.CreateAsync(new ApplicationRole { Name = ConstantHelpers.ROLES.ACADEMIC_SECRETARY });
            await _roleManager.CreateAsync(new ApplicationRole { Name = ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR });
            await _roleManager.CreateAsync(new ApplicationRole { Name = ConstantHelpers.ROLES.CAREER_DIRECTOR });

            var career = await _careerService.Get(model.CareerId);

            if (career.CareerHistories== null)
                career.CareerHistories = new List<CareerHistory>();

            career.CareerHistories.Add(new CareerHistory()
            {
                CareerId = career.Id,
                AcademicDepartmentDirectorId = career.AcademicDepartmentDirectorId,
                CareerDirectorId = career.CareerDirectorId,
                CoordinatorId = career.AcademicCoordinatorId,
                SecretaryId = career.AcademicSecretaryId,
            });

            if (career == null) return BadRequest();

            if (!string.IsNullOrEmpty(model.CoordinatorId) && model.CoordinatorId != Guid.Empty.ToString() && model.CoordinatorId != "null")
            {
                if (!string.IsNullOrEmpty(career.AcademicCoordinatorId))
                {
                    var past_coordinator = await _userService.Get(career.AcademicCoordinatorId);
                    if (past_coordinator != null)
                        await _userManager.RemoveFromRoleAsync(past_coordinator, ConstantHelpers.ROLES.ACADEMIC_COORDINATOR);
                }

                var coordinator = await _userService.Get(model.CoordinatorId);

                career.AcademicCoordinatorId = model.CoordinatorId;

                await _userManager.AddToRoleAsync(coordinator, ConstantHelpers.ROLES.ACADEMIC_COORDINATOR);
            }
            else
            {
                if (!string.IsNullOrEmpty(career.AcademicCoordinatorId))
                {
                    var past_coordinator = await _userService.Get(career.AcademicCoordinatorId);
                    if (past_coordinator != null)
                        await _userManager.RemoveFromRoleAsync(past_coordinator, ConstantHelpers.ROLES.ACADEMIC_COORDINATOR);
                }
                career.AcademicCoordinatorId = null;

            }

            if (!string.IsNullOrEmpty(model.SecretaryId) && model.SecretaryId != Guid.Empty.ToString() && model.SecretaryId != "null")
            {
                if (!string.IsNullOrEmpty(career.AcademicSecretaryId))
                {
                    var past_coordinator = await _userService.Get(career.AcademicSecretaryId);
                    if (past_coordinator != null)
                        await _userManager.RemoveFromRoleAsync(past_coordinator, ConstantHelpers.ROLES.ACADEMIC_SECRETARY);
                }

                var coordinator = await _userService.Get(model.SecretaryId);

                career.AcademicSecretaryId = model.SecretaryId;

                await _userManager.AddToRoleAsync(coordinator, ConstantHelpers.ROLES.ACADEMIC_SECRETARY);
            }
            else
            {
                if (!string.IsNullOrEmpty(career.AcademicSecretaryId))
                {
                    var past_coordinator = await _userService.Get(career.AcademicSecretaryId);
                    if (past_coordinator != null)
                        await _userManager.RemoveFromRoleAsync(past_coordinator, ConstantHelpers.ROLES.ACADEMIC_SECRETARY);
                }
                career.AcademicSecretaryId = null;

            }

            //if (!string.IsNullOrEmpty(model.AcademicDepartmentDirectorId) && model.AcademicDepartmentDirectorId != Guid.Empty.ToString() && model.AcademicDepartmentDirectorId != "null")
            //{
            //    if (!string.IsNullOrEmpty(career.AcademicDepartmentDirectorId))
            //    {
            //        var past_coordinator = await _userService.Get(career.AcademicDepartmentDirectorId);
            //        if (past_coordinator != null)
            //            await _userManager.RemoveFromRoleAsync(past_coordinator, ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR);
            //    }

            //    var coordinator = await _userService.Get(model.AcademicDepartmentDirectorId);

            //    career.AcademicDepartmentDirectorId = model.AcademicDepartmentDirectorId;

            //    await _userManager.AddToRoleAsync(coordinator, ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR);
            //}
            //else
            //{
            //    if (!string.IsNullOrEmpty(career.AcademicDepartmentDirectorId))
            //    {
            //        var past_coordinator = await _userService.Get(career.AcademicDepartmentDirectorId);
            //        if (past_coordinator != null)
            //            await _userManager.RemoveFromRoleAsync(past_coordinator, ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR);
            //    }
            //    career.AcademicDepartmentDirectorId = null;

            //}

            if (!string.IsNullOrEmpty(model.CareerDirectorId) && model.CareerDirectorId != Guid.Empty.ToString() && model.CareerDirectorId != "null")
            {
                if (!string.IsNullOrEmpty(career.CareerDirectorId))
                {
                    var past_coordinator = await _userService.Get(career.CareerDirectorId);
                    if (past_coordinator != null)
                        await _userManager.RemoveFromRoleAsync(past_coordinator, ConstantHelpers.ROLES.CAREER_DIRECTOR);
                }

                var coordinator = await _userService.Get(model.CareerDirectorId);

                career.CareerDirectorId = model.CareerDirectorId;

                await _userManager.AddToRoleAsync(coordinator, ConstantHelpers.ROLES.CAREER_DIRECTOR);
            }
            else
            {
                if (!string.IsNullOrEmpty(career.CareerDirectorId))
                {
                    var past_coordinator = await _userService.Get(career.CareerDirectorId);
                    if (past_coordinator != null)
                        await _userManager.RemoveFromRoleAsync(past_coordinator, ConstantHelpers.ROLES.CAREER_DIRECTOR);
                }
                career.CareerDirectorId = null;
            }

            await _careerService.Update(career);

            return Ok();
        }
        [HttpGet("historial")]
        public async Task<IActionResult> GetHistory(Guid id)
        {
            var Histories = await _careerService.GetHistory(id);

            var filterRecords = Histories.Count;

            var result = new
            {
                draw = ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.DRAW_COUNTER,
                recordsTotal = filterRecords,
                recordsFiltered = filterRecords,
                data = Histories
            };

            return Ok(result);
        }

        /// <summary>
        /// Listado de carreras detallando sus autoridades
        /// </summary>
        /// <returns>Devuelve un archivo en formato EXCEL</returns>
        [HttpGet("get/excel")]
        public async Task<IActionResult> PrintExcelDataTable()
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                ActivityCreateHeaderRow(worksheet);
                try
                {
                    await LoadActivitiesPatternInformation(worksheet);
                }
                catch (Exception e)
                {
                    return BadRequest(e.Message);
                }

                worksheet.RangeUsed();

                Response.Cookies.Append("fileDownload", "true", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddHours(1) });

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Listado de Escuelas" + DateTime.Now.ToString("dd/MM") + ".xlsx");
                }
            }
        }
        protected static void ActivityCreateHeaderRow(IXLWorksheet worksheet)
        {
            const int position = 1;
            var column = 0;

            worksheet.Column(++column).Width = 5;
            SetHeaderRowStyle(worksheet, "#", column, 1);

            worksheet.Column(++column).Width = 30;
            SetHeaderRowStyle(worksheet, "ESCUELA PROFESIONAL", column, 1);

            worksheet.Column(++column).Width = 50;
            SetHeaderRowStyle(worksheet, "DIRECTOR DE ESCUELA", column, 1);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "DIRECTOR DE DEPARTAMENTO ACADÉMICO", column, 1);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "COORDINADOR ACADÉMICO", column, 1);

            worksheet.Column(++column).Width = 30;
            SetHeaderRowStyle(worksheet, "SECRETARIO DE DIRECCIÓN DE ESCUELA", column, 1);

            worksheet.SheetView.FreezeRows(position);
        }
        protected static void SetHeaderRowStyle(IXLWorksheet worksheet, string headerName, int column, int? position = 1)
        {
            var fillColor = XLColor.FromArgb(0x0c618c);
            var outsideBorderColor = XLColor.FromArgb(0x55acd8);
            var fontColor = XLColor.White;
            const XLBorderStyleValues outsideBorder = XLBorderStyleValues.Thin;
            const XLAlignmentHorizontalValues alignmentHorizontal = XLAlignmentHorizontalValues.Left;

            worksheet.Column(column).Style.Alignment.Horizontal = alignmentHorizontal;
            worksheet.Cell(position.Value, column).Value = headerName;
            worksheet.Cell(position.Value, column).Style.Font.Bold = true;
            worksheet.Cell(position.Value, column).Style.Font.FontColor = fontColor;
            worksheet.Cell(position.Value, column).Style.Fill.BackgroundColor = fillColor;
            worksheet.Cell(position.Value, column).Style.Border.OutsideBorder = outsideBorder;
            worksheet.Cell(position.Value, column).Style.Border.OutsideBorderColor = outsideBorderColor;
        }
        private async Task LoadActivitiesPatternInformation(IXLWorksheet worksheet)
        {
            var data = await _careerService.GetAllAsModelA();

            var newModel = data
                .Select(x =>
                new CareerModelAViewModel
                {
                    AcademicCoordinator = x.AcademicCoordinator,
                    CareerDirector = x.CareerDirector,
                    AcademicSecretary = x.AcademicSecretary,
                    AcademicDepartmentDirector = x.AcademicDepartmentDirector,
                    Name = x.Name
                })
                .ToList();

            var row = 2;
            const int Counter = 1;
            const int CAREER = 2;
            const int CAREER_DIRECTOR = 3;
            const int ACADEMIC_DEPARTAMENT_DIRECTOR = 4;
            const int ACADEMIC_COORDINATOR = 5;
            const int ACADEMIC_SECRETARY = 6;
            var countr = 1;
            if (data != null)
                foreach (var item in newModel)
                {
                    if (item != null)
                    {
                        SetInformationStyle(worksheet, row, Counter, (countr).ToString());
                        SetInformationStyle(worksheet, row, CAREER, item.Name);
                        SetInformationStyle(worksheet, row, CAREER_DIRECTOR, item.CareerDirector);
                        SetInformationStyle(worksheet, row, ACADEMIC_DEPARTAMENT_DIRECTOR, item.AcademicDepartmentDirector);
                        SetInformationStyle(worksheet, row, ACADEMIC_COORDINATOR, item.AcademicCoordinator);
                        SetInformationStyle(worksheet, row, ACADEMIC_SECRETARY, item.AcademicSecretary);
                        row++;
                        countr++;
                    }
                }
        }
        protected static void SetInformationStyle(IXLWorksheet worksheet, int row, int column, string data)
        {
            const XLBorderStyleValues outsideBorder = XLBorderStyleValues.Thin;
            var outsideBorderColor = XLColor.FromArgb(0x55acd8);

            worksheet.Cell(row, column).Value = data;
            worksheet.Cell(row, column).Style.Border.OutsideBorder = outsideBorder;
            worksheet.Cell(row, column).Style.Border.OutsideBorderColor = outsideBorderColor;
        }
    }
}
