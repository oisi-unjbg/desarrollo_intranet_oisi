using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.CategorizationLevelViewModels
{
    public class CategorizationViewModel
    {
        public Guid Id { get; set; }
        public Guid CategorizationLevelHeaderId { get; set; }
        public string Name { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }
    }
}
