using System.Collections.Generic;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.MissionVisionViewModels;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.AdmissionViewModels
{
    public class TemaryGlobalViewModel
    {
        public MissionVisionViewModel MissionVision { get; set; }
        public List<CurriculumAreaViewModel> CurriculumArea { get; set; }
    }
}
