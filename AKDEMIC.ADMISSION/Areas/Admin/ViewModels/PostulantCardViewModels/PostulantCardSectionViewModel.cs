using System;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.PostulantCardViewModels
{
    public class PostulantCardSectionViewModel
    {
        public string Name { get; set; }
        public Guid AdmissionTypeId { get; set; }
        public int SectionId { get; set; }
        public bool IsVisible { get; set; }
        public bool IsRequired { get; set; }
    }
}
