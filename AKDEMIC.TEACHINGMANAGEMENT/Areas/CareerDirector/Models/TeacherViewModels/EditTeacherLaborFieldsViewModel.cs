using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Models.TeacherViewModels
{
    public class EditTeacherLaborFieldsViewModel
    {
        public Dictionary<int, string> ListLaborTypes { get; set; } = ConstantHelpers.TEACHER.TEACHER_LABOR_TYPES.VALUES;
        public Dictionary<int, string> ListRegimes{ get; set; } = ConstantHelpers.TEACHER.TEACHER_REGIME.VALUES;
        public Dictionary<int, string> ListLaborConditions { get; set; } = ConstantHelpers.TEACHER.TEACHER_LABOR_CONDITIONS.VALUES;
        public Dictionary<int, string> ListCategories { get; set; } = ConstantHelpers.TEACHER.TEACHER_CATEGORIES.VALUES;
        public Dictionary<int, string> ListDedications { get; set; } = ConstantHelpers.TEACHER.TEACHER_DEDICATIONS.VALUES;        

        public Guid Id { get; set; }
        public int LaborType { get; set; }
        public int LaborRegime { get; set; }
        public int LaborCondition { get; set; }
        public int Category { get; set; }
        public String Dedication { get; set; }

        public Guid? DependencyId { get; set; }
        public Guid? CampusId { get; set; }
        public string Department { get; set; }

        public string SeatCode { get; set; }
        public string WorkerCode { get; set; }
        public string DateAdmission { get; set; }
        public string DateAppointment { get; set; }
        public string PathAppointment { get; set; }
        public IFormFile FileAppointment { get; set; }

        public string DatePromotion { get; set; }
        public string PathPromotion { get; set; }
        public IFormFile FilePromotion { get; set; }

        public int WorkloadHours { get; set; }
        public string WorkloadDedication { get; set; }


        public string ResolutionNumber { get; set; }
        public string ResolutionIssueDate { get; set; }
        public string PathResolution { get; set; }
        public IFormFile FileResolution { get; set; }


    }
}
