using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Implementations;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutoringCoordinatorViewModels;
using AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutorViewModels;
using AKDEMIC.TUTORING.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TUTORING.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TUTORING_ADMIN)]
    [Area("Admin")]
    [Route("admin/coordinadores")]
    public class TutoringCoordinatorController : BaseController
    {
        private readonly ITutoringCoordinatorService _tutoringCoordinatorService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ITutorService _tutorService;
        private readonly ITeacherService _teacherService;
        private readonly IUserRoleService _userRoleService;
        private readonly ITutorTutoringStudentService _tutorTutoringStudentService;
        private readonly ITutoringPlanService _tutoringPlanService;
        private readonly ITutoringPlanHistoryService _tutoringPlanHistoryService;
        private readonly RoleManager<ApplicationRole> _roleManager;
        public TutoringCoordinatorController(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            ITutoringCoordinatorService tutoringCoordinatorService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IDataTablesService dataTablesService,
            IUserService userService,
            ITutorService tutorService,
            ITeacherService teacherService,
            IUserRoleService userRoleService,
            ITutorTutoringStudentService tutorTutoringStudentService,
            ITutoringPlanService tutoringPlanService,
            ITutoringPlanHistoryService tutoringPlanHistoryService,
            IRoleService roleService
        ) : base(userManager, userService, dataTablesService, roleService)
        {
            _tutoringCoordinatorService = tutoringCoordinatorService;
            _storageCredentials = storageCredentials;
            _tutorService = tutorService;
            _teacherService = teacherService;
            _userRoleService = userRoleService;
            _tutorTutoringStudentService = tutorTutoringStudentService;
            _tutoringPlanService = tutoringPlanService;
            _tutoringPlanHistoryService = tutoringPlanHistoryService;
            _roleManager = roleManager;
        }

        /// <summary>
        /// Obtiene la vista inicial de coordinadores
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene la vista para registrar un coordinador
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("registrar")]
        public IActionResult Create() => View();

        /// <summary>
        /// Crea un coordinador de tutoría
        /// </summary>
        /// <param name="model">Modelo que contiene el nuevo coordinador</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreateCoordinator([Bind(Prefix = "Add")] NewTutorViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (await _tutoringCoordinatorService.Any(model.TeacherId))
                return BadRequest($"El profesor ya se encuentra registrado como Coordinador de Tutoría.");
            if (await _tutoringCoordinatorService.AnyByCareerId(model.CareerId))
                return BadRequest($"La escuela ya cuenta con un coordinador asignado.");

            var existRol = await _roleService.GetByName(ConstantHelpers.ROLES.TUTORING_COORDINATOR);
            if (existRol == null)
            {
                await _roleManager.CreateAsync(new ApplicationRole
                {
                    Name = ConstantHelpers.ROLES.TUTORING_COORDINATOR,
                });
            }

            var tutorCoordinator = new TutoringCoordinator
            {
                UserId = model.TeacherId,
                CareerId = model.CareerId
            };
            var user = await _userService.Get(model.TeacherId);

            var userInRole = await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.TUTORING_COORDINATOR);
            if (!userInRole)
            {
                await _userManager.AddToRoleAsync(user, ConstantHelpers.ROLES.TUTORING_COORDINATOR);
            }
            await _tutoringCoordinatorService.Insert(tutorCoordinator);

            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle de un coordinador
        /// </summary>
        /// <param name="id">Identificador del coordinador de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/get2")]
        public async Task<IActionResult> Get(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest($"Id {id} inválido.");
            var coordinator = await _tutoringCoordinatorService.GetWithData(id);
            var teacher = await _teacherService.GetWithTeacherDedication(id);
            var teacherCompo = "";
            if (teacher.TeacherDedication != null)
                teacherCompo = teacher.TeacherDedication.Name;
            if (coordinator == null)
                return BadRequest($"Coordinador de tutorías no encontrado.");
            return Ok(new
            {
                userId = coordinator.UserId,
                careerId = coordinator.CareerId,
                type = teacher.TeacherDedication != null ? teacher.TeacherDedication.Name : "",
                name = coordinator.User.PaternalSurname + " " + coordinator.User.MaternalSurname + ", " + coordinator.User.Name + " - " + teacherCompo
            });
        }

        /// <summary>
        /// Edita el coordinador de tutoria
        /// </summary>
        /// <param name="model">Modelo que contiene el nuevo coordinador</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("edit/post")]
        public async Task<IActionResult> EditCoordinator([Bind(Prefix = "Edit")] NewTutorViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var tutorCoordinator = await _tutoringCoordinatorService.GetByCareerId(model.CareerHiddenId.Value);

            var tutoringPlan = await _tutoringPlanService.GetByCoordinator(tutorCoordinator.UserId);



            if (tutoringPlan != null)
            {
                var tutoringPlanHistories = await _tutoringPlanHistoryService.GetHistoriesByTutoringPlan(tutoringPlan.Id);

                if (tutoringPlanHistories.Count > 0)
                {
                    await _tutoringPlanHistoryService.DeleteRange(tutoringPlanHistories);
                }
                await _tutoringPlanService.DeleteById(tutoringPlan.Id);
            }
            await _tutoringCoordinatorService.Delete(tutorCoordinator);

            var userRole = await _userRoleService.GetByUserIdAndRoleName(tutorCoordinator.UserId, ConstantHelpers.ROLES.TUTORING_COORDINATOR);
            await _userRoleService.Delete(userRole);

            var newTutorCoordinator = new ENTITIES.Models.Tutoring.TutoringCoordinator
            {
                CareerId = model.CareerHiddenId.Value,
                UserId = model.TeacherId
            };

            var user = await _userService.Get(model.TeacherId);

            var userInRole = await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.TUTORING_COORDINATOR);
            if (!userInRole)
            {
                await _userManager.AddToRoleAsync(user, ConstantHelpers.ROLES.TUTORING_COORDINATOR);
            }
            await _tutoringCoordinatorService.Insert(newTutorCoordinator);

            return Ok();
        }

        /// <summary>
        /// Obtiene los datos de un coordinador de tutoría
        /// </summary>
        /// <param name="id">Identificador del coordinador de tutoría</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{id}/editar")]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest($"Id {id} inválido.");
            var coordinator = await _tutoringCoordinatorService.GetWithUserById(id);
            if (coordinator == null)
                return BadRequest($"Coordinador de tutorías con id '{id}' no encontrado.");
            var model = new TutoringCoordinatorViewModel
            {
                Id = coordinator.UserId,
                Name = coordinator.User.Name,
                MaternalSurname = coordinator.User.MaternalSurname,
                PaternalSurname = coordinator.User.PaternalSurname,
                Dni = coordinator.User.Dni,
                Email = coordinator.User.Email,
                PhoneNumber = coordinator.User.PhoneNumber,
                PictureUrl = coordinator.User.Picture,
                Sex = coordinator.User.Sex,
                BirthDate = coordinator.User.BirthDate.ToLocalDateFormat(),
                Address = coordinator.User.Address,
                UserName = coordinator.User.UserName,
                CareerId = coordinator.CareerId
            };
            return View(model);
        }

        /// <summary>
        /// Obtiene una lista de los coordinadores de tutoría
        /// </summary>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetTutoringCoordinators(Guid? careerId = null, string search = null)
        {
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringCoordinatorService.GetTutoringCoordinatorsDatatable(sentParameters, search, careerId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle del coordinador de tutoría
        /// </summary>
        /// <param name="id">Identificador del coordinador de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> GetTutoringCoordinator(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest($"Id {id} inválido.");
            var tutor = await _tutoringCoordinatorService.Get(id);
            return Ok(tutor);
        }

        /// <summary>
        /// Registra un nuevo coordinador de tutoría
        /// </summary>
        /// <param name="model">Modelo que contiene el coordinador de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("registrar")]
        public async Task<IActionResult> Create(TutoringCoordinatorViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.BirthDate) > DateTime.UtcNow)
                return BadRequest("La Fecha de Nacimiento ingresada no es válida.");

            if (string.IsNullOrEmpty(model.Password))
                ModelState.AddModelError(nameof(model.Password), "La contraseña es obligatoria.");
            else if (model.Password.Length < 6)
                ModelState.AddModelError(nameof(model.Password), "La contraseña debe tener 6 caracteres como mínimo.");
            else
            {
                var passwordValidator = new PasswordValidator<ApplicationUser>();
                var passwordIsValid = passwordValidator.ValidateAsync(_userManager, new ApplicationUser(), model.Password).Result.Succeeded;
                if (!passwordIsValid)
                    ModelState.AddModelError(nameof(model.Password), "La contraseña debe contener al menos 1 letra mayúscula, 1 letra minúscula, 1 dígito y un caracter no alfanumérico.");
            }

            var anotherUserName = await _userService.GetByUserName(model.UserName);
            if (anotherUserName != null && anotherUserName.Id != model.Id)
                ModelState.AddModelError(nameof(model.UserName), "El usuario especificado ya se encuentra registrado.");

            var anotherEmail = await _userService.GetByEmail(model.Email);
            if (anotherEmail != null && anotherEmail.Id != model.Id)
                ModelState.AddModelError(nameof(model.Email), "El correo electrónico especificado ya se encuentra registrado.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = new ApplicationUser();
            var tutoringCoordinator = new TutoringCoordinator
            {
                User = user,
                CareerId = model.CareerId
            };
            FillApplicationUser(ref tutoringCoordinator, model);

            // Upload Picture
            if (model.Picture != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                tutoringCoordinator.User.Picture = await storage.UploadFile(model.Picture.OpenReadStream(),
                    CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE, Path.GetExtension(model.Picture.FileName), ConstantHelpers.FileStorage.SystemFolder.TUTORING);
            }

            //await _userService.Insert(tutoringCoordinator.User, model.Password);
            await _userManager.CreateAsync(tutoringCoordinator.User, model.Password);
            await _userService.AddToRole(user, ConstantHelpers.ROLES.TUTORING_COORDINATOR);
            await _tutoringCoordinatorService.Insert(tutoringCoordinator);
            return Ok();
        }

        /// <summary>
        /// Edita el coordinador de tutoría
        /// </summary>
        /// <param name="id">Identificador del coordinador de tutoría</param>
        /// <param name="model">Modelo que contiene el coordinador de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("{id}/editar")]
        public async Task<IActionResult> Edit(string id, TutoringCoordinatorViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.BirthDate) > DateTime.UtcNow)
                return BadRequest("La Fecha de Nacimiento ingresada no es válida.");

            var passwordIsValid = false;

            if (!string.IsNullOrEmpty(model.Password))
            {
                if (model.Password.Length < 6)
                    ModelState.AddModelError(nameof(model.Password), "La contraseña debe tener 6 caracteres como mínimo.");
                else
                {
                    var passwordValidator = new PasswordValidator<ApplicationUser>();
                    passwordIsValid = passwordValidator
                        .ValidateAsync(_userManager, new ApplicationUser(), model.Password).Result.Succeeded;
                    if (!passwordIsValid)
                        ModelState.AddModelError(nameof(model.Password),
                            "La contraseña debe contener al menos 1 letra mayúscula, 1 letra minúscula, 1 dígito y un caracter no alfanumérico.");
                }
            }

            var anotherUserName = await _userService.GetByUserName(model.UserName);
            if (anotherUserName != null && anotherUserName.Id != model.Id)
                ModelState.AddModelError(nameof(model.UserName), "El usuario especificado ya se encuentra registrado.");

            var anotherEmail = await _userService.GetByEmail(model.Email);
            if (anotherEmail != null && anotherEmail.Id != model.Id)
                ModelState.AddModelError(nameof(model.Email), "El correo electrónico especificado ya se encuentra registrado.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var tutoringCoordinator = await _tutoringCoordinatorService.GetWithUserById(model.Id);
            FillApplicationUser(ref tutoringCoordinator, model);
            tutoringCoordinator.CareerId = model.CareerId;
            // Upload Picture
            if (model.Picture != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                if (!string.IsNullOrEmpty(tutoringCoordinator.User.Picture))
                    await storage.TryDelete(tutoringCoordinator.User.Picture, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE);
                tutoringCoordinator.User.Picture = await storage.UploadFile(model.Picture.OpenReadStream(),
                    CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE, Path.GetExtension(model.Picture.FileName), ConstantHelpers.FileStorage.SystemFolder.TUTORING);
            }

            await _tutoringCoordinatorService.Update(tutoringCoordinator);
            return Ok();
        }

        /// <summary>
        /// Elimina el coordinador de tutoría
        /// </summary>
        /// <param name="id">Identificador del coordinador de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest($"Id {id} inválido.");
            var tutoringCoordinator = await _tutoringCoordinatorService.GetWithUserById(id);
            if (!string.IsNullOrEmpty(tutoringCoordinator.User.Picture))
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDelete(tutoringCoordinator.User.Picture, ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE);
            }
            var roles = await _userService.GetRoles(tutoringCoordinator.User);
            await _userService.RemoveFromRoles(tutoringCoordinator.User, roles);
            await _userService.Delete(tutoringCoordinator.User);
            await _tutoringCoordinatorService.Delete(tutoringCoordinator);

            return Ok();
        }
        /// <summary>
        /// Elimina el coordinador de tutoría
        /// </summary>
        /// <param name="id">Identificador del coordinador</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar-coordinador/post")]
        public async Task<IActionResult> DeleteCoordinator(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest($"Id {id} inválido.");

            var tutoringCoordinator = await _tutoringCoordinatorService.GetWithUserById(id);
            //if (await _tutorTutoringStudentService.AnyByCoordinator(tutoringCoordinator.UserId))
            //    return BadRequest($"No se puede eliminar un tutor ya asignado");

            var planCoordinator = await _tutoringPlanService.GetByCoordinator(tutoringCoordinator.UserId);
            if (planCoordinator != null)
                await _tutoringPlanService.DeleteById(planCoordinator.Id);
            await _tutoringCoordinatorService.Delete(tutoringCoordinator);

            var userRole = await _userRoleService.GetByUserIdAndRoleName(tutoringCoordinator.UserId, ConstantHelpers.ROLES.TUTORING_COORDINATOR);
            await _userRoleService.Delete(userRole);
            return Ok();
        }

        /// <summary>
        /// Metodo privado para crear el coordinador de tutoría
        /// </summary>
        /// <param name="coordinator">Entidad del coordinador de tutoría</param>
        /// <param name="model">Modelo con los parametros para el coordinador de tutoría</param>
        private void FillApplicationUser(ref TutoringCoordinator coordinator, TutoringCoordinatorViewModel model)
        {
            coordinator.User.Email = model.Email;
            coordinator.User.PhoneNumber = model.PhoneNumber;
            coordinator.User.UserName = model.UserName;
            coordinator.User.Name = model.Name;
            coordinator.User.MaternalSurname = model.MaternalSurname;
            coordinator.User.PaternalSurname = model.PaternalSurname;
            coordinator.User.Address = model.Address;
            coordinator.User.BirthDate = ConvertHelpers.DatepickerToUtcDateTime(model.BirthDate);
            coordinator.User.PasswordHash = _userManager.PasswordHasher.HashPassword(coordinator.User, model.Password);
            coordinator.User.Sex = model.Sex;
            coordinator.User.Dni = model.Dni;
        }

        /// <summary>
        /// Obtiene los tipos de coordinadores
        /// </summary>
        /// <returns>Retorna una lista con el formato para Select</returns>
        [HttpGet("tipo-tiempo/get")]
        public IActionResult GetTypeTime()
        {
            var data = _tutoringCoordinatorService.GetTypeTime();
            var result = data.Select(x => new
            {
                id = x.Value,
                text = x.Text
            }).ToList();
            return Ok(new { items = result });
        }
    }
}
