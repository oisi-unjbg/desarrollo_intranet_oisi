using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Models.CurriculumViewModels
{
    public class ImportCurriculumViewModel
    {
        public Guid Term { get; set; }
        public Guid Career { get; set; }
        public Guid Import { get; set; }
    }
}
