using System;
using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.Models.CourseViewModel
{
    public class ActivitiesViewModel
    {
        public Guid UnitId { get; set; }

        public UnitViewModel Unit { get; set; }

        public IEnumerable<UnitActivityViewModel> UnitActivity { get; set; }
    }
}
