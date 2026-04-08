using AKDEMIC.ENTITIES.Base.Implementations;
using AKDEMIC.ENTITIES.Base.Interfaces;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using System;
using System.Collections.Generic;

namespace AKDEMIC.ENTITIES.Models.JobExchange
{
    public class Language : Entity, ITimestamp
    {
        public Guid Id { get; set; }

        public string Name { get; set; }
        public ICollection<WorkerLanguageStudy> WorkerLanguageStudies { get; set; }
    }
}