using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Enrollment.Implementations
{
    public class SpecialEnrollmentFeeDetailService : ISpecialEnrollmentFeeDetailService
    {
        private readonly ISpecialEnrollmentFeeDetailRepository _specialEnrollmentFeeDetailRepository;
        public SpecialEnrollmentFeeDetailService(ISpecialEnrollmentFeeDetailRepository specialEnrollmentFeeDetailRepository)
        {
            _specialEnrollmentFeeDetailRepository = specialEnrollmentFeeDetailRepository;
        }

        public async Task DeleteById(Guid id)
            => await _specialEnrollmentFeeDetailRepository.DeleteById(id);

        public async Task<SpecialEnrollmentFeeDetail> Get(Guid id)
            => await _specialEnrollmentFeeDetailRepository.Get(id);

        public async Task<List<SpecialEnrollmentFeeDetail>> GetAllByTerm(Guid termId)
            => await _specialEnrollmentFeeDetailRepository.GetAllByTerm(termId);

        public async Task<object> GetDataDatatable(DataTablesStructs.SentParameters sentParameters, Guid termId)
            => await _specialEnrollmentFeeDetailRepository.GetDataDatatable(sentParameters, termId);

        public async Task Insert(SpecialEnrollmentFeeDetail detail)
            => await _specialEnrollmentFeeDetailRepository.Insert(detail);

        public async Task Update(SpecialEnrollmentFeeDetail detail)
            => await _specialEnrollmentFeeDetailRepository.Update(detail);
    }
}
