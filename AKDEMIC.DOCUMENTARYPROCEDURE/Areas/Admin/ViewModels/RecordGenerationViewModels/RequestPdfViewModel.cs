namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.RecordGenerationViewModels
{
    public class RequestPdfViewModel
    {
        public string RecordTypeNumber { get; set; }
        public string RecNumber { get; set; }
        public string StudentName { get; set; }
        public string StudentCode { get; set; }
        public string CareerName { get; set; }
        public string StudentDni { get; set; }
        public string DepartmentName { get; set; }
        public string ProvinceName { get; set; }
        public string DistrictName { get; set; }
        public string Address { get; set; }
        public bool IsBachellor { get; set; }
    }
}
