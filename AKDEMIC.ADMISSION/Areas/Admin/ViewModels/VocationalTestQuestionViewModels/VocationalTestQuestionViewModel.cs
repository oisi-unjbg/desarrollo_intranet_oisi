using System;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.VocationalTestQuestionViewModels
{
    public class VocationalTestQuestionViewModel
    {
        public Guid Id { get; set; }
        public Guid VocationalTestId { get; set; }
        public string Description { get; set; }
    }
}
