using System;
using System.Collections.Generic;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.Questionnaire
{
    public class SectionViewModel
    {
        public string Action { get; set; }
        public Guid? Id { get; set; }
        public bool CanEdit { get; set; }
        public bool IsStatic { get; set; }
        public Guid? QuestionnaireId { get; set; }
        public string Title { get; set; }
        public IEnumerable<QuestionViewModel> Questions { get; set; }
    }
}
