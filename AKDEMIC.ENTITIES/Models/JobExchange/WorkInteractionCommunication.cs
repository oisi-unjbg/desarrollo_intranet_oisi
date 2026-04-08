using AKDEMIC.ENTITIES.Base.Implementations;
using AKDEMIC.ENTITIES.Base.Interfaces;
using AKDEMIC.ENTITIES.Models.Generals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.ENTITIES.Models.JobExchange
{
    public class WorkInteractionCommunication : Entity, ITimestamp
    {
        public Guid Id {get; set;}

        public DateTime CreationDate { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Link { get; set; }

        public Guid CareerId { get; set; }

        public Career Career { get; set; }
    }
}
