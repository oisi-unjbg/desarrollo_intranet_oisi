using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.ApplicationTermViewModels
{
    public class SurveyViewModel
    {
        public Guid? Id { get; set; }
        public Guid ApplicationTermId { get; set; }
        public string Name { get; set; }
        public List<SurveyQuestionViewModel> SurveyQuestions{ get; set; }
        public bool AnyAnswerByUser { get; set; }
    }
}
