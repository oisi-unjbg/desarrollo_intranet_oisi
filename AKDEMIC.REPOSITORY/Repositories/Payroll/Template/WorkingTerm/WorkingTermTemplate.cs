using AKDEMIC.ENTITIES.Models.Payroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Payroll.Template.WorkingTerm
{
    public class WorkingTermTemplate
    {
        public Guid Id { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Correlative { get; set; }
    }

    public class WorkingTermInformationTemplate
    {
        public Guid Id { get; set; }
        public int Year { get; set; }
        public int MonthNumber { get; set; }
        public int Number { get; set; }
        public bool Processed { get; set; } = false;
        public int Status { get; set; } // AKDEMIC.CORE.Helpers.ConstantHelpers.WORKINGTERM_STATUS.INACTIVE
        public bool IsExtraTerm { get; set; } = false; //Es periodo adicional
        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
    }
}
