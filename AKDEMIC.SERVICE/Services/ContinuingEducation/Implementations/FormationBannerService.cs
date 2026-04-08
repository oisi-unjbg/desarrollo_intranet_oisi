using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.ContinuingEducation;
using AKDEMIC.REPOSITORY.Repositories.ContinuingEducation.Interfaces;
using AKDEMIC.SERVICE.Services.ContinuingEducation.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.ContinuingEducation.Implementations
{
    public class FormationBannerService : IFormationBannerService
    {
        private readonly IFormationBannerRepository _formationBannerRepository;
        public FormationBannerService(IFormationBannerRepository formationBannerRepository)
        {
            _formationBannerRepository = formationBannerRepository;
        }
        public Task Delete(Banner formationBanner)
            => _formationBannerRepository.Delete(formationBanner);

        public Task<Banner> Get(Guid id)
            => _formationBannerRepository.Get(id);

        public Task<IEnumerable<Banner>> GetAll()
            => _formationBannerRepository.GetAll();

        public Task<DataTablesStructs.ReturnedData<object>> GetAllFormationBannersDatatable(DataTablesStructs.SentParameters sentParameters, string searchValue = null)
            => _formationBannerRepository.GetAllFormationBannersDatatable(sentParameters, searchValue);

        public Task Insert(Banner formationBanner)
            => _formationBannerRepository.Insert(formationBanner);

        public Task Update(Banner formationBanner)
            => _formationBannerRepository.Update(formationBanner);
    }
}
