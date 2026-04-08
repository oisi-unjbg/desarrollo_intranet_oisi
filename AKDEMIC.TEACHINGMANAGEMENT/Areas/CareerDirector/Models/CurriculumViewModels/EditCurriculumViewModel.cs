using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Models.CurriculumViewModels
{
    public class EditCurriculumViewModel : AddCurriculumViewModel
    {
        public Guid Id { get; set; }

        public bool IsActive { get; set; }

        public bool IsNew { get; set; }

        public string Career { get; set; }

        public int Year { get; set; }

        public Guid FacultyId { get; set; }
    }
}
