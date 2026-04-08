using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Enrollment.Templates.StudentSection
{
    public class CourseUnitAverageTemplate
    {
        public Guid Id{ get; set; }
        public decimal Value { get; set; }
        public int Percentage { get; set; }
    }
}
