using System.Collections.Generic;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.ViewModels.LicenseReport
{
    public class LicenseReportPdfViewModel
    {
        #region ContentHeader
        public string ImagePathLogo { get; set; }
        public string Faculty { get; set; }
        #endregion

        public List<TeacherLicenseViewModel> Teachers { get; set; }
    }

    public class TeacherLicenseViewModel
    {
        public string Name { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
        public string FullName { get; set; }

        public string Career { get; set; }
        public string PhoneNumber { get; set; }
        public string Dni { get; set; }
        public string Address { get; set; }


        public List<LicenseRecordViewModel> Licenses { get; set; }
    }

    public class LicenseRecordViewModel
    {
        public string Reason { get; set; }
        public string Observation { get; set; } //Observacion
        public string ResolutionNumber { get; set; }
        public string Vigency { get; set; }
        public string BeginDate { get; set; }
        public string EndDate { get; set; }
    }
}
