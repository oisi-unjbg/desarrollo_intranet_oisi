using AKDEMIC.CORE.Structs;
using AKDEMIC.REPOSITORY.Repositories.JobExchange.Templates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.JobExchange.Interfaces
{
    public interface IStudentGraduatedSurveyService
    {
        Task<StudentGraduatedStaticSurveyInformationTemplate> GetInformation(Guid id);
        Task<DataTablesStructs.ReturnedData<object>> GetStudentGraduatedSurveyDatatable(DataTablesStructs.SentParameters sentParameters, Guid studentId, Guid? termId, string searchValue = null);
        Task<DataTablesStructs.ReturnedData<object>> GetAdminStudentGraduatedSurveyDatatable(DataTablesStructs.SentParameters sentParameters, Guid? termId,Guid? careerId = null, string searchValue = null);
    }
}
