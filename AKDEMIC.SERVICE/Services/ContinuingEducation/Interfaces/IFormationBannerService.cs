using AKDEMIC.CORE.Structs;
using AKDEMIC.REPOSITORY.Repositories.ContinuingEducation.Templates.FormationSection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.ContinuingEducation.Interfaces
{
    public interface IFormationBannerService
    {
        Task<ENTITIES.Models.ContinuingEducation.Banner> Get(Guid id);
        Task<IEnumerable<ENTITIES.Models.ContinuingEducation.Banner>> GetAll();
        Task Insert(ENTITIES.Models.ContinuingEducation.Banner formationBanner);
        Task Update(ENTITIES.Models.ContinuingEducation.Banner formationBanner);
        Task Delete(ENTITIES.Models.ContinuingEducation.Banner formationBanner);
        Task<DataTablesStructs.ReturnedData<object>> GetAllFormationBannersDatatable(DataTablesStructs.SentParameters sentParameters, string searchValue = null);
    }
}
