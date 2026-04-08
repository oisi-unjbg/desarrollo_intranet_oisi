using System;
using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.Profile
{
    public class LanguageStudentViewModel
    {
        public class DataLanguageViewModel
        {
            public Guid LanguageId { get; set; }
            public byte LevelExperienceLanguageId { get; set; }
        }

        public class LanguageInformationViewModel
        {
            public List<DataLanguageViewModel> ListRendered { get; set; }
        }
    }
}
