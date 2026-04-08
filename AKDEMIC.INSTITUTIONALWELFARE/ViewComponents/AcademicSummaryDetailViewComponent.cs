using AKDEMIC.INSTITUTIONALWELFARE.ViewModels.AcademicSummaryViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INSTITUTIONALWELFARE.ViewComponents
{
    [ViewComponent(Name = "AcademicSummaryDetail")]
    public class AcademicSummaryDetailViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(StudentTermViewModel model) => View(model);
    }
}
