using System.Collections.Generic;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Student.Models.FacultiesViewModels;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.FacultiesViewModels
{
    public class DetailCurriculumViewModel
    {
        public List<CurriculumViewModel> List { get; set; }
        public Career Career { get; set; }
    }
}
