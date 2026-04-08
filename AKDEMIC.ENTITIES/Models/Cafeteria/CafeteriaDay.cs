using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.ENTITIES.Models.Cafeteria
{
    public class CafeteriaDay
    {
        public Guid Id { get; set; }
        public int DayOfWeek { get; set; }

        public byte Type { get; set; } // desayuno, almuerzo, cena
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public Guid CafeteriaWeekId { get; set; }
        public CafeteriaWeek CafeteriaWeek { get; set; }

        public ICollection<CafeteriaAssistance> CafeteriaAssistances { get; set; }
        

    }
}
