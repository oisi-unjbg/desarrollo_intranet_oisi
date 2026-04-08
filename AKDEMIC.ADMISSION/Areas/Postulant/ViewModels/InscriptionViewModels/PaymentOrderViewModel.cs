using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Postulant.ViewModels.InscriptionViewModels
{
    public class PaymentOrderViewModel
    {
        public string Image { get; set; }

        public string Code { get; set; }

        public string DocumentType { get; set; }

        public string Document { get; set; }

        public string Surname { get; set; }

        public string Name { get; set; }

        public string AdmissionType { get; set; }

        public string Term { get; set; }

        public string EducationType { get; set; }

        public string Career { get; set; }

        public decimal Amount { get; set; }

        public string InformationText { get; set; }
    }
}
