using System;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CurriculumViewModels
{
    public class EditCurriculumViewModel : AddCurriculumViewModel
    {
        public Guid Id { get; set; }

        public string CurriculumName { get; set; }
        public bool IsActive { get; set; }

        public bool IsNew { get; set; }

        public string Career { get; set; }

        public int Year { get; set; }

        public Guid FacultyId { get; set; }
        public bool HasCompetencies { get; set; }

        public bool EnableCreditsConfiguration { get; set; }

        public IFormFile CurricularDesingFile { get; set; }
        public string CurricularDesingFileUrl { get; set; }
    }
}
