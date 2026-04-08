using AKDEMIC.ENTITIES.Base.Implementations;
using AKDEMIC.ENTITIES.Base.Interfaces;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.JobExchange;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.ENTITIES.Models.Scale.Entities
{
    public class WorkerLanguageStudy : Entity, ITimestamp
    {
        public Guid Id { get; set; }
        public string InstitutionName { get; set; }
        public Guid LanguageId  { get; set; }
        public Language Language { get; set; }
        public int? Level { get; set; } // AKDEMIC.CORE.Helpers.ConstantHelpers.WORKERLANGUAGESTUDY.LEVEL
        public int? WorkerStudyModality { get; set; } //AKDEMIC.CORE.Helpers.ConstantHelpers.SCALE_WORKER_STUDY_MODALITY
        public string StudyDocument { get; set; }

        [Required]
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
    }
}
