using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Tutoring.Templates
{
    public class TutoringStudentStatsTemplate
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string UserName { get; set; }
        public int MultipleSessions { get; set; }
        public string Career { get; set; }
        public int SingleSessions { get; set; }
        public int Referred { get; set; }
        public int Attended { get; set; }
    }
}
