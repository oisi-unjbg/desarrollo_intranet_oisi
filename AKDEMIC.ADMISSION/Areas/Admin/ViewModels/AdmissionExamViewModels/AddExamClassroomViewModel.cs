using System;
using System.Collections.Generic;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.AdmissionExamViewModels
{
    public class AddExamClassroomViewModel
    {
        public Guid ClassroomId { get; set; }

        public int Vacancies { get; set; }

        public List<string> Teachers { get; set; }
        public List<Guid> Careers { get; set; }
    }
    public class AdmissionExamClassroomAssistancePdfViewModel
    {
        public string Img { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public int Weight { get; set; }
        public string DateEvaluation { get; set; }
        public List<AdmissionExamClassroomAssistanceDataViewModel> Rows { get; set; }
    }
    public class AdmissionExamClassroomAssistanceDataViewModel
    {
        public Guid? id { get; set; }
        public Guid classroomId { get; set; }
        public string classroom { get; set; }
        public string building { get; set; }
        public string campus { get; set; }
        public string teacherId { get; set; }
        public string teacherName { get; set; }
        public string picture { get; set; }
        public bool @checked { get; set; }
        public bool isPrincipal { get; set; }
        public bool isToday { get; set; }
    }
}
