using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INSTITUTIONALWELFARE.ViewComponents
{
    [ViewComponent(Name = "AcademicSituationElective")]
    public class AcademicSituationElectiveViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke() => View();
    }
}
