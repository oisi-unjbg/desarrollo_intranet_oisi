using System;

namespace AKDEMIC.ENROLLMENT.Areas.Admission.Models.EnrollmentViewModels
{
    public class StudentsViewModel
    {
        public Guid CareerId { get; set; }

        public Guid TermId { get; set; }

        public string Career { get; set; }

        public string Faculty { get; set; }

        public string Term { get; set; }
    }
}
