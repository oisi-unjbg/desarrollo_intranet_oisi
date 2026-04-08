using AKDEMIC.ENTITIES.Models.Payroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Payroll.Template.Wageitem
{
    public class WageItemInformationTemplate
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public byte VariableType { get; set; }

        public Guid ConceptTypeId { get; set; }
        public string ConceptTypeCode { get; set; }
        public string ConceptTypeName { get; set; }

        public decimal? Amount { get; set; }
        public Guid? PayrollConceptId { get; set; }
    }
}
