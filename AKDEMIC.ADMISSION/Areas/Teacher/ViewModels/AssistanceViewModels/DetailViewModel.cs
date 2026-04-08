using System;
using System.Collections.Generic;

namespace AKDEMIC.ADMISSION.Areas.Teacher.ViewModels.AssistanceViewModels
{
    public class DetailViewModel
    {
        public Guid Id { get; set; }

        public string Exam { get; set; }

        public string Date { get; set; }

        public string Classroom { get; set; }

        public string Campus { get; set; }
    }
    public class AdmissionExamAssistancePdfViewModel
    {
        public DetailViewModel Details { get; set; }
        public string Logo { get;  set; }
        public List<PostulantViewModel> Postulants { get;  set; }
    }
}
