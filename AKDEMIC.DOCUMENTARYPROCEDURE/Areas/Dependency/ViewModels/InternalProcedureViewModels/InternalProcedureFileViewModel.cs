using System;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.InternalProcedureViewModels
{
    public class InternalProcedureFileViewModel
    {
        public Guid Id { get; set; }
        public Guid InternalProcedureId { get; set; }

        public string FileName { get; set; }
        public string Path { get; set; }
        public long Size { get; set; }
    }
}
