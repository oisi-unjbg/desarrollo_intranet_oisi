using System.Collections.Generic;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.FinancialExecutionViewModels
{
    public class FinancialExecutionViewModel
    {
        public string Name { get; set; }

        public List<FileViewModel> Files { get; set; }
    }
}
