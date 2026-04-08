using System;
using System.Collections.Generic;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.AdmissionExamViewModels
{
    public class EditExamClassroomViewModel
    {
        public Guid Id { get; set; }

        public Guid ClassroomId { get; set; }

        public int Vacancies { get; set; }

        public List<string> Teachers { get; set; } = new List<string>();
        public List<Guid> Careers { get; set; } = new List<Guid>();
    }
}
