using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ProfileViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.JOBEXCHANGE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
    [Area("Admin")]
    [Route("admin/perfil")]
    public class ProfileController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public ProfileController(
            IUserService userService,
            UserManager<ApplicationUser> userManager,
            IOptions<CloudStorageCredentials> storageCredentials
        ) : base( userManager , userService)
        {
            _storageCredentials = storageCredentials;
        }

        /// <summary>
        /// Obtiene la vista inicial del perfil
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public ActionResult Index() => View();

        /// <summary>
        /// Carga el perfil del usuario logeado
        /// </summary>
        /// <returns>Retorna la data del perfil de usuario logeado</returns>
        [HttpGet("data/get")]
        public async Task<IActionResult> LoadData()
        {
            var user = await _userManager.GetUserAsync(User);
            ProfileViewModel model = new ProfileViewModel
            {
                Id = user.Id,
                CivilStatus = ConstantHelpers.CIVIL_STATUS.VALUES[user.CivilStatus],
                Email = user.Email,
                Name = string.IsNullOrEmpty(user.FullName) ? $"{user.PaternalSurname} {user.MaternalSurname} {user.Name}": user.FullName,
                Number = user.PhoneNumber ?? "",
                Sex = ConstantHelpers.SEX.VALUES[user.Sex],
                Picture = !string.IsNullOrEmpty(user.Picture) ? "/imagenes/"+ user.Picture : $@"\images\demo\user.png",
                Birthday = user.BirthDate.ToString("dd/MM/yyyy")
            };
            return Ok(model);
        }

        /// <summary>
        /// Carga ciertos valores del usuario logeado
        /// </summary>
        /// <returns>Retorna la data del perfil de usuario logeado</returns>
        [HttpGet("data/get/values")]
        public async Task<IActionResult> LoadValues()
        {
            var user = await _userManager.GetUserAsync(User);
            var result = new
            {
                id = user.Id,
                sex = user.Sex,
                civilStatus = user.CivilStatus,
                phoneNumber = user.PhoneNumber,
                birthDate = user.BirthDate.ToString("dd/MM/yyyy"),
                email = user.Email,
            };

            return Ok(result);
        }

        /// <summary>
        /// Edita la imagen de perfil
        /// </summary>
        /// <param name="viewModel">Modelo que contiene la imagen de perfil a editar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> EditProfile([Bind(Prefix = "Edit")]PictureViewModel viewModel)
        {
            var user = await _userService.Get(viewModel.Id);
            if (viewModel.Picture != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                user.Picture = await storage.UploadFile(viewModel.Picture.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE, Path.GetExtension(viewModel.Picture.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }
            await _userService.Update(user);
            return Ok(new { Picture = "/imagenes/" + user.Picture });
        }

        /// <summary>
        /// Editar los datos personales del perfil de un usuario
        /// </summary>
        /// <param name="viewModel">Modelo que contiene los parametros a editar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("datos/editar")]
        public async Task<IActionResult> EditPersonalData([Bind(Prefix = "Edit")]PersonalDataViewModel viewModel)
        {
            if (string.IsNullOrEmpty(viewModel.Email))
            {
                return BadRequest("El correo no puede estar vacio");
            }

            var user = await _userService.Get(viewModel.Id);
            user.Sex = viewModel.Sex;
            user.CivilStatus = viewModel.CivilStatus;
            user.PhoneNumber = viewModel.PhoneNumber;
            user.BirthDate = ConvertHelpers.DatepickerToDatetime(viewModel.BirthDate);
            user.Email = viewModel.Email;
            user.NormalizedEmail = viewModel.Email.ToUpper();
            await _userService.Update(user);

            var result = new
            {
                CivilStatus = ConstantHelpers.CIVIL_STATUS.VALUES[user.CivilStatus],
                user.Email,
                Number = user.PhoneNumber ?? "",
                Sex = ConstantHelpers.SEX.VALUES[user.Sex],
                Birthday = user.BirthDate.ToString("dd/MM/yyyy")
            };

            return Ok(result);
        }
    }
}
