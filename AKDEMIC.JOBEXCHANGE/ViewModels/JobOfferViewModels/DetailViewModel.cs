using System;
using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.ViewModels.JobOfferViewModels
{
    public class DetailViewModel
    {
        public Guid Id { get; set; }

        public string Position { get; set; }
        public string Company { get; set; }
        public string CurrentEventUrl { get; set; }
        public string CompanyDescription { get; set; }

        public string CompanyRUC { get; set; }

        public string CompanyImage { get; set; }

        public double TimeLeft { get; set; }
        public string TimeLeftString { get; set; }
        public DateTime ActualTime { get; set; }
        public DateTime EndTime { get; set; }
        public int DayLeft { get; set; }

        public string Functions { get; set; }

        public string Address { get; set; }

        public string Requirements { get; set; }

        public string Benefits { get; set; }

        public string Abilities { get; set; }

        public List<AbilitiesViewModel> AbilitiesCompletes { get; set; }

        public string Careers { get; set; }

        public string Languages { get; set; }

        public decimal Salary { get; set; }

        public string Type { get; set; }

        public string WorkType { get; set; }

        public string PublishDate { get; set; }

        public bool Applied { get; set; }

        public string ApplicantLevel { get; set; }

        public string MinimumFormation { get; set; }

        public bool HasDocument { get; set; }

        public string Location { get; set; }

        public List<SimilarJobOfferViewModel> SimilarJobOffers { get; set; }

        public bool HasCareerType { get; set; }

        public bool IsStudent { get; set; }
    }


    public class AbilitiesViewModel
    {
        public string Name { get; set; }
        public int Status { get; set; }
    }
}
