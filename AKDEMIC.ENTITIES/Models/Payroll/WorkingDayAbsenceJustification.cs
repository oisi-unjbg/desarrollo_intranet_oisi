using AKDEMIC.ENTITIES.Base.Implementations;
using AKDEMIC.ENTITIES.Base.Interfaces;
using AKDEMIC.ENTITIES.Models.Enrollment;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.ENTITIES.Models.Payroll
{
    public class WorkingDayAbsenceJustification : Entity, ITimestamp
    {
        [Key]
        public Guid WorkerAbsenceJustificationId { get; set; }
        [Key]
        public Guid WorkingDayId { get; set; }
        public WorkerAbsenceJustification WorkerAbsenceJustification { get; set; }
        public WorkingDay WorkingDay { get; set; }
    }
}
