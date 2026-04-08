using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.ConfigurationViewModels
{
    public class ConfigurationViewModel
    {
        //Teaching  Load Shifts
        public string EarlyShiftEnd { get; set; }
        public string LateShiftEnd { get; set; }
        public string NightShiftEnd { get; set; }
        public bool EvaluationByUnits { get; set; }
        public Guid ConceptPerformanceEvaluation { get; set; }
        public bool PerformanceEvaluationRequired { get; set; }
        public bool EnabledCurriculumCompetencie { get; set; }
        public bool ConferenceAttendanceManagement { get; set; }
        public int CareerDirectorGeneralAcademicYear { get; set; }
        public bool EnabledSyllabusValidation { get; set; }
        public bool EvaluationsByCompetence { get; set; }
        public bool EnableBulkSaveGrades { get; set; }
        public bool EnableTeacherUploadNonTeachingLoad { get; set; }
        public bool EnableUpdateClass { get; set; }

        public string LoginBackgroundImagePath { get; set; }

        [Display(Name = "Imagen de fondo del Login")]
        public IFormFile LoginBackgroundImage { get; set; }

        public List<CompetenceEvaluationViewmodel> Evaluations { get; set; }

        public List<CareerDirectorGeneralViewModel> CareerDirectorGenerals { get; set; }
        public List<string> CareerDirectorGeneralsIds { get; set; }
    }

    public class CareerDirectorGeneralViewModel
    {
        public string Id { get; set; }
        public string FullName { get; set; }
    }
}
