using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.EventViewModels
{
    public class StudentEventViewModel
    {
        public AssistanceEventDetailViewModel[] List { get; set; }
    }
    public class AssistanceEventDetailViewModel
    {
        public Guid Id { get; set; }
        public bool Absent { get; set; }
    }
}
