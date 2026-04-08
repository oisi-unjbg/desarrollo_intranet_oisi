using System;
using System.Collections.Generic;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.ApplicationTermViewModels
{
    public class ApplicationTermAdmissionTypeViewModel
    {
        public bool IsCheckAll { get; set; }
        public List<Guid> LstToAdd { get; set; } = new List<Guid>();
        public List<Guid> LstToAvoid { get; set; } = new List<Guid>();
    }
}
