using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Interfaces;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Cafeteria.Implementations
{
    public class CafeteriaWeekService : ICafeteriaWeekService
    {
        private ICafeteriaWeekRepository _cafeteriaServiceEnrollmentTermScheduleRepository;
        public CafeteriaWeekService(ICafeteriaWeekRepository cafeteriaServiceEnrollmentTermScheduleRepository)
        {
            _cafeteriaServiceEnrollmentTermScheduleRepository = cafeteriaServiceEnrollmentTermScheduleRepository;
        }

        public async Task<CafeteriaWeek> Get(Guid id)
        {
            return await _cafeteriaServiceEnrollmentTermScheduleRepository.Get(id);
        }

        public async Task Update(CafeteriaWeek week)
        {
            await _cafeteriaServiceEnrollmentTermScheduleRepository.Update(week);
        }

        public async Task Insert(CafeteriaWeek week)
        {
            await _cafeteriaServiceEnrollmentTermScheduleRepository.Insert(week);
        }

        public async Task<CafeteriaWeek> GetActiveWeek()
        {
            return await _cafeteriaServiceEnrollmentTermScheduleRepository.GetActiveWeek();
        }

        public async Task DeleteByServiceTermId(Guid enrollmentServiceTermId)
        => await _cafeteriaServiceEnrollmentTermScheduleRepository.DeleteByServiceTermId(enrollmentServiceTermId);

        public async Task<CafeteriaWeek> Add(CafeteriaWeek cafeteriaServiceEnrollmentTermSchedule)
        => await _cafeteriaServiceEnrollmentTermScheduleRepository.Add(cafeteriaServiceEnrollmentTermSchedule);
    }
}
