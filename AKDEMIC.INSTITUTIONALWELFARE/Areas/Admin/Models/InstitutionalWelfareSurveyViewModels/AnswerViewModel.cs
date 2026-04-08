using System;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstitutionalWelfareSurveyViewModels
{
    public class AnswerViewModel
    {
        public Guid Id{ get; set; }
        public string Description { get; set; }
        public int Score { get; set; }
        public Guid? SelectedAnswer { get; set; }
    }
}
