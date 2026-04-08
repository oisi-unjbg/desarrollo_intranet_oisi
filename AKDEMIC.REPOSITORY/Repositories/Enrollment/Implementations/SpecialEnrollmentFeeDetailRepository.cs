using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Enrollment.Implementations
{
    public class SpecialEnrollmentFeeDetailRepository : Repository<SpecialEnrollmentFeeDetail>, ISpecialEnrollmentFeeDetailRepository
    {
        public SpecialEnrollmentFeeDetailRepository(AkdemicContext context) : base(context)
        {
        }

        public async Task<List<SpecialEnrollmentFeeDetail>> GetAllByTerm(Guid termId)
        {
            var details = await _context.SpecialEnrollmentFeeDetails
                .Where(x => x.TermId == termId)
                .ToListAsync();
            return details;
        }

        public async Task<object> GetDataDatatable(DataTablesStructs.SentParameters sentParameters, Guid termId)
        {
            Expression<Func<SpecialEnrollmentFeeDetail, dynamic>> orderByPredicate = null;

            //switch (sentParameters.OrderColumn)
            //{
            //    case "0":
            //        orderByPredicate = (x) => x.MinCredits;
            //        break;
            //    case "1":
            //        orderByPredicate = (x) => x.MaxCredits;
            //        break;
            //    case "2":
            //        orderByPredicate = (x) => x.FeeNumber;
            //        break;
            //    case "3":
            //        orderByPredicate = (x) => x.IssueDate;
            //        break;
            //    case "4":
            //        orderByPredicate = (x) => x.DueDate;
            //        break;
            //    default:
            //        break;
            //}

            var query = _context.SpecialEnrollmentFeeDetails
                .Where(x => x.TermId == termId)
                .AsNoTracking();

            var recordsFiltered = await query.CountAsync();

            var data = await query
                //.OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .OrderBy(x => x.MinCredits).ThenBy(x => x.FeeNumber)
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .Select(x => new
                {
                    id = x.Id,
                    range = $"Rango: {x.MinCredits} - {x.MaxCredits} cred.",
                    minCredits = x.MinCredits,
                    maxCredits = x.MaxCredits,
                    feeNumber = x.FeeNumber,
                    dueDate = x.DueDate.ToLocalDateFormat(),
                    issueDate = x.IssueDate.ToLocalDateFormat()
                })
                .ToListAsync();

            return new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsFiltered
            };
        }
    }
}
