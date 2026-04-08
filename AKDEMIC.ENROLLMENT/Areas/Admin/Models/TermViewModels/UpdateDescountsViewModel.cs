using System;
using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.TermViewModels
{
    public class UpdateDescountsViewModel
    {
        public Guid Id { get; set; }

        public List<AdmissionTypeViewModel> AdmissionTypes { get; set; }
    }
}
