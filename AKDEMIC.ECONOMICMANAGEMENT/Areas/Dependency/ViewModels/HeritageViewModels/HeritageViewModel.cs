using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Dependency.ViewModels.HeritageViewModels
{
    public class HeritageViewModel
    {
        public Guid CatalogItemId { get; set; }
        public Guid DependencyId { get; set; }
        public string PecosaCode { get; set; }
        public string Ubication { get; set; }
        public string Code { get; set; }
    }
}
