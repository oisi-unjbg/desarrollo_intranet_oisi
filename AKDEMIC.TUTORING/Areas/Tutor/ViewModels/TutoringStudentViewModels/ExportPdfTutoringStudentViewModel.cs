using System;
using System.Collections.Generic;

namespace AKDEMIC.TUTORING.Areas.Tutor.ViewModels.TutoringStudentViewModels
{
    public class ExportPdfTutoringStudentViewModel
    {
        public string Day { get; set; }
        public string Career { get; set; }
        public string TermName { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
        public string Logo { get; set; }
        public string JsPath { get; set; }
        public DateTime Today { get; set; }
        public List<TutoringStudentPdfViewModel> Result { get; set; }

        public ExportPdfTutoringStudentViewModel()
        {
            Result = new List<TutoringStudentPdfViewModel>();
        }
    }

    public class TutoringStudentPdfViewModel
    {
        public string Name { get; set; }
        public string Dni { get; set; }
        public string Username { get; set; }
        public string Sede { get; set; }
        public string Career { get; set; }
        public string Term { get; set; }
        public string CurrentAcademicYear { get; set; } 
        public string AdmissionTerm { get; set; }
    }
}
