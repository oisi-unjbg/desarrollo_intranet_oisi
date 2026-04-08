using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Models.TeacherViewModels
{
    public class TeacherInstructionViewModel
    {
        public IEnumerable<TeacherInstructionViewModel> TeacherInstructionsViewModels {get; set;}
        public Dictionary<bool, string> ListStates{ get; set; } = ConstantHelpers.TEACHER.TEACHER_STATES.VALUES;
        public Dictionary<int, string> ListLevelStudy { get; set; } = ConstantHelpers.TEACHER_LEVEL_STUDIE.VALUES;


        public Guid Id { get; set; }
        public int LevelStudy { get; set; }
        public string InstituteName { get; set; }
        public bool State { get; set; }
        public Guid CountryId { get; set; }
        public string CountryName { get; set; }
        public Country Country { get; set; }
        public string TimeFrame { get; set; }
        public string FilePath { get; set; }
        public IFormFile File { get; set; }

        public Guid TeacherInformationId { get; set; }
    }
}
