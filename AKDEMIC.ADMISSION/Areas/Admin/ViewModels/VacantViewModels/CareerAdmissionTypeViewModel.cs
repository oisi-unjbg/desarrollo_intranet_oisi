using System.Collections.Generic;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.VacantViewModels
{
    public class CareerAdmissionTypeViewModel
    {
        public string NameTerm { get; set; }
        public ICollection<int> Vacants { get; set; }
    }
}
