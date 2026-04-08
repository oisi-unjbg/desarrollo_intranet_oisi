using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.WorkerEducation;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ESCALAFON.Areas.User.Controllers
{
    [Area("User")]
    [Route("user/educacion/usuarios")]
    [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS)]
    public class WorkerEducationController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IStringLocalizer<WorkerEducationController> _localizer;

        public WorkerEducationController(IStringLocalizer<WorkerEducationController> localizer,
            IUserService userService,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> sharedLocalizer, IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials, userManager)
        {
            _userService = userService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene la vista inicial de educacion del usuario logeado
        /// </summary>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);

                if (user == null)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", "User");
                }

                var viewModel = new IndexViewModel
                {
                    Id = user.Id,
                    UserName = user.FullName,
                    UserDni = user.Dni
                };
                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Detail", "User");
            }
        }
    }
}
