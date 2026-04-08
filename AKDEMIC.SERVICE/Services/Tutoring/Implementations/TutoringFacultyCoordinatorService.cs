using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.REPOSITORY.Repositories.Tutoring.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Tutoring.Implementations
{
    public class TutoringFacultyCoordinatorService : ITutoringFacultyCoordinatorService
    {
        private readonly ITutoringFacultyCoordinatorRepository _tutoringFacultyCoordinatorRepository;

        public TutoringFacultyCoordinatorService(ITutoringFacultyCoordinatorRepository tutoringFacultyCoordinatorRepository)
        {
            _tutoringFacultyCoordinatorRepository = tutoringFacultyCoordinatorRepository;
        }
        public Task<TutoringFacultyCoordinator> GetWithIncludes(Guid id)
            => _tutoringFacultyCoordinatorRepository.GetWithIncludes(id);
        public Task<bool> AnyByFacultyAndUser(Guid facultyId, string userId, Guid? id = null)
            => _tutoringFacultyCoordinatorRepository.AnyByFacultyAndUser(facultyId, userId, id);
        public Task<bool> AnyByFaculty(Guid facultyId, Guid? id = null)
            => _tutoringFacultyCoordinatorRepository.AnyByFaculty(facultyId, id);
        public Task<bool> AnyByUser(string userId, Guid? id = null)
            => _tutoringFacultyCoordinatorRepository.AnyByUser(userId, id);
        public Task Delete(TutoringFacultyCoordinator tutoringFacultyCoordinator)
            => _tutoringFacultyCoordinatorRepository.Delete(tutoringFacultyCoordinator);

        public Task<TutoringFacultyCoordinator> Get(Guid id)
            => _tutoringFacultyCoordinatorRepository.Get(id);

        public Task<IEnumerable<TutoringFacultyCoordinator>> GetAll()
            => _tutoringFacultyCoordinatorRepository.GetAll();

        public Task<DataTablesStructs.ReturnedData<object>> GetAllFacultyCoordinatorsDatatable(DataTablesStructs.SentParameters sentParameters, string searchValue = null)
            => _tutoringFacultyCoordinatorRepository.GetAllFacultyCoordinatorsDatatable(sentParameters, searchValue);

        public Task Insert(TutoringFacultyCoordinator tutoringFacultyCoordinator)
            => _tutoringFacultyCoordinatorRepository.Insert(tutoringFacultyCoordinator);

        public Task Update(TutoringFacultyCoordinator tutoringFacultyCoordinator)
            => _tutoringFacultyCoordinatorRepository.Update(tutoringFacultyCoordinator);

        public Task<List<Guid>> GetCareersFromFacultyCoordinator(string userId)
            => _tutoringFacultyCoordinatorRepository.GetCareersFromFacultyCoordinator(userId);
    }
}
