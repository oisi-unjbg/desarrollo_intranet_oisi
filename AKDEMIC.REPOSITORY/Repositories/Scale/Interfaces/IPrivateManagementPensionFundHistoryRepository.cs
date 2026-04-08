using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.REPOSITORY.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Scale.Interfaces
{
    public interface IPrivateManagementPensionFundHistoryRepository : IRepository<PrivateManagementPensionFundHistory>
    {
        Task<bool> AnyByName(Guid afp, string term, Guid? id = null);
        Task<DataTablesStructs.ReturnedData<object>> GetPayrollPrivateManagementPensionHistoryDatatable(DataTablesStructs.SentParameters sentParameters, string termCode = null ,string searchValue = null);
    }
}
