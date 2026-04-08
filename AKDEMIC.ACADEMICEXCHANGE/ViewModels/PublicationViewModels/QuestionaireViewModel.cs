using System;
using System.Collections.Generic;

namespace AKDEMIC.ACADEMICEXCHANGE.ViewModels.PublicationViewModels
{
    public class SectionVm
    {
        public Guid Id { get; set; }
        public Guid QuestionnaireId { get; set; }
        public string Title { get; set; }
        public List<QuestionVm> Questions { get; set; }
    }
    public class QuestionVm
    {
        public string Description { get; set; }
        public Guid Id { get; set; }
        public byte Type { get; set; }
        public Guid QuestionnaireSectionId { get; set; }
        public List<AnswersVm> Answers { get; set; }
    }
    public class AnswersVm
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
    }
    public class RespondQuestionnaireViewModel
    {
        public Guid AcademicAgreementId { get; set; }
        public string DocumentUrl { get; set; }
        public Guid QuestionnaireId { get; set; }
        public string DNI { get; set; }
    }
    /**************************************/
    public class QuestionnaireResolutionViewModel
    {
        public Guid AcademicAgreementId { get; set; }
        public Guid QuestionnaireId { get; set; }
        public string DNI { get; set; }
        //public bool Solved { get; set; }
        public List<SectionResolutionViewModel> Sections { get; set; }
    }

    public class SectionResolutionViewModel
    {
        public string Title { get; set; }
        public List<QuestionResolutionViewModel> Questions { get; set; }
    }

    public class QuestionResolutionViewModel
    {
        public Guid Id { get; set; }
        public int Type { get; set; }
        public string Description { get; set; }
        public string Response { get; set; }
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
