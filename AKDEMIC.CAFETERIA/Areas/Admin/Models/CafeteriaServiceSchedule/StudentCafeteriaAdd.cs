using System;
using System.Collections.Generic;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Models.CafeteriaServiceSchedule
{
    public class StudentCafeteriaAdd
    {
        public bool IsCheckAll { get; set; }
        public Guid? CareerId { get; set; }
        public List<Guid> LstToAdd { get; set; } = new List<Guid>();
        public List<Guid> LstToAvoid { get; set; } = new List<Guid>();
    }
}
