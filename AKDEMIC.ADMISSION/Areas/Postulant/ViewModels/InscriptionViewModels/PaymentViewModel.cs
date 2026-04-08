using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Postulant.ViewModels.InscriptionViewModels
{
    public class PaymentViewModel
    {
        public Guid AppTermAdmissionTypeId { get; set; }
        public int SecondaryEducationType { get; set; }
        public int? Admissionfolder { get; set; }

        public List<PaymentDataViewModel> Payments { get; set; }
    }

    public class PaymentDataViewModel
    {
        public int PaymentType { get; set; }
        public string Serie { get; set; }
        public int Receipt { get; set; }
        public decimal Amount { get; set; }
        public string Sequence { get; set; }
        public string PaymentDate { get; set; }
    }
}
