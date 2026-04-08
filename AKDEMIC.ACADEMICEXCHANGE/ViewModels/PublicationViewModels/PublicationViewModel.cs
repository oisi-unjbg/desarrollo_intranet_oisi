using System;

namespace AKDEMIC.ACADEMICEXCHANGE.ViewModels.PublicationViewModels
{
    public class PublicationGuestViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public string PublicationDate { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string Image { get; set; }
        public string Description { get; set; }
        public string Faculty { get; set; }
        public string Career { get; set; }
        public int AcademicAgreementType { get; set; }
        public Guid AcademicAgreementId { get; set; }
        public string DocumentUrl { get; set; }
    }
}
