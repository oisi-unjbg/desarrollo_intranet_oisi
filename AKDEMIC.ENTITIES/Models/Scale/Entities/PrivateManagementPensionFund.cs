using AKDEMIC.ENTITIES.Base.Implementations;
using AKDEMIC.ENTITIES.Base.Interfaces;
using AKDEMIC.ENTITIES.Models.Payroll;
using System;
using System.Collections.Generic;

namespace AKDEMIC.ENTITIES.Models.Scale.Entities
{
    public class PrivateManagementPensionFund : Entity, ITimestamp
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal CommissionPercentage { get; set; } // Comisión sobre flujo (% Remuneración Bruta Mensual)
        public decimal AnnualCommissionPercentage { get; set; } // Comisión anual sobre saldo
        public decimal InsurancePercentage { get; set; } //Prima de Seguros (% Remuneración Bruta Mensual)
        public decimal ContributionPercentage { get; set; } //Aporte Obligatorio al fondo de pensiones(% Remuneración Bruta Mensual)
        public decimal InsurableAmount { get; set; } //Remuneración máxima asegurable
        public Guid? ConceptTypeId { get; set; }
        public ConceptType ConceptType { get; set; }
        public ICollection<PrivateManagementPensionFundHistory> PrivateManagementPensionFundHistories { get; set; }
    }
}
