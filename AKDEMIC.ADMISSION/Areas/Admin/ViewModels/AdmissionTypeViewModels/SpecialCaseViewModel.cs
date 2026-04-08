using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.AdmissionTypeViewModels
{
    public class SpecialCaseViewModel
    {
        public Guid SpecialCaseId { get; set; }
        public Guid SpecialCaseCareer { get; set; }
        public Guid? SpecialCasePublicConceptId { get; set; }
        public Guid? SpecialCasePrivateConceptId { get; set; }
        public Guid? SpecialCaseForeignConceptId { get; set; }
        public Guid AdmissionTypeId { get; set; }
        public bool SpecialCaseIsExonerated { get; set; }
    }
}
