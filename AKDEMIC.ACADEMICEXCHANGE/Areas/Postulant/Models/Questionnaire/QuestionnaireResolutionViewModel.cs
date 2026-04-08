using System;
using System.Collections.Generic;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Postulant.Models.Questionnaire
{
    public class QuestionnaireResolutionViewModel
    {
        public Guid ScholarshipId { get; set; }
        public Guid QuestionnaireId { get; set; }
        public bool IsObserved { get; set; }
        public List<SectionResolutionViewModel> Sections { get; set; }
    }

    public class SectionResolutionViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public List<QuestionResolutionViewModel> Questions { get; set; }
    }

    public class QuestionResolutionViewModel
    {
        public Guid Id { get; set; }
        public int Type { get; set; }
        public string Description { get; set; }
        public string Response { get; set; }
        public bool Disabled { get; set; }
        public List<AnswerResolutionViewModel> Answers { get; set; }
        public List<Guid> Selection { get; set; }
    }

    public class AnswerResolutionViewModel
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
        public bool Selected { get; set; }
    }
}
