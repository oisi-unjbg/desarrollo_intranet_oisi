using System;

namespace AKDEMIC.JOBEXCHANGE.ViewModels.JobOfferViewModels
{
    public class JobApplicationViewModel
    {
        public Guid Id { get; set; }

        public string Position { get; set; }

        public string Area { get; set; }

        public int Applications { get; set; }
    }
}
