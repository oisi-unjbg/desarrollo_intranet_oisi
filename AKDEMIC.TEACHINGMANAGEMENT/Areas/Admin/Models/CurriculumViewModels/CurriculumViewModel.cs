using System;
using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CurriculumViewModels
{
    public class CurriculumViewModel
    {
        public Guid Id { get; set; }
        public string Term { get; set; }
        public string Career { get; set; }
        public bool IsActive { get; set; }
        public List<CompetencieViewModel> Competencies { get; set; }
    }
}
