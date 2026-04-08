using System;
using System.Collections.Generic;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.AdmissionViewModels
{
    public class CurriculumAreaViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public List<AdmissionExamViewModel> AdmissionExam { get; set; }
}
}
