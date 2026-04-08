using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstitutionalWelfareSurveyViewModels
{
    public class QuestionToEvaluateViewModel
    {
        public Guid RecordId { get; set; }
        public Guid StudentId { get; set; }
        public Guid TermId { get; set; }
        public List<DataViewModel> ListRendered { get; set; }
    }
    public class DataViewModel
    {
        public Guid Id { get; set; }
        public int Score { get; set; }
    }
  
}
