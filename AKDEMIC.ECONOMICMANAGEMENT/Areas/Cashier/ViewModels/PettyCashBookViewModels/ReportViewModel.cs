using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PettyCashBookViewModels
{
    public class ReportViewModel
    {
        public int Day { get; set; }

        public string Month { get; set; }

        public int Year { get; set; }

        public List<ReportDetailViewModel> ReportDetails { get; set; }

        public string TotalIncome { get; set; }

        public string TotalExpense { get; set; }

        public string UserName { get; set; }

        public string FullName { get; set; }

    }
}
