using AKDEMIC.ENTITIES.Base.Implementations;
using AKDEMIC.ENTITIES.Base.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.ENTITIES.Models.Payroll
{
    public class WorkerBeneficiary : Entity, ITimestamp
    {
        public Guid Id { get; set; }
        public string Name { get; set; } //Nombre completo del beneficiario - entidad
        public string DocumentPath { get; set; }
        public Guid StartWorkingTermId { get; set; } //PERIODOS
        [InverseProperty("WorkerBeneficiaryStartWorkingTerms")]
        public WorkingTerm StartWorkingTerm { get; set; }
        public Guid EndWorkingTermId { get; set; } //PERIODOS
        [InverseProperty("WorkerBeneficiaryEndWorkingTerms")]
        public WorkingTerm EndWorkingTerm { get; set; }
        public Guid WorkerId { get; set; }
        public Worker Worker { get; set; }

    }
}
