using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.AssistanceViewModels
{
    public class ConsolidatedReportViewModel
    {
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public List<string> UsersId { get; set; }
    }
}
