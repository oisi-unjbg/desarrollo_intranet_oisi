using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.DependencyViewModels
{
    public class DependencyExcelViewModel
    {
        public string Day { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
        public string Logo { get; set; }
        public string JsPath { get; set; }
        public string Time { get; set; }
        public DateTime Today { get; set; }
        public List<DependencyEntityViewModel> Result { get; set; }

        public DependencyExcelViewModel()
        {
            Result = new List<DependencyEntityViewModel> { };
        }

    }

    public class DependencyEntityViewModel
    {
        public string DependencyName { get; set; }
        public string Acronym { get; set; }
        public string Director { get; set; }
        public string SuperiorityDependency { get; set; }
    }
}
