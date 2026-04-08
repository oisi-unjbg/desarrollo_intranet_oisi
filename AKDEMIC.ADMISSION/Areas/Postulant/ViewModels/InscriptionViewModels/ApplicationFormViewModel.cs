using System;

namespace AKDEMIC.ADMISSION.Areas.Postulant.ViewModels.InscriptionViewModels
{
    public class ApplicationFormViewModel
    {
        public byte DocumentType { get; set; }
        public string Document { get; set; }
        public string AdmissionFolder { get; set; }
        public Guid ApplicationTermId { get; set; }
        public Guid AppTermAdmissionTypeId { get; set; }

        public bool validateAdmissionFolder { get; set; }
        public bool RequireVoucher { get; set; }
        public string PostulantHandbookPath { get; set; }

        public Guid Voucher { get; set; }
        public int PaymentType { get; set; }
    }
}
