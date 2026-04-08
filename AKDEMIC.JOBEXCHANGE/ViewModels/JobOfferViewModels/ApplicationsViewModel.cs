using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.ViewModels.JobOfferViewModels
{
    public class ApplicationsViewModel
    {
        public string Company { get; set; }

        public string Sector { get; set; }

        public string CompanyLogo { get; set; }

        public List<JobApplicationViewModel> JobOffers { get; set; }
    }
}
