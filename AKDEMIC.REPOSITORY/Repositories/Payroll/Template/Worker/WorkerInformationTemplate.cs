using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.REPOSITORY.Repositories.Payroll.Template.WorkerRemuneration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Payroll.Template.Worker
{
    //Informacion del trabajador, con sus remuneraciones configuradas
    public class WorkerInformationTemplate
    {
        public Guid WorkerId { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public bool HasSP{ get; set; } //Tiene algun sistema de pension activo
        public List<WorkerRemunerationTemplate> WorkerRemunerations { get; set; }
        public WorkerRetirementSystemTemplate WorkerRetirementSystem{ get; set; } //El primer sistema de pensin que tenga activo
    }

    public class WorkerRetirementSystemTemplate
    {
        public Guid Id { get; set; }
        public byte RetirementSystem { get; set; } // CORE.Helpers.ConstantHelpers.RETIREMENT_SYSTEM.VALUES
        public DateTime JoiningDate { get; set; }
        public DateTime? LeavingDate { get; set; }
        public string UserId { get; set; }
        public bool Active { get; set; }
        //AFP
        public string AfpUserCode { get; set; } //CUSPP
        public Guid? PrivateManagementPensionFundId { get; set; }
        public string PrivateManagementPensionFundName { get; set; }
    }
}
