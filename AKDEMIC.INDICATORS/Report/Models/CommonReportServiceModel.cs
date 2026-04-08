namespace AKDEMIC.INDICATORS.Report.Models
{
    public class CommonReportServiceModel<T> where T : class
    {
        public CommonReportServiceModel(T reportModel)
        {
            ReportModel = reportModel;
        }

        public string SystemUrl { get; set; }
        public string SystemName { get; set; }
        public string ReportUrl { get; set; }
        public string ReportName { get; set; }
        public T ReportModel { get; }
    }
}