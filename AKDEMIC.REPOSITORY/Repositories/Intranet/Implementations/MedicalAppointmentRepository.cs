using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Intranet.Implementations
{
    public class MedicalAppointmentRepository : Repository<MedicalAppointment>, IMedicalAppointmentRepository
    {
        public MedicalAppointmentRepository(AkdemicContext context) : base(context)
        {
        }

        public async Task<DataTablesStructs.ReturnedData<object>> GetAllByUserDatatable(DataTablesStructs.SentParameters sentParameters, string userId, string searchValue = null)
        {

            Expression<Func<MedicalAppointment, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = (x) => x.Doctor.FullName;
                    break;
                case "1":
                    orderByPredicate = (x) => x.StartTimeMedicalCare;
                    break;
                case "2":
                    orderByPredicate = (x) => x.EndTimeMedicalCare;
                    break;
                case "3":
                    orderByPredicate = (x) => x.Attended;
                    break;
            }

            var query = _context.MedicalAppointments
                .Where(x => x.UserId == userId)
                .AsNoTracking();

            if (!string.IsNullOrEmpty(searchValue))
            {
                var searchTrim = searchValue.Trim();
                query = query.Where(x => x.Doctor.FullName.ToUpper().Contains(searchTrim.ToUpper()) ||
                                        x.Doctor.PaternalSurname.ToUpper().Contains(searchTrim.ToUpper()) ||
                                        x.Doctor.MaternalSurname.ToUpper().Contains(searchTrim.ToUpper()) ||
                                        x.Doctor.Name.ToUpper().Contains(searchTrim.ToUpper()));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    doctorFullName = x.Doctor.FullName,
                    startTimeMedicalCare = x.StartTimeMedicalCare.ToLocalDateTimeFormat(),
                    endTimeMedicalCare = x.EndTimeMedicalCare.ToLocalDateTimeFormat(),
                    x.Attended
                })
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .ToListAsync();

            int recordsTotal = data.Count;

            return new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };
        }
    }
}
