using System;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Models.ServiceTerm
{
    public class ServiceTermViewModel
    {
        public Guid Id { get; set; }
        public string DateBegin { get; set; }
        public string DateEnd { get; set; }
        public bool IsActive { get; set; }
        public int DaysPerWeek { get; set; }

        public bool HasBreakfast { get; set; }

        public string BreakfastBegin { get; set; }
        public string BreakfastEnd { get; set; }

        public bool HasLunch { get; set; }
        public string LunchBegin { get; set; }
        public string LunchEnd { get; set; }
        public bool HasDinner { get; set; }
        public string DinnerBegin { get; set; }
        public string DinnerEnd { get; set; }

        public Guid TermId { get; set; }
    }
}
