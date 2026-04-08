namespace AKDEMIC.ADMISSION.Areas.Postulant.ViewModels.InscriptionViewModels
{
    public class SwornDeclarationPdfViewModel
    {
        public string image { get;  set; }
        public string SecondImage { get; set; }

        public ENTITIES.Models.Admission.Postulant Postulant { get; set; }
        public string QrImage { get; set; }
        public string QrImageDni { get; set; }
        public string BarCodeImage { get; set; }
        public string PostulantPicture { get; set; }
        public string SwornDeclarationNoCriminalRecordDescription { get; set; }
        public bool ShowExamCampus { get; set; }

        public string Fingerprint1 { get; set; }
        public string Fingerprint2 { get; set; }
        public string OfficeText { get; set; }
        public string Title { get; set; }

        public string Channel { get; set; }
    }
}
