using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstittutionalRecordReportViewModels
{
    public class InstitutionalRecordReportViewModel
    {
        public class ReportByQuestionViewModel
        {
            public string Name { get; set; }
            public int Type { get; set; }
            public List<AlternativeViewModel> Alternatives { get; set; }
            public List<string> Answers { get; set; }
            public string AnswerDirectly { get; set; }
            public int QuestionScore { get; set; }
            public int Score { get; set; }
            public List<AnswerScoreViewModel> AnswerScore { get; set; }
        }

        public class ReportSeccionViewModel
        {
            public string Title { get; set; }
            public List<ReportByQuestionViewModel> Reportes { get; set; }
        }

        public class AlternativeViewModel
        {
            public string Description { get; set; }
            public int Count { get; set; }
        }


        public class AnswerScoreViewModel
        {
            public string AnswerDirectly { get; set; }
            public int? Score { get; set; }
            public Guid? Selected { get; set; }
        }


        public class InstitutionalWelfareReport
        {
            public string FullName { get; set; }
            public string User { get; set; }
            public string Faculty { get; set; }
            public string ProfessionalSchool { get; set; }
            public string TermName { get; set; }
            public string RecategorizationName { get; set; }
            public List<ReportSeccionViewModel> Sections { get; set; }
        }
    }
}
