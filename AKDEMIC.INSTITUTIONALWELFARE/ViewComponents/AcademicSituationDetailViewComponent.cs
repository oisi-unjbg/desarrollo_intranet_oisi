using Microsoft.AspNetCore.Mvc;
using AKDEMIC.INSTITUTIONALWELFARE.ViewModels.AcademicSituationViewModels;

namespace AKDEMIC.INSTITUTIONALWELFARE.ViewComponents
{
    [ViewComponent(Name = "AcademicSituationDetail")]
    public class AcademicSituationDetailViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(AcademicYearViewModel model) => View(model);
    }
}
