using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Incomes.ViewModels.CurrentAccountViewModels
{
    public class IndexViewModel
    {
        [Display(Name = "Cuenta corriente de ingresos")]
        public Guid IncomesCurrentAccount { get; set; }

        [Display(Name = "Cuenta corriente de egresos")]
        public Guid ExpensesCurrentAccount { get; set; }

        [Display(Name = "Centro de costo CUT")]
        public string CutDependency { get; set; }
    }
}
