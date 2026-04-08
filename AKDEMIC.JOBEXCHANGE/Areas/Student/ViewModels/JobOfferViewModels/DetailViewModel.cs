using System;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.JobOfferViewModels
{
    public class DetailViewModel
    {
        public Guid Id { get; set; }

        public string Position { get; set; }

        public string Company { get; set; }

        public string CompanyDescription { get; set; }

        public string CompanyRUC { get; set; }

        public string CompanyImage { get; set; }

        public int TimeLeft { get; set; }

        public string Functions { get; set; }

        public string Address { get; set; }
        public string Location { get; set; }

        public string Requirements { get; set; }

        public string Benefits { get; set; }

        public string Abilities { get; set; }

        public string Careers { get; set; }

        public string Languages { get; set; }

        public decimal Salary { get; set; }

        public string Type { get; set; }

        public string MinimunFormationRequired { get; set; }

        public string WorkType { get; set; }

        public string PublishDate { get; set; }

        public bool Applied { get; set; }

        public string ApplicantLevel { get; set; }

    }
}
