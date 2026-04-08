using AKDEMIC.CORE.Structs;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Repositories.ContinuingEducation.Templates.FormationRegisterSection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.ContinuingEducation.Interfaces
{
    public interface IFormationRegisterSectionRepository:IRepository<ENTITIES.Models.ContinuingEducation.RegisterSection>
    {
        Task<FormationRegisterSectionTemplate> GetInformation(Guid id);
        Task<bool> AnyBySectionUser(Guid sectionId, string userId);
        Task<bool> AnyBySectionDni(Guid sectionId, string dni);
        Task<DataTablesStructs.ReturnedData<object>> GetUserRegisterSectionDatatable(DataTablesStructs.SentParameters sentParameters, Guid sectionId, string searchValue = null);
    }
}
