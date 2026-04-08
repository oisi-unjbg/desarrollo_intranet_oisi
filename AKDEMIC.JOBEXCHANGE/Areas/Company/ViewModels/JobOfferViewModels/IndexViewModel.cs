using System;
using AKDEMIC.CORE.Extensions;

namespace AKDEMIC.JOBEXCHANGE.Areas.Company.ViewModels.JobOfferViewModels
{
    public class IndexViewModel
    {
        public Guid Id { get; set; }

        public string Position { get; set; }
        public string Location { get; set; }

        public string PublishDate { get; set; }

        public string Company { get; set; }

        public string WorkType { get; set; }

        public decimal Salary { get; set; }

        public string Type { get; set; }

        public string CompanyImage { get; set; }

        public int TimeLeft => (EndDate.ToDefaultTimeZone() - DateTime.UtcNow.ToDefaultTimeZone()).Days;

        public string Careers { get; set; }

        public int Applications { get; set; }

        public string Functions { get; set; }

        public byte Status { get; set; }

        public DateTime EndDate { get; set; }
    }
}
