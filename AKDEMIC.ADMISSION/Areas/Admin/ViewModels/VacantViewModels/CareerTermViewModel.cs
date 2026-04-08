using System;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.VacantViewModels
{
    public class CareerTermViewModel
    {
        public Guid TermId { get; set; }
        public Guid CareerId { get; set; }
        public string Career { get; set; }
    }
}
