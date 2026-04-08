using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Templates.CareerCourseEquivalence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces
{
    public interface ICareerCourseEquivalenceService
    {
        Task Insert(CareerCourseEquivalence entity);
        Task Update(CareerCourseEquivalence entity);
        Task Delete(CareerCourseEquivalence entity);
        Task<CareerCourseEquivalence> Get(Guid id);
        Task<DataTablesStructs.ReturnedData<object>> GetCoursesDataTable(DataTablesStructs.SentParameters parameters, Guid? careerId, Guid? curriclumId, string search);
        Task<DataTablesStructs.ReturnedData<object>> GetCourseEquivalenceDataTable(DataTablesStructs.SentParameters parameters, Guid courseId);
        Task<bool> Exist(Guid courseId, Guid equivalenceCoureId);
        Task<GenerateSectionResult> GenerateSections(Guid courseId);
    }
}
