using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TEACHINGMANAGEMENT.ViewComponents
{
    public class Schedule : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
