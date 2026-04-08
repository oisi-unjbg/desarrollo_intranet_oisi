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
    public class SpecialCaseChange : Entity, ITimestamp
    {
        public Guid Id { get; set; }
        public string IP { get; set; }
        public Guid StudentId { get; set; }
        public Student Student { get; set; }
        public byte Type { get; set; }
        public string Summary { get; set; }
        public string File { get; set; }
    }
}
