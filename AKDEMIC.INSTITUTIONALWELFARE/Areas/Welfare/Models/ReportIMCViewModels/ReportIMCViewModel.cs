namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.ReportIMCViewModels
{
    public class ReportIMCViewModel
    {
        public int Total { get; set; }
        public string Clasification { get; set; }
    }
    public class ReportBodyFatPercentageViewModel
    {
        public int Total { get; set; }
        public string Description { get; set; }
    }

    public class StudentIMCViewModel
    {
        public string UserName { get; set; }
        public string Fullname { get; set; }
        public string Email { get; set; }
        public string Faculty { get; set; }
        public string CategoryIMC { get; set; }
    }

    public class StudentPercentajeViewModel
    {
        public string UserName { get; set; }
        public string Fullname { get; set; }
        public string Email { get; set; }
        public string Faculty { get; set; }
        public string CategoryIMC { get; set; }
    }
}
