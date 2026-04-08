using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.SectionChangeViewModels
{
    public class StudentSectionChangeViewModel
    {
        public Guid CurrentSectionId { get; set; }
        public List<UpdateStudentSectionDetail> Details { get; set; }
    }

    public class UpdateStudentSectionDetail
    {
        public Guid StudentId { get; set; }
        public Guid NewSectionId { get; set; }
    }
}
