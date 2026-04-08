namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.RecordGenerationViewModels
{
    public class DocumentComplianceViewModel
    {
        public string UserName { get; set; }
        public string Career { get; set; }
        public string DNI{ get; set; }
        public string FullName { get; set; }
        public string CTNumber { get; set; }
        public string RecNumber { get; set; }
        public string Logo { get; set; }
        public string PrincipalCampus { get; set; }
        public string AddressCampus { get; set; }
        public int DayWeekend { get; internal set; }
    }
}
