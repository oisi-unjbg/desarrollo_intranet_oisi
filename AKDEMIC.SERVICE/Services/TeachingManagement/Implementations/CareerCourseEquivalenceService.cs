using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Templates.CareerCourseEquivalence;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.TeachingManagement.Implementations
{
    public class CareerCourseEquivalenceService : ICareerCourseEquivalenceService
    {
        private readonly ICareerCourseEquivalenceRepository _careerCourseEquivalenceRepository;

        public CareerCourseEquivalenceService(ICareerCourseEquivalenceRepository careerCourseEquivalenceRepository)
        {
            _careerCourseEquivalenceRepository = careerCourseEquivalenceRepository;
        }

        public async Task Delete(CareerCourseEquivalence entity)
            => await _careerCourseEquivalenceRepository.Delete(entity);

        public async Task<bool> Exist(Guid courseId, Guid equivalenceCoureId)
            => await _careerCourseEquivalenceRepository.Exist(courseId, equivalenceCoureId);

        public async Task<GenerateSectionResult> GenerateSections(Guid courseId)
            => await _careerCourseEquivalenceRepository.GenerateSections(courseId);

        public async Task<CareerCourseEquivalence> Get(Guid id)
            => await _careerCourseEquivalenceRepository.Get(id);

        public async Task<DataTablesStructs.ReturnedData<object>> GetCourseEquivalenceDataTable(DataTablesStructs.SentParameters parameters, Guid courseId)
            => await _careerCourseEquivalenceRepository.GetCourseEquivalenceDataTable(parameters, courseId);

        public async Task<DataTablesStructs.ReturnedData<object>> GetCoursesDataTable(DataTablesStructs.SentParameters parameters, Guid? careerId, Guid? curriclumId, string search)
            => await _careerCourseEquivalenceRepository.GetCoursesDataTable(parameters, careerId, curriclumId, search);

        public async Task Insert(CareerCourseEquivalence entity)
            => await _careerCourseEquivalenceRepository.Insert(entity);

        public async Task Update(CareerCourseEquivalence entity)
            => await _careerCourseEquivalenceRepository.Update(entity);
    }
}
