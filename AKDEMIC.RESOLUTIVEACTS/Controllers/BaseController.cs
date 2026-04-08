using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.RESOLUTIVEACTS.Controllers
{
    public class BaseController : Controller
    {
        protected readonly UserManager<ApplicationUser> _userManager;
        protected readonly ICloudStorageService _cloudStorageService;

        protected BaseController()
        {

        }

        protected BaseController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        protected BaseController(ICloudStorageService cloudStorageService)
        {
            _cloudStorageService = cloudStorageService;
        }

        protected BaseController(ICloudStorageService cloudStorageService, UserManager<ApplicationUser> userManager)
        {
            _cloudStorageService = cloudStorageService;
            _userManager = userManager;
        }
    }
}
