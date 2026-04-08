using System;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.UserProcedureRecordViewModels
{
    public class RequirementViewModel
    {
        public Guid RequirementId { get; set; }
        public bool IsChecked { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public decimal? Cost { get; set; }
    }
}
