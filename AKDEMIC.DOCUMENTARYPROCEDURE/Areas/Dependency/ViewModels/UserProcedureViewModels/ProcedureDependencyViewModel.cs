using System;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.UserProcedureViewModels
{
    public class ProcedureDependencyViewModel
    {
        public Guid Id { get; set; }
        public Guid DependencyId { get; set; }
        public Guid ProcedureId { get; set; }

        public DependencyViewModel DependencyViewModel { get; set; }
        public ProcedureViewModel ProcedureViewModel { get; set; }
    }
}
