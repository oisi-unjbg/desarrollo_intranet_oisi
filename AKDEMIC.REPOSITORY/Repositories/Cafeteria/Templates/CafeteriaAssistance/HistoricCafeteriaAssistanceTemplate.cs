using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Cafeteria.Templates.CafeteriaAssistance
{
    public class HistoricCafeteriaAssistanceTemplate
    {
        public Guid CafeteriaStudentManagmentId { get; set; }
        public string UserName { get; set; }
        public string UserFullName { get; set; }

        public string CareerName { get; set; }

        public DateTime Date { get; set; }

        public int AbsentCount { get; set; }

    }
}
