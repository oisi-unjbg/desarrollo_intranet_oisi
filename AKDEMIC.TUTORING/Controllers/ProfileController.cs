
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AKDEMIC.TUTORING.ViewModels.ProfileViewModels;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using Microsoft.Extensions.Options;
using AKDEMIC.CORE.Options;
using System.IO;

namespace AKDEMIC.TUTORING.Controllers
{
    [Authorize]
    [Route("perfil")]
    public class ProfileController : BaseController
    {
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly IStudentService _studentService;
        private readonly ITutorService _tutorService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly ICareerService _careerService;
        private readonly ITutoringCoordinatorService _tutoringCoordinatorService;
        private readonly ISupportOfficeUserService _supportOfficeUserService;
        private readonly ISupportOfficeService _supportOfficeService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public ProfileController(IUserService userService,
            IDepartmentService departmentService,
            IProvinceService provinceService,
            IDistrictService districtService,
            IStudentService studentService,
            ITutoringStudentService tutoringStudentService,
            ITutorService tutorService,
            ICareerService careerService,
            ISupportOfficeService supportOfficeService,
            ISupportOfficeUserService supportOfficeUserService,
            ITutoringCoordinatorService tutoringCoordinatorService,
            ICloudStorageService cloudStorageService,
            IOptions<CloudStorageCredentials> storageCredentials) : base(userService, cloudStorageService)
        {
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _tutorService = tutorService;
            _studentService = studentService;
            _tutoringStudentService = tutoringStudentService;
            _careerService = careerService;
            _tutoringCoordinatorService = tutoringCoordinatorService;
            _supportOfficeService = supportOfficeService;
            _supportOfficeUserService = supportOfficeUserService;
            _storageCredentials = storageCredentials;
        }

        /// <summary>
        /// Obtiene la vista inicial de perfil
        /// </summary>
        /// <returns>Retorna una vista</returns>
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
            model.BirthDate = user.BirthDate.ToString("dd/MM/yyyy");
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
            if (User.IsInRole(ConstantHelpers.ROLES.TEACHERS))
            {
                var tutor = await _tutorService.Get(user.Id);
                if(tutor != null)
                {
                    var career = await _careerService.Get(tutor.CareerId);
                    if(career != null)
                    {
                        model.CareerName = career.Name;
                    }
                }
            }
            if (User.IsInRole(ConstantHelpers.ROLES.TUTORING_COORDINATOR))
            {
                var tutoringCoordinator = await _tutoringCoordinatorService.Get(user.Id);
                if (tutoringCoordinator != null)
                {
                    var career = await _careerService.Get(tutoringCoordinator.CareerId);
                    if (career != null)
                    {
                        model.CareerName = career.Name;
                    }
                }
            }
            if (User.IsInRole(ConstantHelpers.ROLES.SUPPORT_OFFICE_USER))
            {
                var supportOfficeUser = await _supportOfficeUserService.Get(user.Id);
                if (supportOfficeUser != null)
                {
                    var supportOffice = await _supportOfficeService.Get(supportOfficeUser.SupportOfficeId);
                    if(supportOffice != null)
                    {
                        model.Area = supportOffice.Name;
                    }
                }
            }
            if (User.IsInRole(ConstantHelpers.ROLES.STUDENTS))
            {
                var student = await _studentService.GetStudentByUser(user.Id);
                if (student != null)
                {
                    var career = await _careerService.Get(student.CareerId);
                    if (career != null)
                    {
                        model.CareerName = career.Name;
                    }
                }
            }
            return View(model);
        }

        /// <summary>
        /// Edita el perfil del usuario logeado
        /// </summary>
        /// <param name="model">Modelo que contiene los datos del perfil</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar/post")]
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
                if (!string.IsNullOrEmpty(user.Picture))
                    await storage.TryDelete(user.Picture, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE);
                user.Picture = await storage.UploadFile(model.Picture.OpenReadStream(),
                    CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE, Path.GetExtension(model.Picture.FileName), ConstantHelpers.FileStorage.SystemFolder.TUTORING);
            }

            if (User.IsInRole(ConstantHelpers.ROLES.TEACHERS))
            {
                var tutor = await _tutorService.Get(user.Id);
                if (tutor != null)
                {
                    tutor.TimesUpdated++;
                    await _tutorService.Update(tutor);
                }
            }

            if (User.IsInRole(ConstantHelpers.ROLES.STUDENTS))
            {
                var student = await _studentService.GetStudentByUser(user.Id);
                var tutoringStudent = await _tutoringStudentService.Get(student.Id);
                if (tutoringStudent != null)
                {
                    tutoringStudent.TimesUpdated++;
                    await _tutoringStudentService.Update(tutoringStudent);
                }
            }
            await _userService.Update(user);
            return Ok();
        }
    }
}
