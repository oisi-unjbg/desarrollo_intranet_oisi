using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.WorkerPersonalIdentificationViewModels
{
    public class GenericManagementTypeViewModel
    {
        public int Type { get; set; }
        public string Name { get; set; }
    }

    public class BankViewModel
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }
}
