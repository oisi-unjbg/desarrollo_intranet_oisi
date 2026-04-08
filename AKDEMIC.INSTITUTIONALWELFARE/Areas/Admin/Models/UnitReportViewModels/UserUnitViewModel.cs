using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.UnitReportViewModels
{
    public class UserUnitViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public Guid SpecialtyId { get; set; }
        public string SpecialtyName { get; set; }
    }
}
