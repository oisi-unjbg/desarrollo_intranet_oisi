using System;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.UserProcedureViewModels
{
    public class UserProcedureDerivationFileViewModel
    {
        public Guid Id { get; set; }
        public Guid UserProcedureDerivationId { get; set; }

        public string Name { get; set; }
        public string Path { get; set; }
        public long Size { get; set; }
    }
}
