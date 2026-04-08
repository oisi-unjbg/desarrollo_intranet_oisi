using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Base.Implementations;
using AKDEMIC.ENTITIES.Base.Interfaces;
using AKDEMIC.ENTITIES.Models.Generals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.ENTITIES.Models.Intranet
{
    public class DeferredExamStudentCorrection : Entity, ITimestamp
    {
        public Guid Id { get; set; }
        public Guid DeferredExamStudentId { get; set; }
        public DeferredExamStudent DeferredExamStudent { get; set; }
        public int? OldGrade { get; set; }
        public int NewGrade { get; set; }
        public byte Status { get; set; } = ConstantHelpers.DEFERRED_EXAM_CORRECTION_STATUS.PENDING;
        public string CreatorIP { get; set; }
        public string Observations { get; set; }
        public string TeacherId { get; set; }
        public string FilePath { get; set; }
        public ApplicationUser Teacher { get; set; }

    }
}
