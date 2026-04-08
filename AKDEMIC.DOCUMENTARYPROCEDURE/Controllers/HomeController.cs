using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Identity;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.HomeViewModels;
using System.IO;
using Microsoft.Extensions.Options;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using System.Collections.Generic;
using System.Linq;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using Microsoft.EntityFrameworkCore;
using System;
using Microsoft.AspNetCore.Hosting;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Controllers
{
    [Authorize]
    public class HomeController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IUserInternalProcedureService _userInternalProcedureService;
        private readonly IConfigurationService _configurationService;
        private readonly IDependencyService _dependencyService;

        public HomeController(AkdemicContext context, UserManager<ApplicationUser> userManager, IUserInternalProcedureService userInternalProcedureService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IWebHostEnvironment hostingEnvironment,
            IConfigurationService configurationService,
            IDependencyService dependencyService) : base(context, userManager)
        {
            _userInternalProcedureService = userInternalProcedureService;
            _storageCredentials = storageCredentials;
            _hostingEnvironment = hostingEnvironment;
            _configurationService = configurationService;
            _dependencyService = dependencyService;
        }

        /// <summary>
        /// Vista inicio
        /// </summary>
        /// <returns>Vista principal del controlador</returns>
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(user);
            var userInternalProcedureDependencies = await _userInternalProcedureService.GetUserInternalProcedureByDependencies();


            var values = await _configurationService.GetDataDictionary();

            var documentReceptionVirtual = await _configurationService.GetByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DOCUMENT_RECEPTION_VIRTUAL);

            if (documentReceptionVirtual == null)
                await _configurationService.Insert(new ENTITIES.Models.Configuration() { Key = CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DOCUMENT_RECEPTION_VIRTUAL, Value = "false" });

            var model = new HomeViewModel
            {
                UserInternalProcedureByDepedencies = userInternalProcedureDependencies
            };
            for (var i = 0; i < roles.Count; i++)
            {
                switch (roles[i])
                {
                    case ConstantHelpers.ROLES.OFFICE:
                        return RedirectToAction("Index", "UserInternalProcedure", new { area = "Dependency" });
                    default:
                        break;
                }
            }
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (hasDependency)
            {
                var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
                var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));

                var dependencies = await _context.UserDependencies
                    .Where(x => x.UserId == user.Id)
                    .Select(x => new Dependency
                    {
                        Id = x.DependencyId
                    }).ToListAsync();

                model.DocumentaryPendiing = await _context.UserInternalProcedures
                .Where(x => x.DependencyId == dependencyClaimId.Id)
                .Where(x => x.Status != ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.ARCHIVED && x.Status != ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.FINALIZED && x.Status != ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.NOT_APPLICABLE)
                .Where(x => x.UserId == null || x.UserId == user.Id)
                .CountAsync();

                model.DocumentaryPass = _context.UserInternalProcedures
                .Where(x => x.DependencyId == dependencyClaimId.Id)
                .Where(x => x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.ACCEPTED || x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DISPATCHED)
                .Where(x => x.FinishAt < DateTime.UtcNow)
                .Where(x => dependencies.Contains(x.Dependency) && x.UserId == null || x.UserId == user.Id).Count();

                model.DocumentaryDerived = _context.UserInternalProcedures
                .Where(x => x.InternalProcedure.DependencyId == dependencyClaimId.Id)
                .Where(x => x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DISPATCHED)
                .Where(x => x.InternalProcedure.UserId == user.Id).Count();

                model.DocumentaryArchived = _context.UserInternalProcedures
                .Where(x => x.DependencyId == dependencyClaimId.Id)
                .Where(x => x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.ARCHIVED)
                .Where(x => x.UserId == null || x.UserId == user.Id).Count();

                model.DocumentaryFinalized = _context.UserInternalProcedures
                .Where(x => x.DependencyId == dependencyClaimId.Id)
                .Where(x => x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.FINALIZED)
                .Where(x => x.UserId == null || x.UserId == user.Id).Count();

                var userProcedurePending = await _context.UserProcedures.Where(x => x.DependencyId == dependencyClaimId.Id && x.Status != ConstantHelpers.USER_PROCEDURES.STATUS.FINALIZED)
                    .Select(x => new
                    {
                        x.Id,
                        x.CreatedAt,
                        x.Procedure.Duration
                    })
                    .ToListAsync();

                model.DocumentaryTotality = _context.UserInternalProcedures
                .Where(x => x.DependencyId == dependencyClaimId.Id)
                .Where(x => x.UserId == null || x.UserId == user.Id).Count();


                model.TUPAPendingDocuments= userProcedurePending.Count();
                model.TUPADocumentPass= userProcedurePending.Where(x => (x.CreatedAt.Value - DateTime.UtcNow).TotalDays > x.Duration).Count();
                model.TUPADocumentFinalized = await _context.UserProcedures.Where(x => x.DependencyId == dependencyClaimId.Id && x.Status == ConstantHelpers.USER_PROCEDURES.STATUS.FINALIZED).CountAsync();
            }

            return View(model);
        }

        /// <summary>
        /// Reporte de los trámites internos creados agrupados por mes
        /// </summary>
        /// <returns>Objeto con los datos del reporte</returns>
        [HttpGet("chart")]
        public async Task<IActionResult> GetRequestByUserAndMonthChart()
        {
            var result = await _userInternalProcedureService.GetUserInternalProcedureReportByMonthChart();
            return Ok(result);
        }

        /// <summary>
        /// Reporte de los trámites internos creados agrupados por dependencia
        /// </summary>
        /// <returns>Objeto con los datos dedl reporte</returns>
        [HttpGet("chart2")]
        public async Task<IActionResult> GetDocumentaryByDependency()
        {
            var categories = new List<string>();
            var data = new List<int>();
            var userId = _userManager.GetUserId(User);
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == userId).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (!hasDependency)
                return Ok(new { categories, data });

            var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));

            var documentaryProcess = await _context.UserInternalProcedures.Where(x => x.DependencyId == dependencyClaimId.Id 
                                                                                        && x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DISPATCHED
                                                                                        && x.CreatedAt <= DateTime.UtcNow && x.CreatedAt > DateTime.UtcNow.AddMonths(-1).AddDays(-1)).ToListAsync();
            var documentaryAttend = await _context.UserInternalProcedures.Where(x => x.DependencyId == dependencyClaimId.Id 
                                                                                        && x.Status != ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DISPATCHED
                                                                                        && x.CreatedAt <= DateTime.UtcNow && x.CreatedAt > DateTime.UtcNow.AddMonths(-1).AddDays(-1)).ToListAsync();

            categories.Add("Recibidos");
            data.Add(documentaryProcess.Count);

            categories.Add("Atendidos");
            data.Add(documentaryAttend.Count);
            return Ok(new { categories, data });
        }

        /*public IActionResult About()
        {
            ViewData["Message"] = "Your application description page.";

            return View();
        }

        public IActionResult Contact()
        {
            ViewData["Message"] = "Your contact page.";

            return View();
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }*/

        /// <summary>
        /// Vista de error
        /// </summary>
        /// <param name="code">Código de error</param>
        /// <returns>Vista error</returns>
        [AllowAnonymous]
        [Route("error/{code}")]
        public IActionResult Error(int code)
        {
            // Get the details of the exception that occurred
            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

            if (exceptionFeature != null)
            {
                // Get which route the exception occurred at
                var routeWhereExceptionOccurred = exceptionFeature.Path;

                // Get the exception that occurred
                var exceptionThatOccurred = exceptionFeature.Error;

                // TODO: Do something with the exception
                // Log it with Serilog?
                // Send an e-mail, text, fax, or carrier pidgeon?  Maybe all of the above?
                // Whatever you do, be careful to catch any exceptions, otherwise you'll end up with a blank page and throwing a 500
            }

            // Valida si el request fue Ajax
            if (HttpContext.Request.Headers["x-requested-with"] == "XMLHttpRequest") return new ObjectResult(ConvertHelpers.ErrorCodeToText(code));

            return View();
        }

        [AllowAnonymous]
        [HttpGet("imagenes/{*path}")]
        public async Task DownloadImgService(string path)
        {
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                await storage.TryDownload(mem, "", path);

                // Download file
                var fileName = Path.GetFileName(path);
                var text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";

                if (Path.GetExtension(fileName) == ".svg")
                    HttpContext.Response.ContentType = "image/svg+xml";

                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

        [AllowAnonymous]
        [HttpGet("pdf/{*path}")]
        public async Task DownloadPdfService(string path)
        {
            //var fileName = Path.GetFileName(path).Normalize().Replace(' ', '_');
            //await GeneralHelpers.GetFileForDownload(HttpContext, _storageCredentials, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.SISCO, fileName);

            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                await storage.TryDownload(mem, "", path);

                var fileName = Path.GetFileName(path);
                // Download file
                //if (!string.IsNullOrEmpty(name))
                //    fileName = name;
                var text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

        [AllowAnonymous]
        [HttpGet("img-login-sistema")]
        public async Task LoginBackgroundImage()
        {
            var path = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.LOGIN_BACKGROUND_IMAGE);

            using (var mem = new MemoryStream())
            {
                if (string.IsNullOrEmpty(path))
                {
                    path = Path.Combine(_hostingEnvironment.WebRootPath, @"images/login/login.jpg");

                    using (var file = new FileStream(path, FileMode.Open))
                    {
                        await file.CopyToAsync(mem);
                    }
                }
                else
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    await storage.TryDownload(mem, "", path);
                }

                // Download file
                var fileName = Path.GetFileName(path);
                var text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }
    }
}
