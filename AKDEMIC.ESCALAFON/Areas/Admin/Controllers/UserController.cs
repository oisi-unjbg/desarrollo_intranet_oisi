using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.UserViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using Microsoft.Extensions.Localization;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using System.Reflection.Metadata;
using System.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;
using AKDEMIC.SERVICE.Services.Generals.Implementations;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/usuarios")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    public class UserController : BaseController
    {
        private readonly IStringLocalizer<UserController> _localizer;
        private readonly IRoleService _roleService;
        private readonly IUserDependencyService _userDependencyService;
        private readonly IRandomPasswordService _randomPasswordService;
        private readonly IEmailSender _emailSender;
        private readonly ITeacherService _teacherService;
        private readonly IWorkerLaborInformationService _workerLaborInformationService;
        private readonly IUserRoleService _userRoleService;
        private readonly IConfigurationService _configurationService;

        public UserController(
            IStringLocalizer<UserController> localizer,
            IRoleService roleService,
            IUserDependencyService userDependencyService,
            IRandomPasswordService randomPasswordService,
            IWorkerLaborInformationService workerLaborInformationService,
            IEmailSender emailSender,
            IStringLocalizer<SharedResource> sharedLocalizer,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IOptions<CloudStorageCredentials> storageCredentials,
            IUserService userService,
            ITeacherService teacherService,
            IUserRoleService userRoleService,
            IDataTablesService dataTablesService,
            IConfiguration configuration,
            IConfigurationService configurationService
        ) : base(sharedLocalizer, userManager, roleManager, storageCredentials, dataTablesService, userService, configuration)
        {
            _localizer = localizer;
            _roleService = roleService;
            _userDependencyService = userDependencyService;
            _randomPasswordService = randomPasswordService;
            _workerLaborInformationService = workerLaborInformationService;
            _emailSender = emailSender;
            _teacherService = teacherService;
            _userRoleService = userRoleService;
            _configurationService = configurationService;
        }

        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene la informacion de los Usuarios
        /// </summary>
        /// <param name="state">Filtro de estado</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Devuelve un objeto con la información filtrada de lso usuarios</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetApplicationUsers(int state, string search = null, int userType = -1)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            int? userState = null;
            int? userTypeValue = null;
            if (state != -1) userState = state;
            if (userType != -1) userTypeValue = userType;

            var result = await _userService.GetScaleIgnoreQueryFilterUsersDatatable(sentParameters, userState, search, userTypeValue);

            return Ok(result);
        }

        [HttpGet("crear")]
        public async Task<IActionResult> Add()
        {
            var pideIntegrated = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.PIDE_INTEGRATED));
            ViewData.Add("pide", pideIntegrated);
            return View();
        }

        /// <summary>
        /// Valida si el usuario existe o no
        /// </summary>
        /// <param name="userName">Usuario</param>
        /// <returns>Devuelve si encontro o no el usuario</returns>
        [HttpPost("{username}/validar")]
        public async Task<IActionResult> Validate(string userName)
        {
            if (await _userService.AnyByUserNameIgnoreQueryFilter(userName))
                return Ok(false);
            else
                return Ok(true);
        }

        /// <summary>
        /// Crea un nuevo usuario
        /// </summary>
        /// <param name="viewModel">Modelo para el nuevo usuario</param>
        /// <returns></returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Add(UserViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            if (await _userService.AnyByUserNameIgnoreQueryFilter(viewModel.Dni))
            {
                return BadRequest("Ya existe un usuario con ese DNI");
            }
            else
            {
                viewModel.UserName = viewModel.Dni;
            }

            if (viewModel.State == 0)
                return BadRequest("Debe seleccionar especificar el estado del usuario");

            var user = new ApplicationUser();
            FillApplicationUser(ref user, viewModel);
            var newPassword = _randomPasswordService.GeneratePassword();
            var identityResult = await _userManager.CreateAsync(user, newPassword);

            if (!identityResult.Succeeded)
                return BadRequest(GetProcessErrorResourceMessage());

            await Save(viewModel, user);

            try
            {
                var systemUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";
                string projectName = ConstantHelpers.Project.NAME;
                _emailSender.SendEmailNotificationNewUser(viewModel.Email, systemUrl, projectName, viewModel.Dni, newPassword);
            }
            catch (Exception e)
            {
                ShowSuccessToastMessage("Se ha creado el Usuario, pero no se ha enviado el correo de Bienvenida");
                return Ok(new { id = user.Id });
            }

            ShowSuccessToastMessage();
            return Ok(new { id = user.Id });
        }

        /// <summary>
        /// Obtiene el detalle de un usuario para editarlo
        /// </summary>
        /// <param name="id">Identificador del Usuario</param>
        /// <returns>Devuelve una vista con el detalle del usuario</returns>
        [HttpGet("{id}/editar")]
        public async Task<IActionResult> Edit(string id)
        {
            try
            {
                var user = await _userService.GetIgnoreQueryFilter(id);

                if (user == null)
                {
                    ShowErrorToastMessage();
                    return RedirectToAction("Index");
                }

                var personalInformation = await _workerLaborInformationService.GetByUserId(id);

                var teacher = await _teacherService.GetIgnoreQueryFilter(id);

                var viewModel = new UserViewModel
                {
                    Id = user.Id,
                    Email = user.Email,
                    UserName = user.UserName,
                    PaternalSurname = user.PaternalSurname,
                    MaternalSurname = user.MaternalSurname,
                    Name = user.Name,
                    Sex = user.Sex,
                    Dni = user.Dni,
                    PhoneNumber = user.PhoneNumber,
                    PhoneNumber2 = user.PhoneNumber2,
                    IsActive = user.IsActive,
                    PictureUrl = user.Picture,
                    LaborRegime = personalInformation == null ? null : personalInformation.WorkerLaborRegimeId,
                    LaborCondition = personalInformation == null ? null : personalInformation.WorkerLaborConditionId,
                    LaborCategory = personalInformation == null ? null : personalInformation.WorkerLaborCategoryId,
                    AcademicDepartmentId = teacher == null ? null : teacher.AcademicDepartmentId,
                    Dedication = teacher == null ? null : teacher.TeacherDedicationId,
                    State = user.State
                };

                if (user.DeletedAt != null && user.DeletedBy != null) ViewBag.Deleted = 1;

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Index");
            }
        }

        [HttpGet("{dni}/buscar")]
        public async Task<IActionResult> Search(string dni)
        {

            if (!string.IsNullOrEmpty(dni) && dni.Length != 8)
                return BadRequest("ingrese un dni valido");

            var pideIntegrated = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.PIDE_INTEGRATED));

            if (!pideIntegrated)
                return BadRequest("No cuenta con la integración del PIDE");

            var dniCredential = _configuration.GetSection("PideCredentials")?["DniCredentials"];
            var rucCredential = _configuration.GetSection("PideCredentials")?["RucCredentials"];
            var passwordCredential = _configuration.GetSection("PideCredentials")?["AccessCredentials"];

            var userInfo = await _userService.GetReniecUserByDniAndCredentials(dni, dniCredential, rucCredential, passwordCredential);

            return Ok(userInfo);
        }

        /// <summary>
        /// Edita un usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="viewModel">Model del usuario a editar</param>
        /// <returns></returns>
        [HttpPost("{id}/editar")]
        public async Task<IActionResult> Edit(string id, UserViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(GetValidationMessage(ModelState));

                var user = await _userService.GetIgnoreQueryFilter(id);

                if (user == null)
                {
                    ErrorToastMessage(GetRecordNotFoundMessage());
                    return RedirectToAction("Index");
                }

                user.Email = viewModel.Email;
                user.NormalizedEmail = viewModel.Email.ToUpper();
                user.Name = viewModel.Name;
                user.MaternalSurname = viewModel.MaternalSurname;
                user.PaternalSurname = viewModel.PaternalSurname;
                user.Sex = viewModel.Sex;
                user.Dni = viewModel.Dni;
                user.PhoneNumber = viewModel.PhoneNumber;
                user.PhoneNumber2 = viewModel.PhoneNumber2;
                user.FullName = $"{viewModel.PaternalSurname} {viewModel.MaternalSurname} {viewModel.Name}";


                var identityResult = await _userManager.UpdateAsync(user);

                if (!identityResult.Succeeded)
                    return BadRequest(GetProcessErrorResourceMessage());


                await Save(viewModel, user);

                return Ok();
            }
            catch (Exception)
            {
                return BadRequest(GetProcessErrorResourceMessage());
            }
        }

        /// <summary>
        /// Funcion privada que sirve para guardar/editar un usuario
        /// </summary>
        /// <param name="viewModel">Modelo del usuario que viene de la vista</param>
        /// <param name="user">Usuario de la base de datos</param>
        /// <returns></returns>
        [NonAction]
        private async Task Save(UserViewModel viewModel, ApplicationUser user)
        {
            var userRolesEntity = await _roleService.GetAllById(viewModel.SelectedRoles);
            var userRoles = userRolesEntity.Select(x => x.Name).ToArray();
            await _userManager.RemoveFromRolesAsync(user, await _userManager.GetRolesAsync(user));
            await _userManager.AddToRolesAsync(user, userRoles);

            var isTeacher = await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.TEACHERS);
            var teacher = await _teacherService.GetIgnoreQueryFilter(user.Id);

            var workerLaborInformation = await _workerLaborInformationService.GetByUserId(user.Id);

            if (workerLaborInformation == null)
            {
                await _workerLaborInformationService.Add(new WorkerLaborInformation
                {
                    WorkerLaborRegimeId = viewModel.LaborRegime,
                    WorkerLaborConditionId = viewModel.LaborCondition,
                    WorkerLaborCategoryId = viewModel.LaborCategory,
                    UserId = user.Id
                });
            }
            else
            {
                workerLaborInformation.WorkerLaborRegimeId = viewModel.LaborRegime;
                workerLaborInformation.WorkerLaborConditionId = viewModel.LaborCondition;
                workerLaborInformation.WorkerLaborCategoryId = viewModel.LaborCategory;
            }

            var userDependencies = await _userDependencyService.GetUserDependencies(user.Id);

            if(userDependencies.Count > 0)  _userDependencyService.RemoveRange(userDependencies);

            if (viewModel.Dependencies != null)
            {
                foreach (var dependency in viewModel.Dependencies)
                {
                    _ = await _userDependencyService.Add(new UserDependency
                    {
                        DependencyId = dependency,
                        UserId = user.Id
                    });
                }
            }

            if (isTeacher)
            {
                user.Type = ConstantHelpers.USER_TYPES.TEACHER;

                if (teacher == null)
                {
                    teacher = new Teacher
                    {
                        AcademicDepartmentId = viewModel.AcademicDepartmentId,
                        UserId = user.Id,
                        Status = ConstantHelpers.STATES.ACTIVE,
                        TeacherDedicationId = viewModel.Dedication,
                    };
                    await _teacherService.InsertAsync(teacher);
                }
                else
                {
                    teacher.AcademicDepartmentId = viewModel.AcademicDepartmentId;
                    teacher.DeletedAt = null;
                    teacher.DeletedBy = null;
                    teacher.TeacherDedicationId = viewModel.Dedication;
                    teacher.Status = ConstantHelpers.STATES.ACTIVE;
                }
            }
            else
            {
                if (user.Type == ConstantHelpers.USER_TYPES.NOT_ASIGNED)
                    user.Type = ConstantHelpers.USER_TYPES.ADMINISTRATIVE;

                if (teacher != null)
                {
                    teacher.Status = ConstantHelpers.STATES.INACTIVE;
                }

            }

            if (viewModel.Picture != null)
            {
                var storage = new CloudStorageService(_storageCredentials);

                if (!string.IsNullOrEmpty(user.Picture))
                    await storage.TryDelete(user.Picture, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE);

                user.Picture = await storage.UploadFile(viewModel.Picture.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE, 
                    Path.GetExtension(viewModel.Picture.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.SCALE);
            }

            if (viewModel.Picture == null && viewModel.PictureBase64Pide != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                var reniecPicture = Convert.FromBase64String(viewModel.PictureBase64Pide);

                using (var stream = new MemoryStream(reniecPicture))
                {
                    user.Picture = await storage.UploadFile(stream, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE,
                        System.IO.Path.GetExtension(".png"), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.SCALE);
                }
            }

            user.State = viewModel.State;

            if (viewModel.State == ConstantHelpers.USER_STATES.ACTIVE || viewModel.State == ConstantHelpers.USER_STATES.TEMPORARY)
            {
                user.IsActive = true;
                user.DeletedBy = null;
                user.DeletedAt = null;
            }
            else if (viewModel.State == ConstantHelpers.USER_STATES.INACTIVE)
            {
                user.IsActive = false;
            }


            await _userManager.UpdateAsync(user);

            if (teacher != null && teacher.DeletedAt == null)
                await _teacherService.UpdateAsync(teacher);
        }

        /// <summary>
        /// Edita los campos del usuario
        /// </summary>
        /// <param name="user">Usuario que editaremos</param>
        /// <param name="model">Modelo que contiene los datos para editar</param>
        [NonAction]
        private static void FillApplicationUser(ref ApplicationUser user, UserViewModel model)
        {
            user.Email = model.Email;
            user.NormalizedEmail = model.Email.ToUpper();
            user.UserName = model.UserName;
            user.NormalizedUserName = model.UserName.ToUpper();
            user.Name = model.Name;
            user.MaternalSurname = model.MaternalSurname;
            user.PaternalSurname = model.PaternalSurname;
            user.Sex = model.Sex;
            user.Dni = model.Dni;
            user.PhoneNumber = model.PhoneNumber;
            user.PhoneNumber2 = model.PhoneNumber2;
            user.FullName = $"{model.PaternalSurname} {model.MaternalSurname} {model.Name}";
            user.State = model.State;
        }

        /// <summary>
        /// Obtiene la informacion de los select para mostrar en el detalle de un usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/informacion")]
        public async Task<IActionResult> UserInformation(string id)
        {
            var result = await _workerLaborInformationService.GetUserDetailInformation(id);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la informacion para mostrar en el detalle de un usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Detail(string id)
        {
            try
            {
                var user = await _userService.GetIgnoreQueryFilter(id);

                if (user == null)
                {
                    ShowErrorToastMessage();
                    return RedirectToAction("Index");
                }

                var teacher = await _teacherService.GetByUserId(user.Id);

                var viewModel = new UserViewModel
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    PaternalSurname = user.PaternalSurname,
                    MaternalSurname = user.MaternalSurname,
                    Name = user.Name,
                    Sex = user.Sex,
                    Dni = user.Dni,
                    PhoneNumber = user.PhoneNumber,
                    PhoneNumber2 = user.PhoneNumber2,
                    PictureUrl = user.Picture,
                    State = user.State
                };

                if(teacher != null)
                {
                    viewModel.AcademicDepartmentId = teacher.AcademicDepartmentId;
                    viewModel.Dedication = teacher.TeacherDedicationId;
                }

                if (user.DeletedAt != null && user.DeletedBy != null) ViewBag.Deleted = 1;


                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Dependencias del usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/dependencias/get")]
        public async Task<IActionResult> GetUserDependencies(string id)
        {
            var user = await _userService.GetIgnoreQueryFilter(id);

            if (user == null)
                return BadRequest(GetRecordNotFoundMessage());


            var userDependencies = await _userDependencyService.GetUserDependencies(user.Id);

            var result = userDependencies.Select(x => new
            {
                id = x.DependencyId,
                text = x.Dependency.Name
            }).ToList();

            return Ok(new { items = result });

        }

        /// <summary>
        /// Roles del usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/roles/get")]
        public async Task<IActionResult> GetUserRoles(string id)
        {
            try
            {
                var user = await _userService.GetIgnoreQueryFilter(id);

                if (user == null)
                    return BadRequest(GetRecordNotFoundMessage());

                var userRoleNames = await _userManager.GetRolesAsync(user);

                var roles = await _roleService.GetAllByName(userRoleNames);

                var result = roles.Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();

                return Ok(new { items = result });
            }
            catch (Exception)
            {
                return BadRequest(GetProcessErrorResourceMessage());
            }
        }
    }
}

