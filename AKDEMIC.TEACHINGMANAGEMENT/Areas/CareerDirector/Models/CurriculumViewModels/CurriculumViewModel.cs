using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Models.CurriculumViewModels
{
    public class CurriculumViewModel
    {
        public Guid Id { get; set; }
        public string Term { get; set; }
        public string Career { get; set; }
        public bool IsActive { get; set; }
    }
}
