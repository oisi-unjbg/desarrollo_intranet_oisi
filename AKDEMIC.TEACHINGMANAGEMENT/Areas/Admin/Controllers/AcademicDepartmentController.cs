using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.AcademicDepartmentViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/departamentos-academicos")]
    public class AcademicDepartmentController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IRoleService _roleService;
        private readonly IUserService _userService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IConverter _converter;
        private readonly IAcademicDepartmentService _academicDepartmentService;

        public AcademicDepartmentController(
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IWebHostEnvironment webHostEnvironment,
            IRoleService roleService,
            IUserService userService,
            IViewRenderService viewRenderService,
            IConverter converter,
            IAcademicDepartmentService academicDepartmentService
            )
        {
            _dataTablesService = dataTablesService;
            _userManager = userManager;
            _roleManager = roleManager;
            _webHostEnvironment = webHostEnvironment;
            _roleService = roleService;
            _userService = userService;
            _viewRenderService = viewRenderService;
            _converter = converter;
            _academicDepartmentService = academicDepartmentService;
        }

        public IActionResult Index()
            => View();

        /// <summary>
        /// Obtiene un listado de los departamentos académicos
        /// </summary>
        /// <param name="searchValue">Palabra clave para la búsqueda.</param>
        /// <returns>Retorna el listado de los departamentos academicos para usarse en tablas.</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string searchValue)
        {
            var paremeters = _dataTablesService.GetSentParameters();
            var result = await _academicDepartmentService.GetAcademicDeparmentDataTable(paremeters, null, null, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obitene los datos del Director del departamento académico y secretario de departamento académico
        /// </summary>
        /// <param name="academicDepartmentId">Id del departamento académico</param>
        /// <returns>Devuelve un objeto con los datos de las autoridades del departamento academico</returns>
        [HttpGet("get-info")]
        public async Task<IActionResult> GetInfo(Guid academicDepartmentId)
        {
            var entity = await _academicDepartmentService.Get(academicDepartmentId);
            var director = await _userService.Get(entity.AcademicDepartmentDirectorId);
            var secretary = await _userService.Get(entity.AcademicDepartmentSecretaryId);
            var coordinator = await _userService.Get(entity.AcademicDepartmentCoordinatorId);

            var directorData = new
            {
                id = director?.Id,
                text = director?.FullName
            };

            var secretaryData = new
            {
                id = secretary?.Id,
                text = secretary?.FullName
            };

            var coordinatorData = new
            {
                id = coordinator?.Id,
                text = coordinator?.FullName
            };

            var data = new
            {
                directorData,
                secretaryData,
                coordinatorData
            };

            return Ok(data);
        }

        /// <summary>
        /// Actualiza las autoriades del departamento academico (Director del departamento y secretario del departamento)
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Retorna un Ok</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(AcademicDepartmentViewModel model)
        {
            await _roleManager.CreateAsync(new ApplicationRole { Name = ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR });
            await _roleManager.CreateAsync(new ApplicationRole { Name = ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY });
            await _roleManager.CreateAsync(new ApplicationRole { Name = ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_GENERAL });
            await _roleManager.CreateAsync(new ApplicationRole { Name = ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_COORDINATOR });

            var entity = await _academicDepartmentService.Get(model.AcademicDepartmentId);

            var past_director = await _userService.Get(entity.AcademicDepartmentDirectorId);
            var past_secretary = await _userService.Get(entity.AcademicDepartmentSecretaryId);
            var past_coordinator = await _userService.Get(entity.AcademicDepartmentCoordinatorId);

            if (past_director != null)
                await _userManager.RemoveFromRoleAsync(past_director, ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR);

            if (past_secretary != null)
                await _userManager.RemoveFromRoleAsync(past_secretary, ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY);

            if (past_coordinator != null)
                await _userManager.RemoveFromRoleAsync(past_coordinator, ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_COORDINATOR);

            if (!string.IsNullOrEmpty(model.DirectorId))
            {
                var newDirector = await _userService.Get(model.DirectorId);
                await _userManager.AddToRoleAsync(newDirector, ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR);
            }

            if (!string.IsNullOrEmpty(model.SecretaryId))
            {
                var newSecretary = await _userService.Get(model.SecretaryId);
                await _userManager.AddToRoleAsync(newSecretary, ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY);
            }

            if (!string.IsNullOrEmpty(model.CoordinatorId))
            {
                var newCoordinator = await _userService.Get(model.CoordinatorId);
                await _userManager.AddToRoleAsync(newCoordinator, ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_COORDINATOR);
            }

            entity.AcademicDepartmentDirectorId = model.DirectorId;
            entity.AcademicDepartmentSecretaryId = model.SecretaryId;
            entity.AcademicDepartmentCoordinatorId = model.CoordinatorId;

            await _academicDepartmentService.Update(entity);
            return Ok();
        }

        /// <summary>
        /// Reporte de los departamentos academicos con sus autoridades
        /// </summary>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("get-reporte-excel")]
        public async Task<IActionResult> GetReportExcel()
        {
            var data = await _academicDepartmentService.GetDataList();
            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Facultad");
            dt.Columns.Add("Departamento Académico");
            dt.Columns.Add("Director");
            dt.Columns.Add("Coordinador");
            dt.Columns.Add("Secretario");

            foreach (var item in data)
                dt.Rows.Add(item.Faculty.Name, item.Name, item.AcademicDepartmentDirector.FullName, item.AcademicDepartmentCoordinator.FullName ,item.AcademicDepartmentSecretary.FullName);

            dt.AcceptChanges();

            //var img = Path.Combine(_webHostEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Listado de Departamentos Académicos.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Listado de Departamentos Académicos", null);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Reporte de los departamentos academicos con sus autoridades
        /// </summary>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("get-reporte-pdf")]
        public async Task<IActionResult> GetReportPDF()
        {
            var data = await _academicDepartmentService.GetDataList();
            var model = new ReportPDFViewModel
            {
                Img = Path.Combine(_webHostEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                Details = data.Select(x => new ReportDetailViewModel
                {
                    Secretary = x.AcademicDepartmentSecretary.FullName,
                    AcadedmicDepartment = x.Name,
                    Coordinator = x.AcademicDepartmentCoordinator.FullName,
                    Director = x.AcademicDepartmentDirector.FullName,
                    Faculty = x.Faculty.Name
                })
                .ToList()
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"DEPARTAMENTOS ACADÉMICOS"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/AcademicDepartment/ReportPDF.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = {
                        FontName = "Arial",
                        FontSize = 9,
                        Line = false,
                        Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                        Center = "",
                        Right = "Pag: [page]/[toPage]"
                }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _converter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }
    }
}
