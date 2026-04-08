
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.ViewModels.ProfileViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TEACHINGMANAGEMENT.Controllers
{
    [Authorize]
    [Route("perfil")]
    public class ProfileController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public ProfileController(IUserService userService, 
            IStudentService studentService, 
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager
            ) : base(userManager, userService)
        {
            _signInManager = signInManager;
            _studentService = studentService;
        }

        /// <summary>
        /// Vista dondese muestran los datos del usuario logueado
        /// </summary>
        /// <returns>Retorna vista</returns>
        public async Task<IActionResult> Index()
        {
            ProfileViewModel profileViewModel = new ProfileViewModel();
            ApplicationUser user = await GetCurrentUserAsync();
            Student student = await _studentService.GetStudentByUser(user.Id);

            profileViewModel.User = user;
            profileViewModel.Student = student;

            return View(profileViewModel);
        }

        /// <summary>
        /// Método para editar la información del usuario
        /// </summary>
        /// <param name="applicationUser">Objeto que contiene los datos actualizados del usuario</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [Route("editar/post")]
        [HttpPost]
        public async Task<IActionResult> PersonalInformation(ApplicationUser applicationUser)
        {
            ApplicationUser user = await GetCurrentUserAsync();
            user.PhoneNumber = applicationUser.PhoneNumber;
            user.PersonalEmail = applicationUser.Email;
            //user.NormalizedEmail = applicationUser.Email.Normalize();

            await _userService.Update(user);
            await _signInManager.RefreshSignInAsync(user);
            return Ok();
        }

        /// <summary>
        /// Método para cambiar la contraseña
        /// </summary>
        /// <param name="passwordViewModel">Objeto que contiene los datos del usuario actualizado</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [Route("password/post")]
        [HttpPost]
        public async Task<IActionResult> ChangePassword(PasswordViewModel passwordViewModel)
        {
            ApplicationUser user = await GetCurrentUserAsync();
            PasswordValidator<ApplicationUser> passwordValidator = new PasswordValidator<ApplicationUser>();

            bool currentPasswordIsCorrect = await _userManager.CheckPasswordAsync(user, passwordViewModel.CurrentPassword);
            bool newPasswordIsValid = passwordValidator.ValidateAsync(_userManager, user, passwordViewModel.NewPassword).Result.Succeeded;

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
