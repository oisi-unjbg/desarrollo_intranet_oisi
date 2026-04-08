using System;

namespace AKDEMIC.LAURASSIA.ViewModels.Evaluations
{
    public class AnswersViewModel
    {
        public String Label { get; set; }

        public Boolean IsValid { get; set; }

        public Guid? OptionId { get; set; }
    }
}
