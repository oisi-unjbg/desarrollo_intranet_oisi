using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admission.ViewModels.TieBreakViewModels
{
    public class DetailViewModel
    {
        public Guid CareerId { get; set; }

        public Guid ApplicationTermId { get; set; }

        public Guid AdmissionTypeId { get; set; }

        public string Career { get; set; }

        public string ApplicationTerm { get; set; }

        public string AdmissionType { get; set; }


    }
}
