using System;
using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.CashierViewModels
{
    public class DependencyViewModel
    {
        public string Id { get; set; }
        
        public List<Guid> Dependencies { get; set; }
    }
}
