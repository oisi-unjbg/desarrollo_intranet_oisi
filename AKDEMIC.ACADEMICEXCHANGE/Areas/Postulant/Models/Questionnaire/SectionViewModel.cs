using System;
using System.Collections.Generic;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Postulant.Models.Questionnaire
{
    public class SectionViewModel
    {
        public Guid? Id { get; set; }
        public Guid? QuestionnaireId { get; set; }
        public string Title { get; set; }
        public List<QuestionViewModel> Questions { get; set; }
    }
}
