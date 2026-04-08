using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CurriculumViewModels
{
    public class EditPreRequisiteViewModel
    {
        public Guid Id { get; set; }

        public List<Guid> Courses { get; set; } = new List<Guid>();
        public List<Guid> OptionalCourses { get; set; } = new List<Guid>();

        public List<Guid> Certificates { get; set; } = new List<Guid>();

        public decimal Credits { get; set; }
        public bool IsExonerable { get; set; }
        public bool IsElective { get; set; }
        public Guid? CompetencieId { get; set; }
    }
}
