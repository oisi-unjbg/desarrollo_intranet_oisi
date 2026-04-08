using System.Collections.Generic;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.Report
{
    public class InventoryReportViewModel
    {
        public ICollection<InventoryViewModel> List { get; set; }

        public string Image { get; set; }
    }
}
