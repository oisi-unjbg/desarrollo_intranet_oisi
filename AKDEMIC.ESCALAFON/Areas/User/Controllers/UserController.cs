using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.UserViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using Microsoft.Extensions.Localization;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;

namespace AKDEMIC.ESCALAFON.Areas.User.Controllers
{
    [Area("User")]
    [Route("user/usuarios")]
    [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS)]
    public class UserController : BaseController
    {
        private readonly IStringLocalizer<UserController> _localizer;
        private readonly IRoleService _roleService;
        private readonly IUserDependencyService _userDependecyService;

        public UserController(IStringLocalizer<UserController> localizer,
            IStringLocalizer<SharedResource> sharedLocalizer, 
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IOptions<CloudStorageCredentials> storageCredentials,
            IUserService userService,
            IRoleService roleService,
            IDataTablesService dataTablesService,
            IUserDependencyService userDependecyService
        ) : base(sharedLocalizer, userManager, roleManager, storageCredentials , dataTablesService,userService)
        {
            _localizer = localizer;
            _roleService = roleService;
            _userDependecyService = userDependecyService;
        }

        /// <summary>
        /// Obtiene la vista de detalle para el usuario logeado
        /// </summary>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("detalle")]
        public async Task<IActionResult> Detail()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);

                if (user == null)
                {
                    ShowErrorToastMessage();
                    return RedirectToAction("Index");
                }

                var viewModel = new UserViewModel()
                {
                    Id = user.Id,
                    Email = user.Email,
                    UserName = user.UserName,
                    PaternalSurname = user.PaternalSurname,
                    MaternalSurname = user.MaternalSurname,
                    Name = user.Name,
                    Sex = user.Sex,
                    Dni = user.Dni,
                    Address = user.Address,
                    PhoneNumber = user.PhoneNumber,
                    PhoneNumber2 = user.PhoneNumber2,
                    PictureUrl = user.Picture
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Edita los parametros permitos del usuario que esta logeado
        /// </summary>
        /// <param name="viewModel">Modelo con los parametros a editar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(UserEditViewModel viewModel)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);

                if (user == null)
                {
                    ShowErrorToastMessage();
                    return RedirectToAction("Index");
                }


                if (!ModelState.IsValid)
                {
                    ShowErrorToastMessage();
                    return BadRequest(GetValidationMessage(ModelState));
                }

                string email = viewModel.Email.Trim();

                user.Address = viewModel.Address;
                user.PhoneNumber = viewModel.PhoneNumber;
                user.Email = email;
                user.NormalizedEmail = email.ToUpper();
                user.PhoneNumber2 = viewModel.PhoneNumber2;

                await _userService.Update(user);

                return Ok("Se han actualizado los datos");
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Index");
            }
        }
    }
}
