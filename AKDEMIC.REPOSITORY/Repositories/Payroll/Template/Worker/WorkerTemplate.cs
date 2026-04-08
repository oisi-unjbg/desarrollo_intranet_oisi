using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Payroll.Template.Worker
{
    public class WorkerTemplate
    {
        public string WorkerCode { get; set; }

        public string FullName { get; set; }

        public string Dni { get; set; }

        public string EntryDate { get; set; }

        public string LaborType{get; set;}
        public string LaborCondition{get; set;}
        public string StartWorkingTerm { get; set; }

        public Guid StartWorkingTermId { get; set; }
    }
}
