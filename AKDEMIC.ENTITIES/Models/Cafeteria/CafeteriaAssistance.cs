using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.ENTITIES.Models.Cafeteria
{
    public class CafeteriaAssistance
    {
        public Guid Id { get; set; }
        public Guid CafeteriaDayId { get; set; }
        public bool IsAbsent { get; set; }
        public CafeteriaDay CafeteriaDay { get; set; }

        public Guid CafeteriaStudentManagmentId { get; set; }

        public CafeteriaStudentManagment CafeteriaStudentManagment { get; set; }
    }
}
