using System;
using System.Collections.Generic;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.VocationalTestAnswerViewModels
{
    public class VocationalTestAnswerViewModel
    {
        public Guid Id { get; set; }
        public Guid VocationalTestQuestionId { get; set; }
        public string Description { get; set; }
        public decimal Score { get; set; }
        public List<Guid> Careers { get; set; }
    }
}
