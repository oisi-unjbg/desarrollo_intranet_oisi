using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Templates.CafeteriaStudentManagment;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Cafeteria.Implementations
{
    public class CafeteriaStudentManagmentService : ICafeteriaStudentManagmentService
    {
        private ICafeteriaStudentManagmentRepository _cafeteriaStudentManagmentRepository;

        public CafeteriaStudentManagmentService(ICafeteriaStudentManagmentRepository cafeteriaStudentManagmentRepository)
        {
            _cafeteriaStudentManagmentRepository = cafeteriaStudentManagmentRepository;
        }
        public async Task Insert(CafeteriaStudentManagment cafeteriaStudentManagment)
        {
            await _cafeteriaStudentManagmentRepository.Insert(cafeteriaStudentManagment);
        }

        public async Task Update(CafeteriaStudentManagment cafeteriaStudentManagment)
        {
            await _cafeteriaStudentManagmentRepository.Update(cafeteriaStudentManagment);
        }

        public async Task<CafeteriaStudentManagment> FirstOrDefaultById(Guid id)
        {
            return await _cafeteriaStudentManagmentRepository.FirstOrDefaultById(id);
        }

        public async Task<CafeteriaStudentManagment> FirstOrDefaultByUserId(string userId)
        {
            return await _cafeteriaStudentManagmentRepository.FirstOrDefaultByUserId(userId);
        }

        public async Task<DataTablesStructs.ReturnedData<object>> GetAllStudentsByIdDatatable(DataTablesStructs.SentParameters sentParameters, Guid cafeteriaTermId, string searchValue = null)
        {
            return await _cafeteriaStudentManagmentRepository.GetAllStudentsByIdDatatable(sentParameters, cafeteriaTermId, searchValue);
        }

        public async Task DeleteByServiceTermId(Guid cafeteriaTermId)
        => await _cafeteriaStudentManagmentRepository.DeleteByServiceTermId(cafeteriaTermId);

        public async Task<DataTablesStructs.ReturnedData<object>> GetHistoricInstituionalWelfareDatatable(DataTablesStructs.SentParameters sentParameters, Guid termId, byte? sisfohClasification = null, Guid? categorizationLevelId = null, Guid? careerId = null)
        {
            return await _cafeteriaStudentManagmentRepository.GetHistoricInstituionalWelfareDatatable(sentParameters, termId, sisfohClasification,categorizationLevelId,careerId);
        }

        public async Task<DataTablesStructs.ReturnedData<object>> GetHistoricAssistanceDatatable(DataTablesStructs.SentParameters sentParameters, Guid termId, string date, byte? type, string searchValue = null)
        {
            return await _cafeteriaStudentManagmentRepository.GetHistoricAssistanceDatatable(sentParameters, termId, date, type, searchValue);
        }

        public async Task<CafeteriaStudentManagmentTemplate> GetChildrenById(Guid id)
        {
            return await _cafeteriaStudentManagmentRepository.GetChildrenById(id);
        }

        public async Task<bool> ExistInstitutionalStudent(Guid institutionalId)
        => await _cafeteriaStudentManagmentRepository.ExistInstitutionalStudent(institutionalId);
    }
}
