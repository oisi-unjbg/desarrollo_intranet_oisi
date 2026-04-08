using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.ViewComponents
{
    [ViewComponent(Name = "AcademicSituationElective")]
    public class AcademicSituationElectiveViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke() => View();
    }
}
