using AKDEMIC.TUTORING.ViewModels.AcademicSituationViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.ViewComponents
{
    [ViewComponent(Name = "AcademicSituationDetail")]
    public class AcademicSituationDetailViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(AcademicYearViewModel model) => View(model);
    }
}
