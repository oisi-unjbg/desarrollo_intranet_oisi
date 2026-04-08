using System;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.SummerEnrollmentViewModels
{
    public class EditViewModel
    {
        public string Teachers { get; set; }

        public string Career { get; set; }

        public string Group { get; set; }

        public string Course { get; set; }

        public string AcademicProgram { get; set; }

        public string Cycle { get; set; }

        public Guid SectionId { get; set; }
    }
}
