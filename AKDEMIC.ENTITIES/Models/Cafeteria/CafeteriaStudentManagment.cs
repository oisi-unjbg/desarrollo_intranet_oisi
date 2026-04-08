using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.InstitutionalWelfare;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.ENTITIES.Models.Cafeteria
{
    public class CafeteriaStudentManagment
    {
        public Guid Id { get; set; }
        public Guid InstitutionalRecordCategorizationByStudentId { get; set; }
        public InstitutionalRecordCategorizationByStudent InstitutionalRecordCategorizationByStudent { get; set; }
        public byte Status { get; set; }

        public ICollection<CafeteriaAssistance> CafeteriaAssistances { get; set; }
    }
}
