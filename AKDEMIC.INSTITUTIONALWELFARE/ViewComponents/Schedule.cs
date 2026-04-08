using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INSTITUTIONALWELFARE.ViewComponents
{
    public class Schedule : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
