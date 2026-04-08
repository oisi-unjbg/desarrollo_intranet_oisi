using AKDEMIC.ENTITIES.Base.Implementations;
using AKDEMIC.ENTITIES.Base.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.ENTITIES.Models.Payroll
{
    public class WorkerPermitRequest : Entity, ITimestamp
    {
        public Guid Id { get; set; }

        [StringLength(255)]
        public string Reason { get; set; }

        public bool IsRemunerated { get; set; }

        [Required]
        public DateTime BeginDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }
        public string RequestDocumentPath { get; set; }
        public int Type { get; set; } //AKDEMIC.CORE.Helpers.ConstantHelpers.WORKERPERMITREQUEST.TYPE.PERMIT
        public int State { get; set; } //AKDEMIC.CORE.Helpers.ConstantHelpers.WORKERPERMITREQUEST.STATE.INPROCESS
        public int? Hours { get; set; }
        public Guid WorkerId { get; set; }
        public Worker Worker { get; set; }

    }
}
