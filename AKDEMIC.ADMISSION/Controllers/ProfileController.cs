// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using AKDEMIC.ADMISSION.ViewModels.ProfileViewModels;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ADMISSION.Controllers
{
    [Authorize]
    [Route("perfil")]
    public class ProfileController : BaseController
    {
        private readonly IUserService _userService;
        private readonly SignInManager<ApplicationUser> _signInManager;
        public ProfileController(
            IUserService userService,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager
        ) : base(userManager)
        {
            _userService = userService;
            _signInManager = signInManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            var profileViewModel = new ProfileViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PersonalEmail = user.PersonalEmail,
                PhoneNumber = user.PhoneNumber,
                UserName = user.UserName,
                PictureUrl = user.Picture,
                Dni = user.Dni
            };

            return View(profileViewModel);
        }

        [HttpPost("editar/post")]
        public async Task<IActionResult> PersonalInformation(ProfileViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);

            user.PhoneNumber = viewModel.PhoneNumber;
            user.PersonalEmail = viewModel.PersonalEmail;

            await _userService.Update(user);
            return Ok();
        }

        [HttpPost("password/post")]
        public async Task<IActionResult> ChangePassword(PasswordViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);
            var passwordValidator = new PasswordValidator<ApplicationUser>();


            var currentPasswordIsCorrect = await _userManager.CheckPasswordAsync(user, viewModel.CurrentPassword);

            var newPasswordIsValid = passwordValidator.ValidateAsync(_userManager, user, viewModel.NewPassword).Result.Succeeded;

            if (!currentPasswordIsCorrect || !newPasswordIsValid)
                return BadRequest("Revise la información ingresada");

            user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, viewModel.NewPassword);

            await _userService.Update(user);


            await _signInManager.SignOutAsync();

            return Ok();
        }
    }
}
