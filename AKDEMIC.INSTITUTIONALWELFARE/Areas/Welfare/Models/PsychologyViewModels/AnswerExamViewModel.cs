using System;
using System.Collections.Generic;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.PsychologyViewModels
{
    public class AnswerExamViewModel
    {
        public Guid PsychologycalRecordId { get; set; }
        public List<PsychologyTestQuestionExamViewModel> ListAnswer { get; set; }
    }
}
