using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.Areas.Company.ViewModels.JobOfferViewModels
{
    public class ApplicationsViewModel
    {
        public string Company { get; set; }

        public string Sector { get; set; }

        public string CompanyLogo { get; set; }

        public List<JobOfferViewModel> JobOffers { get; set; }
    }
}
