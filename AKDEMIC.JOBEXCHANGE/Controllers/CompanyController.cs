using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.JOBEXCHANGE.Helpers;
using AKDEMIC.JOBEXCHANGE.Services.Email;
using AKDEMIC.JOBEXCHANGE.ViewModels.CompanyViewModels;
using AKDEMIC.REPOSITORY.Repositories.JobExchange.Templates;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.JOBEXCHANGE.Controllers
{
    [Authorize]
    [Route("directorio-de-empresas")]
    public class CompanyController : BaseController
    {
        private readonly AKDEMIC.JOBEXCHANGE.Services.Email.IEmailSender _emailSender;
        private readonly IConverter _converter;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ICompanyService _companyService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IFavoriteCompanyService _favoriteCompanyService;

        public CompanyController(
            ICompanyService companyService,
            UserManager<ApplicationUser> userManager,
            AKDEMIC.JOBEXCHANGE.Services.Email.IEmailSender emailSender,
            IConverter converter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment environment,
            IUserService userService,
            IFavoriteCompanyService favoriteCompanyService
        ) : base(userManager, userService)
        {
            _emailSender = emailSender;
            _hostingEnvironment = environment;
            _companyService = companyService;
            _converter = converter;
            _viewRenderService = viewRenderService;
            _favoriteCompanyService = favoriteCompanyService;
        }

        /// <summary>
        /// Obtiene la vista inicial del directorio de empresa
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var valid = await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.SUPERADMIN) || await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN);
            return View(valid);
        }

        /// <summary>
        /// Obtiene la lista de empresas
        /// </summary>
        /// <param name="start">Pagina de inicio</param>
        /// <param name="name">Nombre de la empresa</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpGet("list/{start}/{name?}")]
        public async Task<IActionResult> GetComapnies(int start, string name)
        {
            var user = await _userManager.GetUserAsync(User);

            var companies = await _companyService.GetAllWithIncludes();

            companies = companies.Where(x => x.User != null);

            if (!string.IsNullOrEmpty(name))
            {
                companies = companies.Where(x => x.User.Name == name);
            }

            var favortieCompanies = await _userService.GetAllFavoriteCompaniesFromUser(user.Id);

            var result = companies
                .Select(x => new
                {
                    id = x.Id,
                    name = x.User.Name,
                    description = x.Description,
                    size = x.CompanySize.Name,
                    type = x.Sector?.Description ?? "",
                    isUserFavorite = favortieCompanies.Any(y => y.CompanyId == x.Id)
                })
                .OrderBy(x => x.name)
                .ToList();

            int count = result.Count;
            var list = result.Skip(6 * start).Take(6);
            return Ok(new { list, count });
        }

        [HttpPost("cambiar-favoritos")]
        public async Task<IActionResult> ChangeFavorite(Guid companyId, bool isFavorite)
        {
            //Agrega o elimina de favoritos
            var user = await _userManager.GetUserAsync(User);
            var company = await _companyService.Get(companyId);

            if (user == null || company == null)
                return BadRequest("Sucedio un error");

            var favoriteCompanies = await _userService.GetAllFavoriteCompaniesFromUser(user.Id);

            var currentFavoriteCompany = favoriteCompanies.Where(x => x.CompanyId == company.Id && x.UserId == user.Id).FirstOrDefault();

            //La variable isFavorite, indicará a lo que va a cambiar, que seria lo inverso en la vista
            //Por ejemplo si esta marcado como favorito, al darle click es como quitarle el favorito
            //por lo que isFavorite deberia ser "false" y buscariamos eliminarlo de favoritos
            if (isFavorite)
            {
                if (currentFavoriteCompany == null)
                {
                    var favoriteCompany = new FavoriteCompany
                    {
                        CompanyId = company.Id,
                        UserId = user.Id
                    };

                    await _favoriteCompanyService.Insert(favoriteCompany);
                }
            }
            else
            {
                if (currentFavoriteCompany != null)
                {
                    await _favoriteCompanyService.Delete(currentFavoriteCompany);
                }

            }

            return Ok();

        }

        /// <summary>
        /// Obtiene el detalle de la empresa del directorio
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("detalle/{id}")]
        public IActionResult Detail()
        {
            return View();
        }

        /// <summary>
        /// Obtiene el detalle de una empresa
        /// </summary>
        /// <param name="id">Identificador de la empresa</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpGet("detalle/{id}/get")]
        public async Task<IActionResult> GetDetails(Guid id)
        {
            try
            {
                var result = await _companyService.CustomDetail(id);

                if (result == null)
                    return BadRequest("No se encontró la empresa.");
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest("Error al obtener la información.");
            }
        }

        /// <summary>
        /// Invita una empresa, envia un correo
        /// </summary>
        /// <param name="model">Modelo que contiene el correo de la empresa a invitar</param>
        /// <returns></returns>
        [HttpPost("invitar-empresa")]
        public async Task<IActionResult> InviteCompany(InviteCompanyViewModel model)
        {
            string callbackUrl = Url.Action("CompanyRegister", "Account", new { }, protocol: HttpContext.Request.Scheme);

            var url = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";
            try
            {
                await _emailSender.SendEmailCompanyRegisterRequestAsync(model.Email, url, callbackUrl);
                return Ok();
            }
            catch (Exception e)
            {

                return BadRequest(e.Message);
            }
        }

        [HttpGet("reporte-pdf")]
        public async Task<IActionResult> GetPdfReport()
        {
            var user = await _userManager.GetUserAsync(User);
            var isAdmin = await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.SUPERADMIN) || await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN);
            if (!isAdmin)
                return BadRequest("No tienes acceso a esta funcionalidad");

            //Solo aquellos activados
            var companies = await _companyService.GetAllCompanyTemplateData(false);

            var model = new CompanyReportPdf
            {
                ImageLogo = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                HeaderText = "",
            };

            model.Companies = companies;


            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE DIRECTORIO DE EMPRESAS"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Company/ReportPdf.cshtml", model);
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

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "directorioempresas.pdf");
        }

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> GetExcelReport()
        {
            var user = await _userManager.GetUserAsync(User);
            var isAdmin = await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.SUPERADMIN) || await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN);

            if (!isAdmin)
                return BadRequest("No tienes acceso a esta funcionalidad");

            var dt = new DataTable();

            //Solo aquellos activados
            var companies = await _companyService.GetAllCompanyTemplateData(false);

            dt.TableName = "Empresas";

            dt.Columns.Add("Ruc");
            dt.Columns.Add("Empresa");
            dt.Columns.Add("Telefono");
            dt.Columns.Add("Correo");
            dt.Columns.Add("Tamaño");
            dt.Columns.Add("Tipo");
            dt.Columns.Add("Sector");

            foreach (var item in companies)
            {
                dt.Rows.Add(item.Ruc, item.FullName, item.PhoneNumber, item.Email, item.CompanySizeName, item.CompanyTypeName, item.SectorName);
            }
            dt.AcceptChanges();
            string fileName = "reporte-empresas.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
