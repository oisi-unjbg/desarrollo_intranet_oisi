using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Payroll;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Interfaces;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using DocumentFormat.OpenXml.Office2010.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Cafeteria.Implementations
{

    public class CafeteriaTermService : ICafeteriaTermService
    {
        private readonly ICafeteriaTermRepository _cafeteriaServiceEnrollmentTermRepository;

        public CafeteriaTermService(ICafeteriaTermRepository cafeteriaServiceEnrollmentTermRepository)
        {
            _cafeteriaServiceEnrollmentTermRepository = cafeteriaServiceEnrollmentTermRepository;
        }

        public async Task Delete(Guid id)
        {
            await _cafeteriaServiceEnrollmentTermRepository.DeleteById(id);
        }


        public async Task<CafeteriaTerm> Get(Guid id)
        {
            return await _cafeteriaServiceEnrollmentTermRepository.Get(id);
        }

        public async Task<CafeteriaTerm> GetActiveCafeteriaTerm()
        {
            return await _cafeteriaServiceEnrollmentTermRepository.GetActiveCafeteriaTerm();
        }

        public async Task<DataTablesStructs.ReturnedData<object>> GetCafeteriaTermDatatable(DataTablesStructs.SentParameters sentParameters, string searchValue = null)
        {
            return await _cafeteriaServiceEnrollmentTermRepository.GetCafeteriaTermDatatable(sentParameters, searchValue);
        }

        public async Task<DataTablesStructs.ReturnedData<object>> GetCafeteriaTermByStudentDatatable(DataTablesStructs.SentParameters sentParameters, Guid studentId, string searchValue = null)
        {
            return await _cafeteriaServiceEnrollmentTermRepository.GetCafeteriaTermByStudentDatatable(sentParameters, studentId, searchValue);
        }

        public async Task<object> GetCustom(Guid id)
        {
            return await _cafeteriaServiceEnrollmentTermRepository.GetCustom(id);
        }

        public async Task Insert(CafeteriaTerm cafeteriaServiceEnrollmentTerm)
        {
            await _cafeteriaServiceEnrollmentTermRepository.Insert(cafeteriaServiceEnrollmentTerm);
        }

        public async Task Update(CafeteriaTerm cafeteriaServiceEnrollmentTerm)
        {
            await _cafeteriaServiceEnrollmentTermRepository.Update(cafeteriaServiceEnrollmentTerm);
        }

        public async Task<bool> AnyByTerm(Guid termId)
        {
            return await _cafeteriaServiceEnrollmentTermRepository.AnyByTerm(termId);
        }

    }
}
