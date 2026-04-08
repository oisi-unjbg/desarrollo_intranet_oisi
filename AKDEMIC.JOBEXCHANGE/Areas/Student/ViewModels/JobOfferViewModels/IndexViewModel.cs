using System;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.JobOfferViewModels
{
    public class IndexViewModel
    {
        public Guid Id { get; set; }

        public string Position { get; set; }

        public string PublishDate { get; set; }

        public string Company { get; set; }

        public string WorkType { get; set; }

        public decimal Salary { get; set; }

        public string Type { get; set; }

        public string CompanyImage { get; set; }

        public int TimeLeft { get; set; }

        public string Careers { get; set; }

        public int Applications { get; set; }

        public string Functions { get; set; }
    }
}
