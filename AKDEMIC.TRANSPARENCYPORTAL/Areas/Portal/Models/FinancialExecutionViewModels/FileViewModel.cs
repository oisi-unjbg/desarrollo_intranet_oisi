using System;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.FinancialExecutionViewModels
{
    public class FileViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }
        public bool IsLink { get; set; }
        public string Url { get; set; }
    }
}
