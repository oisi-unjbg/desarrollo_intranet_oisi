using AKDEMIC.CORE.Structs;
using AKDEMIC.REPOSITORY.Repositories.JobExchange.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.JobExchange.Templates;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.JobExchange.Implementations
{
    public class StudentGraduatedSurveyService: IStudentGraduatedSurveyService
    {
        private readonly IStudentGraduatedSurveyRepository _studentGraduatedSurveyRepository;
        public StudentGraduatedSurveyService(IStudentGraduatedSurveyRepository studentGraduatedSurveyRepository)
        {
            _studentGraduatedSurveyRepository = studentGraduatedSurveyRepository;
        }

        public Task<StudentGraduatedStaticSurveyInformationTemplate> GetInformation(Guid id)
            => _studentGraduatedSurveyRepository.GetInformation(id);
        public Task<DataTablesStructs.ReturnedData<object>> GetStudentGraduatedSurveyDatatable(DataTablesStructs.SentParameters sentParameters, Guid studentId, Guid? termId, string searchValue = null)
            => _studentGraduatedSurveyRepository.GetStudentGraduatedSurveyDatatable(sentParameters, studentId, termId, searchValue);

        public Task<DataTablesStructs.ReturnedData<object>> GetAdminStudentGraduatedSurveyDatatable(DataTablesStructs.SentParameters sentParameters, Guid? termId, Guid? careerId = null, string searchValue = null)
            => _studentGraduatedSurveyRepository.GetAdminStudentGraduatedSurveyDatatable(sentParameters, termId, careerId, searchValue);
    }
}
