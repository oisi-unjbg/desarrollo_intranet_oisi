using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstitutionalWelfareSurveyViewModels
{
    public class RecordViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public Guid CategorizationLevelHeaderId { get; set; }
    }
}
