using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace AKDEMIC.ACADEMICEXCHANGE.ViewModels.ScholarshipViewModels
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
        public byte DescriptionType { get; set; }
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
        public Guid ScholarshipId { get; set; }
        public Guid QuestionnaireId { get; set; }
        public string ScholarshipName { get; set; }
    }
    /**************************************/

    public class QuestionnaireResolutionViewModel
    {
        public Guid ScholarshipId { get; set; }
        public Guid QuestionnaireId { get; set; }
        public string DNI { get; set; }
        public List<SectionResolutionViewModel> Sections { get; set; }
        public List<FilesViewModel> Files { get; set; }
    }

    public class FilesViewModel
    {
        public string Name { get; set; }
        public FormFileWrapper File { get; set; }
    }

    public class FormFileWrapper
    {
        public IFormFile FileWrapper { get; set; }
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
