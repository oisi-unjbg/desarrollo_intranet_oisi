using System;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.ProcedureViewModels
{
    public class ProcedureResolutionViewModel
    {
        public Guid Id { get; set; }
        public Guid DependencyId { get; set; }
        public Guid ProcedureId { get; set; }
        public int PresentationTerm { get; set; }
        public int ResolutionTerm { get; set; }
        public int ResolutionType { get; set; }

        public DependencyViewModel DependencyViewModel { get; set; }
        public ProcedureViewModel ProcedureViewModel { get; set; }
    }
}
