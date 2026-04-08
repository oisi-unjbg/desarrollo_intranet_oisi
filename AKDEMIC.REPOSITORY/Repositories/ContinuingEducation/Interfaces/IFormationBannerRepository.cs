using AKDEMIC.CORE.Structs;
using AKDEMIC.REPOSITORY.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.ContinuingEducation.Interfaces
{
    public interface IFormationBannerRepository:IRepository<ENTITIES.Models.ContinuingEducation.Banner>
    {
        Task<DataTablesStructs.ReturnedData<object>> GetAllFormationBannersDatatable(DataTablesStructs.SentParameters sentParameters, string searchValue = null);
    }
}
