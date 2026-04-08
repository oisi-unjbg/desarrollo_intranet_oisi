using AKDEMIC.ENTITIES.Base.Implementations;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserProcedureDateRangeReportViewModels.PdfViewModels
{
    public class UserProcedureViewModel : Entity
    {
        public Guid Id { get; set; }
        public Guid? ProcedureDependencyId { get; set; }
        public Guid? PaymentId { get; set; }
        public Guid ProcedureId { get; set; }
        public Guid? TermId { get; set; }
        public string UserId { get; set; }

        [MaxLength(8)]
        [RegularExpression("[^0-9]")]
        public string DNI { get; set; }

        [Required]
        public int Status { get; set; } = 1;
        public string Comment { get; set; } = "";

        public DependencyViewModel DependencyViewModel { get; set; }
        public PaymentViewModel PaymentViewModel { get; set; }
        public ProcedureViewModel ProcedureViewModel { get; set; }
        public TermViewModel TermViewModel { get; set; }
        public UserViewModel UserViewModel { get; set; }
    }
}
