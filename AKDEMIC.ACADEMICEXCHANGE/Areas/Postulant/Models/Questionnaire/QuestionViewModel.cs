using System;
using System.Collections.Generic;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Postulant.Models.Questionnaire
{
    public class QuestionViewModel
    {
        public Guid? Id { get; set; }
        public string Description { get; set; }
        public byte DescriptionType { get; set; }
        public byte Type { get; set; }

        public string DefaultTextValue { get; set; }

        public List<AnswerViewModel> Answers { get; set; }

        public Guid? QuestionnaireSectionId { get; set; }
    }
}
