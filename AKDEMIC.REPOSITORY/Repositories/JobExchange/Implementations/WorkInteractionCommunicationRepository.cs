using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.ENTITIES.Models.Payroll;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.JobExchange.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Payroll.Interfaces;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.JobExchange.Implementations
{
    public class WorkInteractionCommunicationRepository : Repository<WorkInteractionCommunication>, IWorkInteractionCommunicationRepository
    {
        public WorkInteractionCommunicationRepository(AkdemicContext context) : base(context) { }

        public async Task<DataTablesStructs.ReturnedData<object>> GetAllDatatable(DataTablesStructs.SentParameters sentParameters, string searchValue = null)
        {
            Expression<Func<WorkInteractionCommunication, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {

                case "0":
                    orderByPredicate = ((x) => x.CreationDate);
                    break;
                case "1":
                    orderByPredicate = (x) => x.Name;
                    break;
                case "2":
                    orderByPredicate = ((x) => x.Description);
                    break;
                case "3":
                    orderByPredicate = ((x) => x.Link);
                    break;
                case "4":
                    orderByPredicate = ((x) => x.Career.Name);
                    break;
            }

            var query = _context.WorkInteractionCommunications.AsNoTracking();

            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(x => x.Name.ToUpper().Contains(searchValue.ToUpper())
                                    || x.Description.ToUpper().Contains(searchValue.ToUpper()));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    CreationDateStr = x.CreationDate.ToLocalDateFormat(),
                    x.Name,
                    x.Description,
                    x.Link,
                    CareerName = x.Career.Name,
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

        public async Task<WorkInteractionCommunication> GetWorkInteractionByCareer(Guid careerId)
        {
            return await _context.WorkInteractionCommunications
               .Where(x => x.CareerId == careerId)
               .FirstOrDefaultAsync();
        }

        public async Task<bool> AnyByCareer(Guid careerId, Guid? id = null)
        {
            return await _context.WorkInteractionCommunications.AnyAsync(x => x.CareerId == careerId && x.Id != id);
        }


    }
}
