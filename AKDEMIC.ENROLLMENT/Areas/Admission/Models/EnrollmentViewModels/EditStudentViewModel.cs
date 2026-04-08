using System;

namespace AKDEMIC.ENROLLMENT.Areas.Admission.Models.EnrollmentViewModels
{
    public class EditStudentViewModel
    {
        public Guid StudentId { get; set; }

        public string StudentName { get; set; }

        public Guid CareerId { get; set; }

        public string Career { get; set; }

        public string Term { get; set; }

        public string Faculty { get; set; }
    }
}
