using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.SurveyVIewModels
{
    public class SurveyDetailViewModel
    {
        public string Name { get; set; }
        public List<SurveyDetailItems> Items { get; set; }
    }
    public class SurveyDetailItems
    {
        public string Title { get; set; }
        public List<SurveyDetailQuestions> Questions { get; set; }
    }
    public class SurveyDetailQuestions
    {
        public string Description { get; set; }
        public int Type { get; set; }
        public List<SurveyDetailAnswers> Answers { get; set; }
    }
    public class SurveyDetailAnswers
    {
        public string Description { get; set; }
    }
}
