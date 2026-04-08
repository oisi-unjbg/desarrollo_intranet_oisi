using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.VacantViewModels
{
    public class AddVacantViewModel
    {
        public string Career { get; set; }

        public string Campus { get; set; }

        public string ApplicationTerm { get; set; }

        public Guid CareerApplicationTermId { get; set; }
        public Guid CareerId { get; set; }
    }
}
