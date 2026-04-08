using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.REPOSITORY.Repositories.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Admission.Implementations
{
    public class PostulantBenefitService : IPostulantBenefitService
    {
        private IPostulantBenefitRepository _postulantBenefitRepository;
        public PostulantBenefitService(IPostulantBenefitRepository postulantBenefitRepository)
        {
            _postulantBenefitRepository = postulantBenefitRepository;
        }

        public async Task DeleteById(Guid id)
            => await _postulantBenefitRepository.DeleteById(id);

        public async Task<PostulantBenefit> Get(Guid id)
            => await _postulantBenefitRepository.Get(id);

        public async Task<PostulantBenefit> GetByDocument(string document)
            => await _postulantBenefitRepository.GetByDocument(document);

        public async Task<DataTablesStructs.ReturnedData<object>> GetDatatable(DataTablesStructs.SentParameters sentParameters, string search = null)
            => await _postulantBenefitRepository.GetDatatable(sentParameters, search);

        public async Task Insert(PostulantBenefit postulantBenefit)
            => await _postulantBenefitRepository.Insert(postulantBenefit);

        public async Task Update(PostulantBenefit postulantBenefit)
            => await _postulantBenefitRepository.Update(postulantBenefit);
    }
}
