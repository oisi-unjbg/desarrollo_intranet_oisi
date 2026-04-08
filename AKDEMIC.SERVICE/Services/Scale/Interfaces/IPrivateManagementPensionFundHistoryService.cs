using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Scale.Interfaces
{
    public interface IPrivateManagementPensionFundHistoryService
    {
        Task<PrivateManagementPensionFundHistory> Get(Guid id);
        Task<IEnumerable<PrivateManagementPensionFundHistory>> GetAll();
        Task<bool> AnyByName(Guid afp, string term, Guid? id = null);
        Task Insert(PrivateManagementPensionFundHistory privateManagementPensionFundHistory);
        Task Update(PrivateManagementPensionFundHistory privateManagementPensionFundHistory);
        Task Delete(PrivateManagementPensionFundHistory privateManagementPensionFundHistory);
        Task<DataTablesStructs.ReturnedData<object>> GetPayrollPrivateManagementPensionHistoryDatatable(DataTablesStructs.SentParameters sentParameters, string termCode = null ,string searchValue = null);
    }
}
