using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.UserProcedureViewModels
{
    public class UserProcedureViewModel
    {
        public Guid Id { get; set; }
        public Guid? DependencyId { get; set; }
        public Guid? PaymentId { get; set; }
        public Guid ProcedureId { get; set; }
        public Guid? TermId { get; set; }
        public string UserId { get; set; }

        [Required]
        public int Status { get; set; } = 1;
        public string Comment { get; set; }
        public string Observation { get; set; }

        public DependencyViewModel DependencyViewModel { get; set; }
        public ProcedureViewModel ProcedureViewModel { get; set; }
        public TermViewModel TermViewModel { get; set; }
        public UserViewModel UserViewModel { get; set; }

        public UITViewModel UITViewModel { get; set; }
        public UserProcedureRecordViewModel UserProcedureRecordViewModel { get; set; }
    }
}
