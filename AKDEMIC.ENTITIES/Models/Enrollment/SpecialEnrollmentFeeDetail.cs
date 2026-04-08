using AKDEMIC.ENTITIES.Base.Implementations;
using AKDEMIC.ENTITIES.Base.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.ENTITIES.Models.Enrollment
{
    public class SpecialEnrollmentFeeDetail : Entity, ITimestamp
    {
        public Guid Id { get; set; }

        public decimal MinCredits { get; set; }

        public decimal MaxCredits { get; set; }

        public int FeeNumber { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime DueDate { get; set; }

        public bool WasGenerated { get; set; }

        public Guid TermId { get; set; }

        public Term Term { get; set; }
    }
}
