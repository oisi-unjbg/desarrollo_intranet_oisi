using AKDEMIC.ENTITIES.Base.Implementations;
using AKDEMIC.ENTITIES.Base.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.ENTITIES.Models.Scale.Entities
{
    public class PrivateManagementPensionFundHistory : Entity, ITimestamp
    {
        public Guid Id { get; set; }
        public decimal CommissionPercentage { get; set; } // Comisión sobre flujo (% Remuneración Bruta Mensual)
        public decimal AnnualCommissionPercentage { get; set; } // Comisión anual sobre saldo
        public decimal InsurancePercentage { get; set; } //Prima de Seguros (% Remuneración Bruta Mensual)
        public decimal ContributionPercentage { get; set; } //Aporte Obligatorio al fondo de pensiones(% Remuneración Bruta Mensual)
        public decimal InsurableAmount { get; set; } //Remuneración máxima asegurable
        public string TermCode { get; set; } //Periodo del sbs
        public Guid PrivateManagementPensionFundId { get; set; }
        public PrivateManagementPensionFund PrivateManagementPensionFund { get; set; }
    }
}
