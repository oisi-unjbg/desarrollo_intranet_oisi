using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Repositories.JobExchange.Templates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.JobExchange.Interfaces
{
    public interface IStudentGraduatedSurveyRepository:IRepository<StudentGraduatedSurvey>
    {
        Task<StudentGraduatedStaticSurveyInformationTemplate> GetInformation(Guid id);
        Task<DataTablesStructs.ReturnedData<object>> GetStudentGraduatedSurveyDatatable(DataTablesStructs.SentParameters sentParameters, Guid studentId, Guid? termId, string searchValue = null);
        Task<DataTablesStructs.ReturnedData<object>> GetAdminStudentGraduatedSurveyDatatable(DataTablesStructs.SentParameters sentParameters, Guid? termId, Guid? careerId = null, string searchValue = null);
    }
}
