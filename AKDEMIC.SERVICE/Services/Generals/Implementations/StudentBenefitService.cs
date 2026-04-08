using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Generals.Implementations
{
    public class StudentBenefitService : IStudentBenefitService
    {
        private readonly IStudentBenefitRepository _studentBenefitRepository;
        public StudentBenefitService(IStudentBenefitRepository studentBenefitRepository)
        {
            _studentBenefitRepository = studentBenefitRepository;
        }

        public async Task DeleteById(Guid id)
            => await _studentBenefitRepository.DeleteById(id);

        public async Task<StudentBenefit> Get(Guid id)
            => await _studentBenefitRepository.Get(id);

        public async Task<object> GetDataDatatable(DataTablesStructs.SentParameters sentParameters, string search = null)
            => await _studentBenefitRepository.GetDataDatatable(sentParameters, search);

        public async Task<object> GetDataSelect2()
            => await _studentBenefitRepository.GetDataSelect2();

        public async Task Insert(StudentBenefit benefit)
            => await _studentBenefitRepository.Insert(benefit);

        public async Task Update(StudentBenefit benefit)
            => await _studentBenefitRepository.Update(benefit);
    }
}
