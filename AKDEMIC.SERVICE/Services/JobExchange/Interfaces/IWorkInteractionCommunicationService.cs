using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.ENTITIES.Models.Payroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.JobExchange.Interfaces
{
    public interface IWorkInteractionCommunicationService
    {
        Task<WorkInteractionCommunication> Get(Guid id);
        Task<IEnumerable<WorkInteractionCommunication>> GetAll();
        Task<bool> AnyByCareer(Guid careerId, Guid? id = null);
        Task Insert(WorkInteractionCommunication workInteractionCommunication);
        Task Update(WorkInteractionCommunication workInteractionCommunication);
        Task Delete(WorkInteractionCommunication workInteractionCommunication);
        Task<WorkInteractionCommunication> GetWorkInteractionByCareer(Guid careerId);
        Task<DataTablesStructs.ReturnedData<object>> GetAllDatatable(DataTablesStructs.SentParameters sentParameters, string searchValue = null);
    }
}
