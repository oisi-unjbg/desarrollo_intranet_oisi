using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.AcademicProgramViewModels
{
    public class CurriculumViewModel
    {
        public string Career { get; set; }

        public string Curriculum { get; set; }

        public List<AcademicProgramViewModel> AcademicPrograms { get; set; }
    }
}
