using System;
using System.Collections.Generic;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Postulant.Models.Questionnaire
{
    public class ScholarshipViewModel
    {
        public Guid ScholarshipId { get; set; }
        public List<FilesViewModel> Files { get; set; }
    }
}
