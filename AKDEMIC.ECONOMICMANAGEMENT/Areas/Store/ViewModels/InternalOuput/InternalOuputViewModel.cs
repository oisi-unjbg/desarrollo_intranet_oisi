using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Store.ViewModels.InternalOuput
{
    public class InternalOuputViewModel
    {
        public Guid? Id { get; set; }
        public Guid DependencyId { get; set; }
        public string Dependency { get; set; }
        public string ToUserId { get; set; }
        public string ToUser { get; set; }
        public List<HeritageViewModel> Heritages { get; set; }
    }
}
