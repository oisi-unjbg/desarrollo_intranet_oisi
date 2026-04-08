using System;
using System.Collections.Generic;
using AKDEMIC.REPOSITORY.Repositories.Tutoring.Templates;

namespace AKDEMIC.TUTORING.ViewModels.TemplatesViewModels
{
    public class ExportPdfTutorsViewModel
    {
        public string CareerName { get; set; }
        public string TermName { get; set; }
        public string Day { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
        public string Logo { get; set; }
        public string JsPath { get; set; }
        public DateTime Today { get; set; }
        public List<TutorsStatsTemplate> Result { get; set; }
        public int QuantitySession { get; set; }
        public int TotalTutoringStudents { get; set; }
        public int TotalDataTutoringStudents { get; set; }
        public int TotalSingleSessions { get; set; }
        public int TotalReferred { get; set; }
        public int TotalAttended { get; set; }
        public byte Status { get; set; }
        public ExportPdfTutorsViewModel()
        {
            Result = new List<TutorsStatsTemplate> { };
        }

    }
}
