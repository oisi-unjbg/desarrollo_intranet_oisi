using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Payroll.Template.Wageitem
{
    public class WageItemTemplate
    {
        public string VariableType { get; set; }
        public string ConceptTypeName { get; set; }
        public string Payroll { get; set; }

        public string Name { get; set; }

        public decimal? Amount { get; set; }

    }
}
