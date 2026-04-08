using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.WorkerPersonalIdentificationViewModels
{
    public class WorkerRetirementSystemViewModel
    {
        public Guid? Id { get; set; }
        public string UserId { get; set; }
        public byte RetirementSystem { get; set; }
        public string JoiningDate { get; set; }
        public string LeavingDate { get; set; }
        public string AfpUserCode { get; set; } //CUSPP
        public Guid? PrivateManagementPensionFundId { get; set; }
        public bool Active { get; set; }
    }
}
