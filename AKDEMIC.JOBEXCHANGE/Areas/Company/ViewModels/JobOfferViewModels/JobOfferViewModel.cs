using System;

namespace AKDEMIC.JOBEXCHANGE.Areas.Company.ViewModels.JobOfferViewModels
{
    public class JobOfferViewModel
    {
        public Guid Id { get; set; }

        public string Position { get; set; }

        public string Area { get; set; }
        public string Location { get; set; }

        public int Applications { get; set; }

        public string Type { get; set; }
    }
}
