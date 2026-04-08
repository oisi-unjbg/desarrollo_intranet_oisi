using System;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.DegreeProcedureViewModels
{
    public class DegreeProcedureViewModel
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public Guid DegreeId { get; set; }
        public int Duration { get; set; }
        public string Name { get; set; }
        public decimal Cost { get; set; }
        public string StudentFullName { get; set; }        
    }
}
