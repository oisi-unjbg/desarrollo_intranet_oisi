using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.ViewModels.Evaluations
{
    public class AddQuestionViewModel
    {
        public Guid ExamId { get; set; }
        public String Type { get; set; }
        public String Description { get; set; }
        public Decimal? Score { get; set; }
        public Guid? QuestionId { get; set; }
        public List<AnswersViewModel> Answers { get; set; }
        public Boolean ValidOption { get; set; }
    }
}
