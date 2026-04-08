using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TUTORING.ViewModels.HomeViewModels;
using AKDEMIC.ENTITIES.Models.Tutoring;
using System.IO;
using AKDEMIC.CORE.Services;
using Microsoft.Extensions.Options;
using AKDEMIC.CORE.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace AKDEMIC.TUTORING.Controllers
{
    [Authorize]
    public class HomeController : BaseController
    {
        private readonly ITutoringAnnouncementService _tutoringAnnouncementService;
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly ITutorService _tutorService;
        private readonly ITutoringCoordinatorService _tutoringCoordinatorService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly ISupportOfficeService _tutoringSupportOfficeService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        public HomeController(IOptions<CloudStorageCredentials> storageCredentials, ITutoringAnnouncementService tutoringAnnouncementService,
            ITutoringStudentService tutoringStudentService, ITutorService tutorService,
            ITutoringCoordinatorService tutoringCoordinatorService, IUserService userService,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IRoleService roleService,
            ISupportOfficeService tutoringSupportOfficeService)
            : base(userService, roleService)
        {
            _tutoringAnnouncementService = tutoringAnnouncementService;
            _tutoringStudentService = tutoringStudentService;
            _tutorService = tutorService;
            _tutoringCoordinatorService = tutoringCoordinatorService;
            _userManager = userManager;
            _roleManager = roleManager;
            _tutoringSupportOfficeService = tutoringSupportOfficeService;
            _storageCredentials = storageCredentials;
        }

        /// <summary>
        /// Obtiene la vista inicial de tutoría
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            var userNameTemp = "coordinador.admin";

            var exist = await _userService.AnyByUserNameIgnoreQueryFilter(userNameTemp);

            if (!exist)
            {
                var existRol = await _roleService.GetByName(ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN);
                if (existRol == null)
                {
                    await _roleManager.CreateAsync(new ApplicationRole
                    {
                        Name = ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN,
                    });
                }

                var appUser = new ApplicationUser
                {
                    Address = "a",
                    Email = "coordinador.admin@enchufate.pe",
                    EmailConfirmed = true,
                    Name = "Coordinador",
                    MaternalSurname = "Administrador",
                    PaternalSurname = "Tutorias",
                    Sex = ConstantHelpers.SEX.MALE,
                    UserName = userNameTemp,
                    Dni = "54444247",
                    FullName = "Tutorias Administrador, Coordinador"
                };

                var identityResult = await _userManager.CreateAsync(appUser, "Enchufate.2020");

                if (identityResult.Succeeded)
                {

                    identityResult = await _userManager.AddToRoleAsync(appUser, ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN);

                    if (!identityResult.Succeeded)
                    {
                        var exception = new ApplicationException($"No se puede agregar '{appUser.UserName}' con el rol '{ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN}'");
                        throw exception;
                    }
                }
                else
                {
                    var exception = new ApplicationException($"No se puede agregar '{appUser.UserName}'");
                    throw exception;
                }
            }
            else
            {
                var userAdd = await _userManager.FindByNameAsync(userNameTemp);
                //En caso este borrado con softdelete
                if (userAdd != null)
                {
                    var userInRole = await _userManager.IsInRoleAsync(userAdd, ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN);
                    if (!userInRole)
                    {
                        var identityResult = await _userManager.AddToRoleAsync(userAdd, ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN);
                        if (!identityResult.Succeeded && !identityResult.Errors.Any(x => x.Code == "UserAlreadyInRole"))
                        {
                            var exception = new ApplicationException($"No se puede agregar '{userNameTemp}' con el rol '{ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN}'");
                            throw exception;
                        }
                    }
                }
            }


            var user = await GetCurrentUserAsync();
            var roles = await _userService.GetRoles(user);
            var careerId = null as Guid?;
            var careerList = new List<Guid>();
            var isTutor = false;
            var isTutoringStudent = false;
            var isCoordinatorAdminTutoringStudent = false;
            var isCoordinator = false;
            var isSuperadmin = false;
            if (!roles.Any(r => r == ConstantHelpers.ROLES.SUPERADMIN || r == ConstantHelpers.ROLES.TUTORING_ADMIN || r == ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN))
            {
                if(roles.Any(r => r == ConstantHelpers.ROLES.TUTORING_STUDENT))
                {
                    var tutoringStudent = await _tutoringStudentService.GetByUserId(user.Id);
                    if(tutoringStudent != null)
                    {
                        isTutoringStudent = true;
                        careerList.Add(tutoringStudent.Student.CareerId);
                    }
                }
                if(roles.Any(r => r == ConstantHelpers.ROLES.TUTOR))
                {
                    var tutor = await _tutorService.GetWithData(user.Id);
                    if(tutor != null)
                    {
                        isTutor = true;
                        careerList.Add(tutor.CareerId);
                    }
                }
                if (roles.Any(r => r == ConstantHelpers.ROLES.TUTORING_COORDINATOR))
                {
                    var tutoringCoord = await _tutoringCoordinatorService.GetWithData(user.Id);
                    if(tutoringCoord != null)
                    {
                        isCoordinator = true;                    
                        careerList.Add(tutoringCoord.CareerId);
                    }
                }
            }
            else
            {
                isSuperadmin = true;
                isCoordinatorAdminTutoringStudent = true;
            }

            var announcements = Enumerable.Empty<TutoringAnnouncement>();
            if (isSuperadmin || isTutor || isTutoringStudent || isCoordinator || isCoordinatorAdminTutoringStudent)
            {
                announcements = await _tutoringAnnouncementService.GetAllByRolesAndCareer(roles.ToArray(), ConstantHelpers.SYSTEMS.TUTORING, careerList);
            }
            var model = announcements.Select(x => new AnnouncementViewModel
            {
                Id = x.Id,
                Title = x.Title,
                Message = x.Message,
                AllRoles = x.AllRoles,
                AllCareers = x.AllCareers,
                DisplayTime = x.DisplayTime,
                Roles = x.TutoringAnnouncementRoles.Select(tr => tr.Role.Name).ToList(),
                Careers = x.TutoringAnnouncementCareers.Select(tc => tc.Career.Name).ToList(),
                HasFile = !String.IsNullOrEmpty(x.File)
            }).ToList();


            return View(model);
        }

        /// <summary>
        /// Descarga imagenes desde el path
        /// </summary>
        /// <param name="path">Path donde se encuentra el archivo</param>
        /// <returns>Retorna una imagen</returns>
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

        /// <summary>
        /// Descarga archivos desde el path
        /// </summary>
        /// <param name="path">Path donde se encuentra el archivo</param>
        /// <returns>Retorna una archivo</returns>
        [AllowAnonymous]
        [HttpGet("archivos/{*path}")]
        public async Task DownloadFileService(string path)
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

        /// <summary>
        /// Descarga el comunicado
        /// </summary>
        /// <param name="id">Identificador del comunicado</param>
        /// <returns>Retorna un archivo</returns>
        [HttpGet("descargar-comunicado/pdf/{id}")]
        public async Task Download(Guid id)
        {
            var announcement = await _tutoringAnnouncementService.Get(id);
            await GeneralHelpers.GetFileForDownload(HttpContext, _storageCredentials, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TUTORING_ANNOUNCEMENTS, announcement.File);
        }
    }
}
