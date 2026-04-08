using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.BudgetOffice.ViewModels.ReportViewModels
{
    public class BalanceByCostOfCenterViewModel
    {
        public string Day { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
        public string Logo { get; set; }
        public string JsPath { get; set; }
        public string Time { get; set; }
        public DateTime Today { get; set; }
        public List<BalanceByCostOfCentereEntityViewModel> Result { get; set; }

        public BalanceByCostOfCenterViewModel()
        {
            Result = new List<BalanceByCostOfCentereEntityViewModel> { };
        }
    }

    public class BalanceByCostOfCentereEntityViewModel
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Dependency { get; set; }
        public decimal Balance { get; set; }
        public decimal Available { get; set; }
    }
}
