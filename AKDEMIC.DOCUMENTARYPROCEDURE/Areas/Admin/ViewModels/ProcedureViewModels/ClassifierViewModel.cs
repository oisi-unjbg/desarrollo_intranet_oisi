using System;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.ProcedureViewModels
{
    public class ClassifierViewModel
    {
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }

        public string Code { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
    }
}
