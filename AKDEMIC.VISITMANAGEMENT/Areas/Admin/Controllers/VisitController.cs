using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.VisitManagement;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.VisitManagement.Interfaces;
using AKDEMIC.VISITMANAGEMENT.Areas.Admin.Models.Visit;
using AKDEMIC.VISITMANAGEMENT.Controllers;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace AKDEMIC.VISITMANAGEMENT.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin/visitas")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.VISIT_ADMINISTRATOR)]
    public class VisitController : BaseController
    {
        private readonly IVisitService _visitService;
        private readonly IVisitInformationService _visitInformationService;
        private readonly IDependencyService _dependencyService;
        private readonly IUserService _userService;
        private readonly IConverter _converter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IExternalUserService _externalUserService;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public VisitController(IDataTablesService dataTablesService,IVisitService visitService,
            IVisitInformationService visitInformationService,IDependencyService dependencyService,
            IUserService userService, IConverter converter, IViewRenderService viewRenderService,
            IExternalUserService externalUserService, IWebHostEnvironment hostingEnvironment) : base(dataTablesService)
        {
            _visitService = visitService;
            _visitInformationService = visitInformationService;
            _dependencyService = dependencyService;
            _userService = userService;
            _converter = converter;
            _viewRenderService = viewRenderService;
            _externalUserService = externalUserService;
            _hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(string search, Guid? dependencyId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _visitService.GetVisitDatatable(parameters,null,null,dependencyId,search);
            return Ok(result);
        }

        [HttpGet("registrar")]
        public IActionResult Add()
        {
            ViewBag.CurrentDateTime = DateTime.UtcNow.ToLocalDateTimeFormat();
            return View();
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Add(VisitViewModel model)
        {
            var visit = new Visit
            {
                VisitDate = ConvertHelpers.DatetimepickerToUtcDateTime(model.VisitDate),
                DependencyId = model.DependencyId,
                Reason = model.Reason,
                UserToVisitId = model.UserToVisitId,
            };

            var externalUser = await _externalUserService.GetByDni(model.Dni);

            if(externalUser != null)
            {
                if (!externalUser.Name.ToLower().Equals(model.Name.ToLower())) return BadRequest($"El visitante registrado con el numero de DNI {model.Dni} tiene 'Nombre' diferente.");
                if (!externalUser.MaternalSurname.ToLower().Equals(model.MaternalSurname.ToLower())) return BadRequest($"El visitante registrado con el numero de DNI {model.Dni} tiene 'Apellido Paterno' diferente.");
                if (!externalUser.PaternalSurname.ToLower().Equals(model.PaternalSurname.ToLower())) return BadRequest($"El visitante registrado con el numero de DNI {model.Dni} tiene 'Apellido Materno' diferente.");
                if (!externalUser.WorkPosition.ToLower().Equals(model.WorkPosition.ToLower()))
                {
                    var result = new { message = $"El visitante registrado con el numero de DNI {model.Dni} tiene 'Cargo' diferente." , canEditUser = true};
                    return BadRequest(result);
                }
            }
            else
            {
                externalUser = new ExternalUser
                {
                    Name = model.Name,
                    PaternalSurname = model.PaternalSurname,
                    MaternalSurname = model.MaternalSurname,
                    DocumentNumber = model.Dni,
                    WorkPosition = model.WorkPosition,
                };
            }

            visit.VisitorInformation= new VisitorInformation
            {
                Type = model.Type,
                CompanyRuc = model.Type == ConstantHelpers.VISITORINFORMATION_TYPE.COMPANY ? model.CompanyRUC : null,
                ExternalUser = externalUser
            };

            await _visitService.Insert(visit);
            return Ok();
        }

        [HttpGet("detalles")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var visit = await _visitService.Get(id);
            var visitInformation = await _visitInformationService.Get(visit.VisitorInformationId);
            var dependecy = await _dependencyService.Get(visit.DependencyId);
            var externalUser = await _externalUserService.Get(visitInformation.ExternalUserId.Value);
            var user = await _userService.Get(visit.UserToVisitId);

            var model = new VisitViewModel
            {
                VisitDate = visit.VisitDate.ToLocalDateTimeFormat(),
                CompanyRUC = visitInformation.CompanyRuc,
                DependencyName = dependecy.Name,
                Name = externalUser.Name,
                Dni = externalUser.DocumentNumber,
                MaternalSurname = externalUser.MaternalSurname,
                PaternalSurname = externalUser.PaternalSurname,
                Reason = visit.Reason,
                UserToVisitName = user.FullName,
                WorkPosition = externalUser.WorkPosition,
                Type = visitInformation.Type,
                Id = visit.Id
            };

            return View(model);
        }

        [HttpGet("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var visit = await _visitService.Get(id);
            var visitInformation = await _visitInformationService.Get(visit.VisitorInformationId);
            await _visitService.Delete(visit);
            await _visitInformationService.Delete(visitInformation);
            return Ok();
        }

        [HttpGet("buscar-usuario-externo")]
        public async Task<IActionResult> SearchExternalUser(string dni)
        {
            var externalUser = await _externalUserService.GetByDni(dni);
            if (externalUser is null)
            {
                var user = await _userService.GetReniecUserByDni(dni);

                if (user is null || string.IsNullOrEmpty(user.Name)) return BadRequest();

                externalUser = new ExternalUser
                {
                    DocumentNumber = dni,
                    Name = user.Name,
                    PaternalSurname = user.PaternalSurname,
                    MaternalSurname = user.MaternalSurname
                };
            }

            return Ok(externalUser);
        }

        [HttpGet("get-reporte-pdf")]
        public async Task<IActionResult> GetReportPdf()
        {
            var visits = await _visitService.GetAll();
            if (visits.Count() > 0) visits = visits.OrderByDescending(x => x.VisitDate);
            var model = new List<VisitPDFViewModel>();

            foreach (var item in visits)
            {
                var visitInformation = await _visitInformationService.Get(item.VisitorInformationId);
                var dependency = await _dependencyService.Get(item.DependencyId);
                var externalUser = await _externalUserService.Get(visitInformation.ExternalUserId.Value);
                var userToVisit = await _userService.Get(item.UserToVisitId);

                model.Add(new VisitPDFViewModel
                {
                    Dependency =dependency.Name,
                    ExternalUser = externalUser.RawFullName,
                    UserToVisit = userToVisit.FullName,
                    VisitDateTime = item.VisitDate.ToLocalDateTimeFormat()
                });
            }

            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Margins = new MarginSettings
                {
                    Bottom = 15,
                    Left = 12,
                    Right = 12,
                    Top = 12,
                },
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4
            };

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Admin/Views/Visit/ReportPDF.cshtml", model);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/visit/reportpdf.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8" ,UserStyleSheet=userStyleSheet}
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _converter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Reporte-Visitas.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
            //return View("/Areas/Admin/Views/Visit/ReportPDF.cshtml", model);
        }

        [HttpPost("actualizar-usuario-externo")]
        public async Task<IActionResult> UpdateExternalUser(ExternalUserViewModel model)
        {
            var externalUser = await _externalUserService.GetByDni(model.Dni);
            if (externalUser is null) return BadRequest($"No se encontró al usuario con Dni '{model.Dni}'");
            externalUser.WorkPosition = model.WorkPosition;
            await _externalUserService.Update(externalUser);
            return Ok();
        }
    }
}
