using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.ViewModels.ProfileViewModels;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ECONOMICMANAGEMENT.Controllers
{
    [Authorize]
    [Route("perfil")]
    public class ProfileController : BaseController
    {
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        public ProfileController(IUserService userService,
            IDepartmentService departmentService,
            IProvinceService provinceService,
            IDistrictService districtService,
            ICloudStorageService cloudStorageService,
            IOptions<CloudStorageCredentials> storageCredentials) : base(userService, cloudStorageService)
        {
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _storageCredentials = storageCredentials;
        }
        /// <summary>
        /// Vista del perfil de usuario donde poddrán ver sus datos generales y tendrán la opción de actualizarlos
        /// </summary>
        /// <returns>Vista del perfil</returns>
        public async Task<IActionResult> Index()
        {
            var model = new ProfileViewModel();
            var user = await GetCurrentUserAsync();
            model.UrlPicture = user.Picture;
            model.Email = user.Email;
            model.PhoneNumber = user.PhoneNumber;
            model.Dni = user.Dni;
            model.Name = user.Name;
            model.PaternalSurname = user.PaternalSurname;
            model.MaternalSurname = user.MaternalSurname;
            model.Address = user.Address;
            model.UserName = user.UserName;
            model.BirthDate = user.BirthDate.ToLocalDateFormat();
            model.PersonalEmail = user.PersonalEmail;
            model.Sex = ConstantHelpers.SEX.VALUES[user.Sex];
            model.CivilStatus = user.CivilStatus;
            model.Department = user.DepartmentId.HasValue
                ? (await _departmentService.Get(user.DepartmentId.Value)).Name
                : "---";
            model.Province = user.ProvinceId.HasValue
                ? (await _provinceService.Get(user.ProvinceId.Value)).Name
                : "---";
            model.District = user.DistrictId.HasValue
                ? (await _districtService.Get(user.DistrictId.Value)).Name
                : "---";
            return View(model);
        }
        /// <summary>
        /// Método para actualizar la información del usuario
        /// </summary>
        /// <param name="model">Modelo con datos actualizados del usuario</param>
        /// <returns></returns>
        [Route("editar/post")]
        [HttpPost]
        public async Task<IActionResult> Edit(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await GetCurrentUserAsync();
            user.Address = model.Address;
            user.PersonalEmail = model.PersonalEmail;
            user.CivilStatus = model.CivilStatus;
            user.PhoneNumber = model.PhoneNumber;

            // Upload Picture
            if (model.Picture != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                if (!string.IsNullOrEmpty(user.Picture)) await storage.TryDelete(user.Picture, ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE);
                user.Picture = await storage.UploadFile(model.Picture.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE, Path.GetExtension(model.Picture.FileName), ConstantHelpers.FileStorage.SystemFolder.INTRANET);
            }

            await _userService.Update(user);
            return Ok();
        }
    }
}
