using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.ConfigurationViewModels
{
    public class DisapprovedCourseViewModel
    {
        public byte Try { get; set; }

        public Guid ConceptId { get; set; }

        public Guid? AdmissionTypeId { get; set; }

        public Guid? PaymentCategoryId { get; set; }

        public string Concept { get; set; }

        public bool IsCostPerCredit { get; set; }
    }
}
