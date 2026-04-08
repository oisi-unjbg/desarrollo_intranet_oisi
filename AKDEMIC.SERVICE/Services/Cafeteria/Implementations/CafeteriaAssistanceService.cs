using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Templates.CafeteriaAssistance;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Cafeteria.Implementations
{
    public class CafeteriaAssistanceService : ICafeteriaAssistanceService
    {
        private readonly ICafeteriaAssistanceRepository _cafeteriaTakeAssistanceRepository;

        public CafeteriaAssistanceService(ICafeteriaAssistanceRepository cafeteriaTakeAssistanceRepository)
        {
            _cafeteriaTakeAssistanceRepository = cafeteriaTakeAssistanceRepository;
        }

        public async Task Delete(Guid id)
        {
            await _cafeteriaTakeAssistanceRepository.DeleteById(id);
        }

        public async Task Insert(CafeteriaAssistance cafeteriaTakeAssistance)
        {
            await _cafeteriaTakeAssistanceRepository.Insert(cafeteriaTakeAssistance);
        }

        public async Task Update(CafeteriaAssistance cafeteriaTakeAssistance)
        {
            await _cafeteriaTakeAssistanceRepository.Update(cafeteriaTakeAssistance);
        }

        public async Task<bool> AnyByEnrollmentServiceTermId(Guid cafeteriaTermId)
            => await _cafeteriaTakeAssistanceRepository.AnyByEnrollmentServiceTermId(cafeteriaTermId);

        public async Task<bool> AnyByStudentAndDay(Guid studentId, Guid dayId)
            => await _cafeteriaTakeAssistanceRepository.AnyByStudentAndDay(studentId, dayId);

        public async Task<CafeteriaAssistance> FindByStudentAndDay(Guid studentId, Guid dayId)
        => await _cafeteriaTakeAssistanceRepository.FindByStudentAndDay(studentId, dayId);

        public async Task<object> GetCafeteriaStudentsWithServiceForAssistanceDatatableClientSide(Guid termId, Guid cafeteriaDayId)
            => await _cafeteriaTakeAssistanceRepository.GetCafeteriaStudentsWithServiceForAssistanceDatatableClientSide(termId, cafeteriaDayId);

        public async Task<List<HistoricCafeteriaAssistanceTemplate>> GetHistoricAssistance(Guid termId, string date, byte? type)
            => await _cafeteriaTakeAssistanceRepository.GetHistoricAssistance(termId, date, type);

        public async Task<List<CafeteriaAssistanceDetailTemplate>> GetAssistanceDetail(Guid studentId, string date)
            => await _cafeteriaTakeAssistanceRepository.GetAssistanceDetail(studentId, date);
    }
}
