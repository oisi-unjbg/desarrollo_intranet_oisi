using AKDEMIC.CORE.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.VisitManagement.Templates.Visit
{    
    public class VisitTemplate
    {
        public string Dni { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
        public string Name { get; set; }
        public string WorkPosition { get; set; }
        public byte Type { get; set; }
        public string Ruc { get; set; }
        public DateTime VisitDate { get; set; }
        public TimeSpan VisitTime { get; set; }
        public string DependencyName { get; set; }
        public string UserName { get; set; }
        public string Reason { get; set; }
    }
}
