using AKDEMIC.ENTITIES.Base.Implementations;
using AKDEMIC.ENTITIES.Base.Interfaces;
using AKDEMIC.ENTITIES.Models.Generals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.ENTITIES.Models.Payroll
{
    public class WorkerAbsenceJustification: Entity, ITimestamp
    {
        public Guid Id { get; set; }
        public string Reason { get; set; }
        public string RequestDocumentPath { get; set; }
        public int State { get; set; } //AKDEMIC.CORE.Helpers.ConstantHelpers.WORKERABSENCEJUSTIFICATION.STATE.INPROCESS
        public DateTime RegisterDate { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public ICollection<WorkingDayAbsenceJustification> WorkingDayAbsenceJustifications { get; set; }
    }
}
