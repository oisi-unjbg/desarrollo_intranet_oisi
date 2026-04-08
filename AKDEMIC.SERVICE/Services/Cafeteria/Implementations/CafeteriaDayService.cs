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
    public class CafeteriaDayService : ICafeteriaDayService
    {
        private readonly ICafeteriaDayRepository _cafeteriaDayRepository;

        public CafeteriaDayService(ICafeteriaDayRepository cafeteriaDayRepository)
        {
            _cafeteriaDayRepository = cafeteriaDayRepository;
        }

        public async Task Delete(Guid id)
        {
            await _cafeteriaDayRepository.DeleteById(id);
        }

        public async Task<CafeteriaDay> FirstOrDefaultById(Guid id)
        {
            return await _cafeteriaDayRepository.FirstOrDefaultById(id);
        }

        public async Task<CafeteriaDay> GetDayByDateTime(DateTime dateTime)
        {
            return await _cafeteriaDayRepository.GetDayByDateTime(dateTime);
        }

        public async Task Insert(CafeteriaDay cafeteriaDay)
        {
            await _cafeteriaDayRepository.Insert(cafeteriaDay);
        }

        public async Task Update(CafeteriaDay cafeteriaDay)
        {
            await _cafeteriaDayRepository.Update(cafeteriaDay);
        }

        public async Task DeleteByServiceTermId(Guid cafeteriaTermId)
        => await _cafeteriaDayRepository.DeleteByServiceTermId(cafeteriaTermId);

        public async Task<CafeteriaDay> GetActiveDayAndTurn(Guid cafeteriaWeekId)
        => await  _cafeteriaDayRepository.GetActiveDayAndTurn(cafeteriaWeekId);

        public async Task<DataTablesStructs.ReturnedData<object>> GetTurnDatatable(DataTablesStructs.SentParameters sentParameters, Guid cafeteriaTermId, string date)
        {
            return await _cafeteriaDayRepository.GetTurnDatatable(sentParameters, cafeteriaTermId, date);
        }
    }
}
