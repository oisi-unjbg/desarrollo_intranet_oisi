using System;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.RecordGenerationViewModels
{
    public class RecordGenerationInformationViewModel
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string CareerName { get; set; }
        public string FacultyName { get; set; }
        public Guid CareerId { get; set; }
        public int CurrentMeritOrder { get;  set; }
        public bool IsGraduated { get;  set; }
    }
}
