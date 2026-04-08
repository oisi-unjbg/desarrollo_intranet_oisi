namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.Report
{
    public class InventoryViewModel
    {
        public string Dependency { get; set; }
        public int Total { get; set; }
        public int TotalNew { get; set; }
        public int TotalOld { get; set; }
        public int TotalDamaged { get; set; }
        public int TotalLost { get; set; }
    }
}
