using System;
using System.ComponentModel;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.AccountingPlanViewModels
{
    public class AccountingPlanViewModel
    {
        public Guid? Id { get; set; }

        [DisplayName("Nombre")]
        public string Name { get; set; }

        [DisplayName("Código")]
        public string Code { get; set; }
    }
}
