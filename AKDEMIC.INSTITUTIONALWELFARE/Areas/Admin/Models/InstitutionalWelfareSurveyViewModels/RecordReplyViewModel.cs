using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstitutionalWelfareSurveyViewModels
{
    public class RecordReplyViewModel
    {
        public Guid RecordId { get; set; }
        public Guid StudentId{ get; set; }
        public byte SisfohClasification { get; set; }
        public IFormFile SisfohConstancy { get; set; }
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
