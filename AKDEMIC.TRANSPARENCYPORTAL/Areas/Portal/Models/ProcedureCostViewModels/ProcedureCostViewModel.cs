using System;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.ProcedureCostViewModels
{
    public class ProcedureCostViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public decimal? Cost { get; set; }
    }
}
