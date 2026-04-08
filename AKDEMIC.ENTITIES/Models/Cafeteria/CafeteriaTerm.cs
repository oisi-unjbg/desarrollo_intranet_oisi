using AKDEMIC.ENTITIES.Base.Implementations;
using AKDEMIC.ENTITIES.Base.Interfaces;
using AKDEMIC.ENTITIES.Models.Enrollment;
using DocumentFormat.OpenXml.InkML;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.ENTITIES.Models.Cafeteria
{
    public class CafeteriaTerm : Entity, ITimestamp
    {
        public Guid Id { get; set; }

        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }

        public int DaysPerWeek { get; set; }

        public bool HasBreakfast { get; set; }

        public TimeSpan BreakfastBegin {get; set;}
        public TimeSpan BreakfastEnd { get; set; }

        public bool HasLunch { get; set; }
        public TimeSpan LunchBegin { get; set; }
        public TimeSpan LunchEnd { get; set; }
        public bool HasDinner { get; set; }
        public TimeSpan DinnerBegin { get; set; }
        public TimeSpan DinnerEnd { get; set; }

        public Guid TermId { get; set; }
        public Term Term { get; set; }

        public byte Status { get; set; }

        [NotMapped]
        public bool IsActive => DateBegin <= DateTime.UtcNow && DateEnd > DateTime.UtcNow;

        [NotMapped]
        public bool IsFinished => DateEnd <= DateTime.UtcNow;

        public IEnumerable<CafeteriaWeek> CafeteriaWeeks { get; set; }

        
    }
}
