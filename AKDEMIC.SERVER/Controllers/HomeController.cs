using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVER.Models;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using IdentityServer4.Services;
using AKDEMIC.SERVER.Helpers;

namespace AKDEMIC.SERVER.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly IIdentityServerInteractionService _interaction;

        public HomeController(IIdentityServerInteractionService interaction)
        {
            _interaction = interaction;
        }

        public IActionResult Index(string iframeUrl)
        {
            ViewData["iframe"] = iframeUrl;
            //var test = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Intranet, ConstantHelpers.IS_DEVELOPMENT), "signin-oidc");

            return View();
        }

        public IActionResult About()
        {
            ViewData["Message"] = "Your application description page.";

            return View();
        }

        public IActionResult Contact()
        {
            ViewData["Message"] = "Your contact page.";
            return View();
        }

        public async Task<IActionResult> Error(string errorId)
        {
            var vm = new ErrorViewModel();

            // retrieve error details from identityserver

            var message = await _interaction.GetErrorContextAsync(errorId);
            if (message != null)
            {
                vm.Error = message.Error;
                vm.Description = message.ErrorDescription;
            }

            return View("Error", vm);
        }
    }
}
