using System;

namespace AKDEMIC.TUTORING.Areas.Tutor.ViewModels.TutoringStudentViewModels
{
    public class StudentViewModel
    {
        public Guid Id { get; set; }

        public string Picture { get; set; }

        public string FullName { get; set; }

        public string Code { get; set; }

        public string Career { get; set; }

        public string Modality { get; set; }

        public Guid CurrentTermId { get; set; }
        public string CurrentTerm { get; set; }

        public string Dni { get; set; }

        public int MeritOrder { get; set; }

        public string FirstEnrollmentDate { get; set; }
        public string AdmissionTerm { get; set; }
        public string AdmissionTermDate { get; set; }

        public string GraduationTerm { get; set; }
        public string GraduationTermDate { get; set; }

        public string IsBachelor { get; set; }
        public decimal AverageGrade { get; set; }
        public decimal CumulativeGrade { get; set; }

        public bool Disapproved { get; set; }
        public bool Risk { get; set; }

        public Guid? PrevStudentId { get; set; } = null;
        public Guid? NextStudentId { get; set; } = null;
    }
}
