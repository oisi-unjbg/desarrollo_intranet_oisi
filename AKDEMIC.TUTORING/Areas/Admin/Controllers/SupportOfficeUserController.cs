using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Admin.ViewModels.SupportOfficeUserViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.TUTORING.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TUTORING_ADMIN)]
    [Area("Admin")]
    [Route("admin/usuarios-de-oficina-de-apoyo")]
    public class SupportOfficeUserController : BaseController
    {
        private readonly ISupportOfficeUserService _supportOfficeUserService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IDataTablesService dataTablesService;
        private readonly RoleManager<ApplicationRole> _roleManager;

        public SupportOfficeUserController(UserManager<ApplicationUser> userManager,
            ISupportOfficeUserService supportOfficeUserService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IDataTablesService dataTablesService,
            RoleManager<ApplicationRole> roleManager,
            IUserService userService) : base(userManager, userService, dataTablesService)
        {
            _supportOfficeUserService = supportOfficeUserService;
            _storageCredentials = storageCredentials;
            _roleManager = roleManager;
        }

        /// <summary>
        /// Obtiene la vista de los usuarios de oficina de apoyo
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene la vista para crear usuarios de oficina de apoyo
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("registrar")]
        public IActionResult Create() => View();

        /// <summary>
        /// Obtiene el detalle del usuario de oficina de apoyo
        /// </summary>
        /// <param name="id">Identificador del usuario de la oficina de apoyo</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{id}/editar")]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest($"Id {id} inválido.");
            var supportOfficeUser = await _supportOfficeUserService.Get(id);
            if (supportOfficeUser == null)
                return BadRequest($"Usuario de oficina de apoyo con Id '{id}' no encontrado.");
            var model = new SupportOfficeUserViewModel
            {
                Id = supportOfficeUser.UserId,
                Name = supportOfficeUser.User.Name,
                MaternalSurname = supportOfficeUser.User.MaternalSurname,
                PaternalSurname = supportOfficeUser.User.PaternalSurname,
                Dni = supportOfficeUser.User.Dni,
                Email = supportOfficeUser.User.Email,
                PhoneNumber = supportOfficeUser.User.PhoneNumber,
                PictureUrl = supportOfficeUser.User.Picture,
                Sex = supportOfficeUser.User.Sex,
                BirthDate = supportOfficeUser.User.BirthDate.ToLocalDateFormat(),
                Address = supportOfficeUser.User.Address,
                UserName = supportOfficeUser.User.UserName,
                SupportOfficeId = supportOfficeUser.SupportOfficeId
            };
            return View(model);
        }

        /// <summary>
        /// Obtiene una lista de todos los usuarios de oficinas de apoyo según los filtros
        /// </summary>
        /// <param name="supportOfficeId">Identificador de oficina de apoyo</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll(Guid? supportOfficeId = null, string search = null)
        {
            var sentParameter = GetDatatableSentParameters();
            var result = await _supportOfficeUserService.GetSupportOfficeUsersDatatable(sentParameter, search, supportOfficeId);
            return Ok(result);
        }

        /// <summary>
        /// Crea un nuevo usuario para una oficina de soporte
        /// </summary>
        /// <param name="model">Modelo que contiene el usuario de la oficina de soporte</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("registrar")]
        public async Task<IActionResult> Create(SupportOfficeUserViewModel model)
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

            var anotherUserName = await _userService.AnyByUserNameIgnoreQueryFilter(model.UserName);
            if (anotherUserName)
                ModelState.AddModelError(nameof(model.UserName), "El usuario especificado ya se encuentra registrado.");

            //var anotherEmail = await _userService.GetByEmail(model.Email);
            //if (anotherEmail != null)
            //    ModelState.AddModelError(nameof(model.Email), "El correo electrónico especificado ya se encuentra registrado.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = new ApplicationUser();
            var supportOfficeUser = new AKDEMIC.ENTITIES.Models.Tutoring.SupportOfficeUser
            {
                User = user,
                SupportOfficeId = model.SupportOfficeId
            };
            FillApplicationUser(ref supportOfficeUser, model);

            // Upload Picture
            if (model.Picture != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                supportOfficeUser.User.Picture = await storage.UploadFile(model.Picture.OpenReadStream(),
                    CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE, Path.GetExtension(model.Picture.FileName), ConstantHelpers.FileStorage.SystemFolder.TUTORING);
            }

            //await _userService.Insert(supportOfficeUser.User, model.Password);
            await _userManager.CreateAsync(supportOfficeUser.User, model.Password);
            var roleExist = await _roleManager.RoleExistsAsync(ConstantHelpers.ROLES.SUPPORT_OFFICE_USER);
            if (!roleExist)
            {
                _ = await _roleManager.CreateAsync(new ApplicationRole
                {
                    Name = ConstantHelpers.ROLES.SUPPORT_OFFICE_USER
                });
            }

            await _supportOfficeUserService.Add(supportOfficeUser);
            await _userService.AddToRole(user, ConstantHelpers.ROLES.SUPPORT_OFFICE_USER);

            return Ok();
        }


        /// <summary>
        /// Edita un usuario de oficina de soporte
        /// </summary>
        /// <param name="id">Identificador del usuario de oficina de soporte</param>
        /// <param name="model">Modelo que contiene el usuario de la oficina de soporte</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("{id}/editar")]
        public async Task<IActionResult> Edit(string id, SupportOfficeUserViewModel model)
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

            var supportOfficeUser = await _supportOfficeUserService.Get(model.Id);
            FillApplicationUser(ref supportOfficeUser, model);
            supportOfficeUser.SupportOfficeId = model.SupportOfficeId;

            // Upload Picture
            if (model.Picture != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                if (!string.IsNullOrEmpty(supportOfficeUser.User.Picture))
                    await storage.TryDelete(supportOfficeUser.User.Picture, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE);
                supportOfficeUser.User.Picture = await storage.UploadFile(model.Picture.OpenReadStream(),
                    CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE, Path.GetExtension(model.Picture.FileName), ConstantHelpers.FileStorage.SystemFolder.TUTORING);
            }

            var userEdit = await _userManager.FindByNameAsync(model.UserName);
            var rolUser = await _userManager.GetRolesAsync(userEdit);
            if (!rolUser.Contains(ConstantHelpers.ROLES.SUPPORT_OFFICE_USER))
            {
                var identityResult = await _userManager.AddToRolesAsync(userEdit, new string[] { ConstantHelpers.ROLES.SUPPORT_OFFICE_USER });
            }

            await _supportOfficeUserService.Update(supportOfficeUser);
            return Ok();
        }

        /// <summary>
        /// Elimina el usuario de oficina de soporte
        /// </summary>
        /// <param name="id">Identificador del usuario de oficina de soporte</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest($"Id {id} inválido.");
            var supportOfficeUser = await _supportOfficeUserService.Get(id);
            if (!string.IsNullOrEmpty(supportOfficeUser.User.Picture))
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDelete(supportOfficeUser.User.Picture, ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE);
            }
            var roles = await _userService.GetRoles(supportOfficeUser.User);
            await _userService.RemoveFromRoles(supportOfficeUser.User, roles);
            await _supportOfficeUserService.Delete(supportOfficeUser);
            await _userService.Delete(supportOfficeUser.User);
            return Ok();
        }

        /// <summary>
        /// Guarda el usuario de oficina de soporte
        /// </summary>
        /// <param name="coordinator">Entidad que contiene el usuario de oficina de soporte</param>
        /// <param name="model">Modelo que se usuara para actualizar la data de la entidad del usuario de oficina de soporte</param>
        private void FillApplicationUser(ref AKDEMIC.ENTITIES.Models.Tutoring.SupportOfficeUser coordinator, SupportOfficeUserViewModel model)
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
            coordinator.User.FullName = $"{(string.IsNullOrEmpty(model.PaternalSurname) ? "" : $"{model.PaternalSurname} ")}{(string.IsNullOrEmpty(model.MaternalSurname) ? "" : $"{model.MaternalSurname}")} {(string.IsNullOrEmpty(model.Name) ? "" : $"{model.Name}")}";

        }
    }
}
