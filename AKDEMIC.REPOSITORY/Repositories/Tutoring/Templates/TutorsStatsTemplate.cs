using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Tutoring.Templates
{
    public class TutorsStatsTemplate
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string UserName { get; set; }
        public int TutoringStudents { get; set; }
        public int DataTutoringStudents { get; set; }
        public int MultipleSessions { get; set; }
        public string GroupSessions1 { get; set; }
        public string GroupSessions2 { get; set; }
        public string GroupSessions3 { get; set; }
        public string GroupSessions4 { get; set; }
        public string GroupSessions5 { get; set; }
        public string GroupSessions6 { get; set; }
        public string GroupSessions7 { get; set; }
        public string GroupSessions8 { get; set; }
        public string GroupSessions9 { get; set; }
        public string GroupSessions10 { get; set; }
        public string GroupSessions11 { get; set; }
        public string GroupSessions12 { get; set; }
        public string GroupSessions13 { get; set; }
        public int SingleSessions { get; set; }
        public int Referred { get; set; }
        public int Attended { get; set; }
    }
}
