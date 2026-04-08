using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.ESCALAFON.Areas.Education.ViewModels.WorkerEducation;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ESCALAFON.Areas.Education.Controllers
{
    [Area("Education")]
    [Route("educacion/usuarios")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class WorkerEducationController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IStringLocalizer<WorkerEducationController> _localizer;

        public WorkerEducationController(IStringLocalizer<WorkerEducationController> localizer, IUserService userService,
            IStringLocalizer<SharedResource> sharedLocalizer, IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials)
        {
            _userService = userService;
            _localizer = localizer;
        }

        /// <summary>
        /// Carga la vista del usuario donde se muestran todos sus estudios
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> Index(string id)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var viewModel = new IndexViewModel
                {
                    Id = id,
                    UserName = user.FullName,
                    UserDni = user.Dni
                };
                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Detail", "User", new { area = "Admin", id });
            }
        }
    }
}
