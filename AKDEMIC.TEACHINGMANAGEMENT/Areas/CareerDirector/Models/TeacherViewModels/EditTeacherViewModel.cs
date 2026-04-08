using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Models.TeacherViewModels
{
    public class EditTeacherViewModel
    {
        public String Id { get; set; }
        public EditTeacherFieldsViewModel Fields { get; set; }
        public EditTeacherLaborFieldsViewModel LaborFields { get; set; }

        public TeacherInstructionViewModel TeacherInstruction { get; set; }
        public TeacherExperienceViewModel TeacherExperience { get; set; }
    }
}
