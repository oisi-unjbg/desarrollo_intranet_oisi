using System;
using System.Collections.Generic;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.Questionnaire
{
    public class QuestionViewModel
    {
        public Guid? Id { get; set; }
        public string Description { get; set; }
        public byte? DescriptionType { get; set; }
        public bool CanEdit { get; set; }
        public bool IsStatic { get; set; }
        public byte Type { get; set; }
        public IEnumerable<AnswerViewModel> Answers { get; set; }

        public Guid? QuestionnaireSectionId { get; set; }
    }
}
