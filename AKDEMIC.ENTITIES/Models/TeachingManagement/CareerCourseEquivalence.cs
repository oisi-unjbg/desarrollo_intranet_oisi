using AKDEMIC.ENTITIES.Base.Implementations;
using AKDEMIC.ENTITIES.Base.Interfaces;
using AKDEMIC.ENTITIES.Models.Enrollment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.ENTITIES.Models.TeachingManagement
{
    public class CareerCourseEquivalence : Entity, ITimestamp   
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public Guid EquivalenceCoureId { get; set; }
        public Course Course { get; set; }
        public Course EquivalenceCoure { get; set; }
    }
}
