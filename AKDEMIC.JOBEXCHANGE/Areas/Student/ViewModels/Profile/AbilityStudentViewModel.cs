using System;
using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.Profile
{
    public class AbilityStudentViewModel
    {
        public class DataAbilityViewModel
        {
            public Guid AbilityId { get; set; }
            public byte LevelExperienceId { get; set; }
        }

        public class AbilityInformationViewModel
        {
            public List<DataAbilityViewModel> ListRendered { get; set; }
        }
    }
}
