using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.REPOSITORY.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Tutoring.Interfaces
{
    public interface ITutoringFacultyCoordinatorRepository:IRepository<TutoringFacultyCoordinator>
    {
        Task<List<Guid>> GetCareersFromFacultyCoordinator(string userId);
        Task<TutoringFacultyCoordinator> GetWithIncludes(Guid id);
        Task<bool> AnyByFacultyAndUser(Guid facultyId, string userId, Guid? id = null);
        Task<bool> AnyByFaculty(Guid facultyId, Guid? id = null);
        Task<bool> AnyByUser(string userId, Guid? id = null);
        Task<DataTablesStructs.ReturnedData<object>> GetAllFacultyCoordinatorsDatatable(DataTablesStructs.SentParameters sentParameters, string searchValue = null);
    }
}
