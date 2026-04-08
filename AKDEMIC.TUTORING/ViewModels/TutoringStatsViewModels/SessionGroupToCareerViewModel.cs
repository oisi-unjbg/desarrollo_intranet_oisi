using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TUTORING.ViewModels.TutoringStatsViewModels
{
    public class SessionGroupToCareerViewModel
    {
        public Guid CareerId { get; set; }
        public List<int> ListGroupSession { get; set; }

        public SessionGroupToCareerViewModel()
        {
            ListGroupSession = new List<int>();
        }
    }
}
