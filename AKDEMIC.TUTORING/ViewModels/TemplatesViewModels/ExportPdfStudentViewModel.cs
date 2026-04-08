using System;
using System.Collections.Generic;
using AKDEMIC.REPOSITORY.Repositories.Tutoring.Templates;

namespace AKDEMIC.TUTORING.ViewModels.TemplatesViewModels
{
    public class ExportPdfStudentViewModel
    {
        public string Day { get; set; }
        public string Career { get; set; }
        public string TermName { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
        public string Logo { get; set; }
        public string JsPath { get; set; }
        public DateTime Today { get; set; }
        public int TotalMultipleSessions { get; set; }
        public int TotalSingleSessions { get; set; }
        public int TotalReferred { get; set; }
        public int TotalAttended { get; set; }
        public List<TutoringStudentStatsTemplate> Result { get; set; }

        public ExportPdfStudentViewModel()
        {
            Result = new List<TutoringStudentStatsTemplate> { };
        }
    }
}
