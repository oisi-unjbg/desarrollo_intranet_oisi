using System;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Admin.ViewModels.PreuniversitaryAssistanceStudentReportViewModels
{
    public class StudentTermViewModel
    {
        public string StudentId { get; set; }

        public Guid TermId { get; set; }

        public string StudentName { get; set; }

        public string TermName { get; set; }
    }
}
