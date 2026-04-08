using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.ENTITIES.Models.Payroll;

namespace AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.PrivateManagementPensionFund
{
    public class PrivateManagementPensionFundViewModel
    {
        public string Name { get; set; }
        public decimal CommissionPercentage { get; set; } // Comisión sobre flujo (% Remuneración Bruta Mensual)
        public decimal AnnualCommissionPercentage { get; set; } // Comisión anual sobre saldo
        public decimal InsurancePercentage { get; set; } //Prima de Seguros (% Remuneración Bruta Mensual)
        public decimal ContributionPercentage { get; set; } //Aporte Obligatorio al fondo de pensiones(% Remuneración Bruta Mensual)
        public decimal InsurableAmount { get; set; } //Remuneración máxima asegurable
    }

    public class PrivateManagementPensionFundEditViewModel: PrivateManagementPensionFundViewModel
    {
        public Guid Id { get; set; }
    }
}
