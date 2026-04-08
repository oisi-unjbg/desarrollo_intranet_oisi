using AKDEMIC.CAFETERIA.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AKDEMIC.CAFETERIA.Controllers
{
    public class HomeController : Controller
    {
        [Authorize]
        public IActionResult Index(string errormessage="")
        {
            ViewBag.ErrorMessage = errormessage;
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

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
