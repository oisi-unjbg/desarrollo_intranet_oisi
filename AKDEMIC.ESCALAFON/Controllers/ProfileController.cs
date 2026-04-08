using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.ViewModels.ProfileViewModels;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AKDEMIC.ESCALAFON.Controllers
{
    [Authorize]
    [Route("perfil")]
    public class ProfileController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly IUserService _userService;
        public ProfileController(UserManager<ApplicationUser> userManager,
            IStudentService studentService,
            IUserService userService) : base(userManager)
        {
            _studentService = studentService;
            _userService = userService;
        }


        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var profileViewModel = new ProfileViewModel
            {
                Id = user.Id,
                Dni = user.Dni,
                Email = user.Email,
                PersonalEmail = user.PersonalEmail,
                PhoneNumber = user.PhoneNumber,
                Picture = user.Picture
            };


            return View(profileViewModel);
        }

        [HttpPost("editar/post")]
        public async Task<IActionResult> PersonalInformation(ProfileViewModel model)
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userService.Get(userId);

            if (userId != model.Id || user == null)
                return BadRequest("Sucedio un error");

            if (string.IsNullOrEmpty(model.PersonalEmail))
            {
                return BadRequest("Debe especificar su correo personal");
            }

            user.PhoneNumber = model.PhoneNumber;
            user.PersonalEmail = model.PersonalEmail;
            await _userService.Update(user);
            return Ok();
        }

        [HttpPost("password/post")]
        public async Task<IActionResult> ChangePassword(PasswordViewModel passwordViewModel)
        {
            var userId = _userManager.GetUserId(User);
            ApplicationUser user = await _userService.Get(userId);
            var passwordValidator = new PasswordValidator<ApplicationUser>();


            //  _userManager.PasswordHasher = IPasswordHasher<ApplicationUser>();

            //  IPasswordHasher<ApplicationUser> passHash;

            var currentPasswordIsCorrect = await _userManager.CheckPasswordAsync(user, passwordViewModel.CurrentPassword);

            // var passIsVal = passHash.VerifyHashedPassword(user, user.PasswordHash, passwordViewModel.CurrentPassword);
            var newPasswordIsValid = passwordValidator.ValidateAsync(_userManager, user, passwordViewModel.NewPassword).Result.Succeeded;

            if (!currentPasswordIsCorrect || !newPasswordIsValid)
            {
                return BadRequest();
            }

            user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, passwordViewModel.NewPassword);

            await _userService.Update(user);
            return Ok();
        }

    }
}
