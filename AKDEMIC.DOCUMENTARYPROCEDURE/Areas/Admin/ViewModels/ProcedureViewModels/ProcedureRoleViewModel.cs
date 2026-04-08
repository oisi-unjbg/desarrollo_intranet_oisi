using AKDEMIC.ENTITIES.Models.Generals;
using System;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.ProcedureViewModels
{
    public class ProcedureRoleViewModel
    {
        public Guid Id { get; set; }
        public Guid ProcedureId { get; set; }
        public string RoleId { get; set; }

        public ApplicationRole Role { get; set; }
        public Procedure Procedure { get; set; }
    }
}
