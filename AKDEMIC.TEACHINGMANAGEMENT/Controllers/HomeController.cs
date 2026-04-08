using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using AKDEMIC.TEACHINGMANAGEMENT.ViewModels.HomeViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AKDEMIC.TEACHINGMANAGEMENT.Controllers
{
    [Authorize]
    public class HomeController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserAnnouncementService _userAnnouncementService;
        private readonly IBeginningAnnouncementService _beginningAnnouncementService;
        private readonly ISyllabusTeacherService _syllabusTeacherService;
        private readonly ICourseService _courseService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly AkdemicContext _context;
        private readonly IConfigurationService _configurationService;
        private readonly ITermService _termService;

        public HomeController(
            IOptions<CloudStorageCredentials> storageCredentials,
            IHttpContextAccessor httpContextAccessor,
            IUserAnnouncementService userAnnouncementService,
            IBeginningAnnouncementService beginningAnnouncementService,
            UserManager<ApplicationUser> userManager,
            ISyllabusTeacherService syllabusTeacherService,
            ICourseService courseService,
            IWebHostEnvironment hostingEnvironment,
            AkdemicContext context,
            IConfigurationService configurationService,
            ITermService termService
            ) : base(userManager)
        {
            _storageCredentials = storageCredentials;
            _httpContextAccessor = httpContextAccessor;
            _userAnnouncementService = userAnnouncementService;
            _beginningAnnouncementService = beginningAnnouncementService;
            _syllabusTeacherService = syllabusTeacherService;
            _courseService = courseService;
            _hostingEnvironment = hostingEnvironment;
            _context = context;
            _configurationService = configurationService;
            _termService = termService;
        }
        /// <summary>
        /// Vista inicio del usuaruio
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var userannouncement = await _userAnnouncementService.GetActive(userId);
            var beginnings = await _beginningAnnouncementService.GetBeginningAnnouncements(ConstantHelpers.ANNOUNCEMENT.SYSTEM.TEACHING_MANAGEMENT, User);
            var term = await _termService.GetActiveTerm();


            var model = new HomeViewModel
            {
                UserAnnouncement = userannouncement,
                BeginningAnnouncements = beginnings
            };

            if (User.IsInRole(ConstantHelpers.ROLES.TEACHERS) && term != null)
            {
                var syllabus = await _syllabusTeacherService.GetSyllabusTeacher(term.Id, userId);
                if (syllabus != null)
                {
                    model.TeacherSyllabus = syllabus
                        .Where(x => !x.Status.HasValue || x.Status == ConstantHelpers.SYLLABUS_TEACHER.STATUS.IN_PROCESS)
                        .Select(x => new TeacherSyllabusViewModel
                        {
                            Code = x.Code,
                            Course = x.Course,
                            Curriculum = x.Curriculum
                        }).ToList();
                }

                var courses = await _courseService.GetQuantityCoursesAssigned(term.Id, userId);
                model.TeacherCourseQuantity = courses;
            }

            return View(model);
        }

        /// <summary>
        /// Vista de error en base al error 
        /// </summary>
        /// <param name="code">Código de error</param>
        /// <returns>Retorna la vista</returns>
        [AllowAnonymous]
        [Route("error/{code}")]
        public IActionResult Error(int code)
        {
            if (HttpContext.Request.Headers["x-requested-with"] == "XMLHttpRequest")
            {
                return new ObjectResult(ConvertHelpers.ErrorCodeToText(code));
            }

            return View();
        }

        /// <summary>
        /// Método para descargar un archivo
        /// </summary>
        /// <param name="path">Ruta del archivo</param>
        /// <returns>Retorna el archivo</returns>
        [AllowAnonymous]
        [HttpGet("imagenes/{*path}")]
        public async Task DownloadImage(string path)
        {
            using (MemoryStream mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDownload(mem, "", path);

                // Download file
                string fileName = Path.GetFileName(path);
                string text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";

                if (Path.GetExtension(fileName) == ".svg")
                    HttpContext.Response.ContentType = "image/svg+xml";

                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

        [AllowAnonymous]
        [HttpGet("img-login-sistema")]
        public async Task LoginBackgroundImage()
        {
            var path = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TeacherManagement.TM_LOGIN_BACKGROUND_IMAGE);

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
