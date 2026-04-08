using System;

namespace AKDEMIC.ADMISSION.Areas.Admission.ViewModels.AdmittedViewModels
{
    public class RequirementsViewModel
    {
        public Guid Id { get; set; }

        public string Code { get; set; }

        public string FullName { get; set; }

        public string Career { get; set; }

        public string Faculty { get; set; }
    }
}
