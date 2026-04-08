using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.ADMISSION.ViewModels;
using AKDEMIC.ADMISSION.ViewModels.HomeViewModels;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.WEBSERVICE.Services.Chat.Methods;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Controllers
{
    [Authorize]
    public class HomeController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IPostulantService _postulantService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IApplicationTermService _applicationTermService;

        public HomeController(
            IOptions<CloudStorageCredentials> storageCredentials,
            IConfigurationService configurationService,
            IPostulantService postulantService,
            IWebHostEnvironment hostingEnvironment,
            IApplicationTermService applicationTermService,
            UserManager<ApplicationUser> userManager) : base(userManager, configurationService)
        {
            _storageCredentials = storageCredentials;
            _postulantService = postulantService;
            _hostingEnvironment = hostingEnvironment;
            _applicationTermService = applicationTermService;
        }

        /// <summary>
        /// Obtiene la vista inicial de Home
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        /// <summary>
        /// Descarga un archivo dependiendo del path
        /// </summary>
        /// <param name="path">Path donde se encuentra el archivo almacenado</param>
        /// <returns>Retorna un archivo</returns>
        [AllowAnonymous]
        [HttpGet("imagenes/{*path}")]
        public async Task DownloadImage(string path)
        {
            using (var mem = new MemoryStream())
            {
                //var folderForUserImages = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES));

                var storage = new CloudStorageService(_storageCredentials);

                //if (folderForUserImages)
                //{
                //    var yearFolder = DateTime.Today.Year.ToString();
                //    path = Path.Combine(ConstantHelpers.GENERAL.FileStorage.PATH, yearFolder, path);
                //}

                await storage.TryDownload(mem, "", path/*, folderForUserImages*/);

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

        /// <summary>
        /// obtiene las postulaciones diarias
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [Route("postulacionesdiarias")]
        public async Task<IActionResult> GetDailyPostlants()
        {
            var labels = new List<string>();
            var data = new List<int>();

            var postulants = await _postulantService.GetAllPostulants();
            for (var i = 1; i <= 10; ++i)
            {
                var date = DateTime.UtcNow.AddDays(-10 + i);
                var dateText = date.ToLocalDateFormat();
                labels.Add(dateText);
                var count = postulants.Count(x => x.RegisterDate.ToLocalDateFormat() == dateText);
                data.Add(count);
            }
            return Ok(new { labels, data });
        }

        /// <summary>
        /// obtiene las escuelas profesionales con la mayoria de postulantes, por periodo de aplicación activo
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [Route("topcarreras")]
        public async Task<IActionResult> TopCareers()
        {
            var currentApplicationTerm = await _applicationTermService.GetActiveTerm();
            if (currentApplicationTerm == null)
            {
                currentApplicationTerm = await _applicationTermService.GetLastTerm();
                if (currentApplicationTerm == null)
                {
                    currentApplicationTerm = new ApplicationTerm()
                    {
                        StartDate = DateTime.UtcNow
                    };
                }
            }

            var postulants = (await _postulantService.GetAllPostulantsWithDataInclude(Guid.Empty, currentApplicationTerm.Id))
                .Where(x => x.RegisterDate > currentApplicationTerm.StartDate)
                .GroupBy(x => new { x.Career.Name, faculty = x.Career.Faculty.Name })
                .Select(x => new TopCareersViewModel
                {
                    Name = x.Key.Name,
                    Number = x.Count(),
                    Faculty = x.Key.faculty
                })
                .OrderByDescending(x => x.Number)
                .Take(3)
                .ToList();

            return Ok(postulants);
        }

        /// <summary>
        /// Obtiene una lista de los medios popular de admisión
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [Route("mediospopulares")]
        public async Task<IActionResult> PopularBroadcastMedium()
        {
            var currentApplicationTerm = await _applicationTermService.GetActiveTerm();
            if (currentApplicationTerm == null)
            {
                currentApplicationTerm = await _applicationTermService.GetLastTerm();
                if (currentApplicationTerm == null)
                {
                    currentApplicationTerm = new ApplicationTerm()
                    {
                        StartDate = DateTime.UtcNow
                    };
                }
            }

            var labels = new string[] { "Internet", "Redes Sociales", "Familia/amigos", "Otro" };
            var data = new List<int>
            {
                await _postulantService.CountByDateAndBroadcastMedium(currentApplicationTerm.StartDate,ConstantHelpers.BROADCAST_MEDIUM.INTERNET),
                await _postulantService.CountByDateAndBroadcastMedium(currentApplicationTerm.StartDate,ConstantHelpers.BROADCAST_MEDIUM.SOCIAL_NETWORKS),
                await _postulantService.CountByDateAndBroadcastMedium(currentApplicationTerm.StartDate,ConstantHelpers.BROADCAST_MEDIUM.FAMILY_AND_FRIENDS),
                await _postulantService.CountByDateAndBroadcastMedium(currentApplicationTerm.StartDate,ConstantHelpers.BROADCAST_MEDIUM.OTHER),
            };

            return Ok(new { labels, data });
        }

        /// <summary>
        /// Descarga un archivo dependiendo del path
        /// </summary>
        /// <param name="path">Path donde se encuentra el archivo almacenado</param>
        /// <returns>Retorna un archivo</returns>
        [AllowAnonymous]
        [HttpGet("documentos/{*path}")]
        public async Task DownloadFile(string path)
        {
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                await storage.TryDownload(mem, "", path);

                // Download file
                var fileName = Path.GetFileName(path);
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
            var path = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.ADM_LOGIN_BACKGROUND_IMAGE);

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
