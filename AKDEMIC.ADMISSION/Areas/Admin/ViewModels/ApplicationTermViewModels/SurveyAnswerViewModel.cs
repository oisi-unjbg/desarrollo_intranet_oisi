using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.ApplicationTermViewModels
{
    public class SurveyAnswerViewModel
    {
        public Guid? Id { get; set; }
        public Guid SurveyQuestionId { get; set; }
        public string Description { get; set; }
    }
}
