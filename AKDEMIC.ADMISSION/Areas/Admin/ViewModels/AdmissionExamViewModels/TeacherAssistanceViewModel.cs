using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.AdmissionExamViewModels
{
    public class TeacherAssistanceViewModel
    {
        public List<string> LstToAdd { get; set; } = new List<string>();
        public List<string> LstToAvoid { get; set; } = new List<string>();
    }
}
