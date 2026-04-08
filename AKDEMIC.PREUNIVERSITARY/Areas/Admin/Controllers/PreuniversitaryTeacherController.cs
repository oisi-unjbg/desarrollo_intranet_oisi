using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.PREUNIVERSITARY.Areas.Admin.ViewModels.PreuniversitaryTeacherViewModels;
using AKDEMIC.PREUNIVERSITARY.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using AKDEMIC.CORE.Extensions;
using System.Linq;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.PREUNIVERSITARY_ADMIN)]
    [Area("Admin")]
    [Route("admin/docentes")]
    public class PreuniversitaryTeacherController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IRoleService _roleService;
        private readonly IUserService _userService;
        private readonly IDataTablesService _dataTablesService;
        private readonly ITeacherService _teacherService;

        public PreuniversitaryTeacherController(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IOptions<CloudStorageCredentials> storageCredentials,
            IRoleService roleService,
            IUserService userService,
            IDataTablesService dataTablesService,
            ITeacherService teacherService
            ) : base(userManager, roleManager)
        {
            _storageCredentials = storageCredentials;
            _roleService = roleService;
            _userService = userService;
            _dataTablesService = dataTablesService;
            _teacherService = teacherService;
        }

        public ActionResult Index()
        {
            return View();
        }

        [HttpGet("registrar")]
        public ActionResult Add()
        {
            var model = new PreUniversitaryTeacherViewModel();
            return View(model);
        }

        [HttpGet("obtener-docentes")]
        public async Task<IActionResult> GetPreUniversityTeachers(string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _userService.GetUsersDatatable(parameters, searchValue, ConstantHelpers.ROLES.PRE_UNIVERSITARY_TEACHERS);
            return Ok(result);
        }

        [HttpPost("agregar-docente")]
        public async Task<IActionResult> AddTeacher(PreUniversitaryTeacherViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Por favor, complete los campos obligatorios.");

            if (ConvertHelpers.DatepickerToUtcDateTime(model.BirthDate) > DateTime.UtcNow)
                return BadRequest("La Fecha de Nacimiento ingresada no es válida.");

            if (string.IsNullOrEmpty(model.Password))
                return BadRequest("La contraseña es obligatoria.");
            else if (model.Password.Length < 6)
                return BadRequest("La contraseña debe tener 6 caracteres como mínimo.");
            else
            {
                var passwordValidator = new PasswordValidator<ApplicationUser>();
                var passwordIsValid = passwordValidator.ValidateAsync(_userManager, new ApplicationUser(), model.Password).Result.Succeeded;
                if (!passwordIsValid)
                    return BadRequest("La contraseña debe contener al menos 1 letra mayúscula, 1 letra minúscula, 1 dígito y un caracter no alfanumérico.");
            }

            if (await _userService.AnyByUserName(model.UserName))
                return BadRequest("El usuario especificado ya se encuentra registrado.");

            var deletedUser = await _userService.AnyByUserNameIgnoreQueryFilter(model.UserName);
            if (deletedUser)
                return BadRequest("Ya existe un usuario eliminado con el mismo código.");

            if (await _userService.AnyByEmail(model.Email))
                return BadRequest("El correo electrónico especificado ya se encuentra registrado.");

            var user = new ApplicationUser();
            FillApplicationUser(ref user, model);
            var identityResult = await _userManager.CreateAsync(user, model.Password);

            if (!identityResult.Succeeded)
                return BadRequest("Ocurrió un problema al registrar.");

            return await Save(model, user);
        }

        private void FillApplicationUser(ref ApplicationUser user, PreUniversitaryTeacherViewModel model)
        {
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.UserName = model.UserName;
            user.Name = model.Name;
            user.MaternalSurname = model.MaternalSurname;
            user.PaternalSurname = model.PaternalSurname;
            user.FullName = $"{(string.IsNullOrEmpty(model.PaternalSurname) ? "" : $"{model.PaternalSurname} ")}{(string.IsNullOrEmpty(model.MaternalSurname) ? "" : $"{model.MaternalSurname}")} {(string.IsNullOrEmpty(model.Name) ? "" : $"{model.Name}")}";

            user.Address = model.Address;
            user.BirthDate = ConvertHelpers.DatepickerToUtcDateTime(model.BirthDate);
            user.Sex = model.Sex;
            user.Dni = model.Dni;
            user.Document = model.Dni;
            user.Type = ConstantHelpers.USER_TYPES.NOT_ASIGNED;
        }

        private async Task<IActionResult> Save(PreUniversitaryTeacherViewModel model, ApplicationUser user)
        {
            // Update user roles
            await _userService.AddToRole(user, ConstantHelpers.ROLES.PRE_UNIVERSITARY_TEACHERS);

            var teacher = new AKDEMIC.ENTITIES.Models.Generals.Teacher()
            {
                User = user
            };

            await _teacherService.InsertAsync(teacher);

            // Upload Picture
            if (model.Picture != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                if (!string.IsNullOrEmpty(user.Picture))
                    await storage.TryDelete(user.Picture, ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE);
                user.Picture = await storage.UploadFile(model.Picture.OpenReadStream(),
                    ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE, Path.GetExtension(model.Picture.FileName), ConstantHelpers.FileStorage.SystemFolder.PREUNIVERSITARY);

                await _userService.Update(user);
            }
            return Ok();
        }

        [HttpPost("delete")]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userService.Get(id);
            if (user == null)
                return BadRequest("Sucedio un error");
            var roles = await _userService.GetRoles(user);

            if (roles.Count() > 0)
                await _userService.RemoveFromRoles(user, roles);

            await _userService.Delete(user);

            return Ok();
        }

        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userService.Get(id);

            var model = new PreUniversitaryTeacherViewModel()
            {
                Id = user.Id,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                UserName = user.UserName,
                PaternalSurname = user.PaternalSurname,
                MaternalSurname = user.MaternalSurname,
                Name = user.Name,
                PicturePath = user.Picture,
                Dni = user.Dni,
                Sex = user.Sex,
                BirthDate = user.BirthDate.ToLocalDateFormat(),
                Address = user.Address,
            };

            return View(model);
        }

        [HttpPost("editar")]
        public async Task<IActionResult> EditTeacher(PreUniversitaryTeacherViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Por favor, complete los campos obligatorios.");
            if (ConvertHelpers.DatepickerToUtcDateTime(model.BirthDate) > DateTime.UtcNow)
                return BadRequest("La Fecha de Nacimiento ingresada no es válida.");

            var passwordIsValid = false;

            if (!string.IsNullOrEmpty(model.Password))
            {
                if (model.Password.Length < 6)
                    return BadRequest("La contraseña debe tener 6 caracteres como mínimo.");
                else
                {
                    var passwordValidator = new PasswordValidator<ApplicationUser>();
                    passwordIsValid = passwordValidator
                        .ValidateAsync(_userManager, new ApplicationUser(), model.Password).Result.Succeeded;
                    if (!passwordIsValid)
                        return BadRequest("La contraseña debe contener al menos 1 letra mayúscula, 1 letra minúscula, 1 dígito y un caracter no alfanumérico.");
                }
            }

            if (await _userService.AnyByUserName(model.UserName, model.Id))
                return BadRequest("El usuario especificado ya se encuentra registrado.");

            if (await _userService.AnyByEmail(model.Email, model.Id))
                return BadRequest("El correo electrónico especificado ya se encuentra registrado.");

            //if (await _userService.AnyByDni(model.Dni, model.Id))
            //    return BadRequest("El documento especificado ya se encuentra registrado.");

            var user = await _userService.Get(model.Id);
            FillApplicationUser(ref user, model);
            var identityResult = await _userManager.UpdateAsync(user);

            if (!identityResult.Succeeded)
                return BadRequest("Ocurrió un error al guardar.");

            if (passwordIsValid)
                user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, model.Password);

            if (model.Picture != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                if (!string.IsNullOrEmpty(user.Picture))
                    await storage.TryDelete(user.Picture, ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE);
                user.Picture = await storage.UploadFile(model.Picture.OpenReadStream(),
                    ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE, Path.GetExtension(model.Picture.FileName), ConstantHelpers.FileStorage.SystemFolder.PREUNIVERSITARY);

                await _userService.Update(user);
            }

            var teacher = await _teacherService.GetAsync(model.Id);
            if (teacher == null)
            {
                teacher = new AKDEMIC.ENTITIES.Models.Generals.Teacher()
                {
                    User = user
                };

                await _teacherService.InsertAsync(teacher);
            }

            return Ok();
        }

    }
}
