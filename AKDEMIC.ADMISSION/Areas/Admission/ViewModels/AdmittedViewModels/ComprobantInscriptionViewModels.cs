using System;

namespace AKDEMIC.ADMISSION.Areas.Admission.ViewModels.AdmittedViewModels
{
    public class ComprobantInscriptionViewModels
    {
        public string Header { get; set; }
        public string SubHeader { get; set; }
        public string Name { get; set; }
        public string LastNames { get; set; }
        public string Resolution { get; set; }
        public string LocationDate { get; set; }
        public string Code { get; set; }
        public int? Number { get; set; }
        public int? Folio { get; set; }
        public string Faculty { get; set; }
        public string Careers { get; set; }
        public DateTime? DateAdmited { get; set; }
        public int? Position { get; set; }
        public string Modality { get; set; }
        public int? ConstanceAdmited { get; set; }
        public DateTime? ConstanceAdmitedDateTime { get; set; }
        public string OrderMeritGeneral { get; set; }
        public string OrderMeritBySchool{ get; set; }
        public string Logo { get; set; }
        public string Document { get;  set; }
        public string DocumentType { get; set; }
        public string Score { get; internal set; }
        public string Image { get; set; }
    }
}
