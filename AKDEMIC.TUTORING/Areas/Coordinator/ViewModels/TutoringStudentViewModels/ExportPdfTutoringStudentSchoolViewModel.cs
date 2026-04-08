using System;
using System.Collections.Generic;

namespace AKDEMIC.TUTORING.Areas.Coordinator.ViewModels.TutoringStudentViewModels
{
    public class ExportPdfTutoringStudentSchoolViewModel
    {
        public string Day { get; set; }
        public string Career { get; set; }
        public string TermName { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
        public string Logo { get; set; }
        public string JsPath { get; set; }
        public DateTime Today { get; set; }
        public List<TutoringStudentSchoolPdfViewModel> Result { get; set; }

        public ExportPdfTutoringStudentSchoolViewModel()
        {
            Result = new List<TutoringStudentSchoolPdfViewModel>();
        }
    }

    public class TutoringStudentSchoolPdfViewModel
    {
        public string Name { get; set; }
        public string Dni { get; set; }
        public string Username { get; set; }
        public string Tutor { get; set; }
        public string Sede { get; set; }
        public string Career { get; set; }
        public string AdmissionTerm { get; set; }
        public string CurrentAcademicYear { get; set; }
    }
}
