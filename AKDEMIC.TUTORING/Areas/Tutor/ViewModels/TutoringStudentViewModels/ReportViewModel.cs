using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TUTORING.Areas.Tutor.ViewModels.TutoringStudentViewModels
{
    public class ReportViewModel
    {
        public decimal TermMinGrade { get; set; }

        public decimal HigherGrade { get; set; }

        public decimal LowerGrade { get; set; }

        public int DisapprovedGrades { get; set; }

        public double AbsencePercentage { get; set; }


    }
}
