using System;
using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.SurveyManagementViewModels
{
    public class SurveyItemQuestionViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public bool Sended { get; set; }
        public List<QuestionViewModel> Questions { get; set; }
    }
}
