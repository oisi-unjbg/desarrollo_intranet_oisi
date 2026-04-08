using AKDEMIC.ENTITIES.Base.Implementations;
using AKDEMIC.ENTITIES.Base.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.ENTITIES.Models.Cafeteria
{
    public class CafeteriaWeek : Entity, ITimestamp
    {
        public Guid Id { get; set; }
        public Guid CafeteriaTermId { get; set; }
        public CafeteriaTerm CafeteriaTerm { get; set; }
        public string Description { get; set; }
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }

        public ICollection<CafeteriaDay> CafeteriaDays { get; set; }
    }
}
