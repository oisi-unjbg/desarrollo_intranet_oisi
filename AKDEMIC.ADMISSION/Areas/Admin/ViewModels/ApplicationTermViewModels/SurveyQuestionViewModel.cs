using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.ApplicationTermViewModels
{
    public class SurveyQuestionViewModel
    {
        public Guid? Id { get; set; }
        public Guid SurveyId { get; set; }
        public string Description { get; set; }
        public byte Type { get; set; }
        public List<SurveyAnswerViewModel> SurveyAnswers { get; set; }
    }
}
