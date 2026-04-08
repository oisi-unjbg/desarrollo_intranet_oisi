using System.Collections.Generic;

namespace AKDEMIC.INDICATORS.Report.LibraryReports.ReportModels
{
    public class LibraryReportViewModel
    {
        public ReportCareerItems ReportCareer { get; set; }
        public ReportLibraryItems ReportLibrary { get; set; }
    }
    public class ReportItems
    {
        public int Count { get; set; }
        public string ReportName { get; set; }
    }
    public class ReportCareerItems
    {
        public string ReportName { get; set; }
        public List<ItemCareerJsonResult> ListCareer { get; set; }
    }
    public class ReportLibraryItems
    {
        public string ReportName { get; set; }
        public List<ItemLibraryJsonResult> ListLibrary { get; set; }
    }
    public class ItemJsonResult
    {
        public int result { get; set; }
    }
    public class ItemCareer
    {
        public List<ItemCareerJsonResult> result { get; set; }
    }
    public class ItemCareerJsonResult
    {
        public string carrera { get; set; }
        public int cantidad { get; set; }
    }
    public class ItemLibrary
    {
        public List<ItemLibraryJsonResult> result { get; set; }
    }
    public class ItemLibraryJsonResult
    {
        public string biblioteca { get; set; }
        public int cantidad { get; set; }
    }

    public class GeneralReport
    {
        public ItemJsonResult QuantityTitleReport { get; set; }
        public ItemJsonResult QuantityItemsReport { get; set; }
        public ItemLibrary QuantityUsersLibraryReport { get; set; }
        public ItemCareer QuantityTitleCarees { get; set; }
        public ItemJsonResult QuantityItemsBorrowings { get; set; }
        public ItemJsonResult QuantityAdquiredTitles { get; set; }
    }
}
