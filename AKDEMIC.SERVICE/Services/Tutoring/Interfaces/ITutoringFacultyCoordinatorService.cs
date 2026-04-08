using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Tutoring;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Tutoring.Interfaces
{
    public interface ITutoringFacultyCoordinatorService
    {
        Task<List<Guid>> GetCareersFromFacultyCoordinator(string userId);
        Task<TutoringFacultyCoordinator> Get(Guid id);
        Task<TutoringFacultyCoordinator> GetWithIncludes(Guid id);
        Task<bool> AnyByFacultyAndUser(Guid facultyId, string userId, Guid? id = null);
        Task<bool> AnyByFaculty(Guid facultyId, Guid? id = null);
        Task<bool> AnyByUser(string userId, Guid? id = null);
        Task<IEnumerable<TutoringFacultyCoordinator>> GetAll();
        Task Insert(TutoringFacultyCoordinator tutoringFacultyCoordinator);
        Task Update(TutoringFacultyCoordinator tutoringFacultyCoordinator);
        Task Delete(TutoringFacultyCoordinator tutoringFacultyCoordinator);

        Task<DataTablesStructs.ReturnedData<object>> GetAllFacultyCoordinatorsDatatable(DataTablesStructs.SentParameters sentParameters, string searchValue = null);
    }
}
