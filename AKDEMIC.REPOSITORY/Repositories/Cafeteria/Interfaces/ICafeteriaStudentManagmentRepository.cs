using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Templates.CafeteriaStudentManagment;
using Amazon.S3.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Cafeteria.Interfaces
{
    public interface ICafeteriaStudentManagmentRepository : IRepository<CafeteriaStudentManagment>
    {
        Task<CafeteriaStudentManagment> FirstOrDefaultById(Guid id);
        Task<CafeteriaStudentManagment> FirstOrDefaultByUserId(string userId);

        Task<DataTablesStructs.ReturnedData<object>> GetAllStudentsByIdDatatable(DataTablesStructs.SentParameters sentParameters, Guid serviceTermId, string searchValue = null);

        Task DeleteByServiceTermId(Guid enrollmentServiceTermId);

        Task<DataTablesStructs.ReturnedData<object>> GetHistoricInstituionalWelfareDatatable(DataTablesStructs.SentParameters sentParameters, Guid termId, byte? sisfohClasification = null, Guid? categorizationLevelId = null, Guid? careerId = null);

        Task<DataTablesStructs.ReturnedData<object>> GetHistoricAssistanceDatatable(DataTablesStructs.SentParameters sentParameters, Guid termId, string date , byte? type, string searchValue = null);

        Task<CafeteriaStudentManagmentTemplate> GetChildrenById(Guid id);

        Task<bool> ExistInstitutionalStudent(Guid institutionalId);
    }
}
