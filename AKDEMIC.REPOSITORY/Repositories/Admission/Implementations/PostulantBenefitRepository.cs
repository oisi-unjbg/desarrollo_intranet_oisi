using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Admission.Interfaces;
using Microsoft.EntityFrameworkCore;
using OpenXmlPowerTools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Admission.Implementations
{
    public class PostulantBenefitRepository : Repository<PostulantBenefit>, IPostulantBenefitRepository
    {
        public PostulantBenefitRepository(AkdemicContext context) : base(context)
        {
        }

        public async Task<PostulantBenefit> GetByDocument(string document)
            => await _context.PostulantBenefits.FirstOrDefaultAsync(x => x.Document == document);

        public async Task<DataTablesStructs.ReturnedData<object>> GetDatatable(DataTablesStructs.SentParameters sentParameters, string search = null)
        {
            Expression<Func<PostulantBenefit, dynamic>> orderByPredicate = null;

            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = (x) => x.Document;
                    break;
                case "1":
                    orderByPredicate = (x) => $"{x.PaternalSurname}{x.MaternalSurname}{x.Name}";
                    break;
                //case "2":
                //    orderByPredicate = (x) => x.PaternalSurname;
                //    break;
                //case "3":
                //    orderByPredicate = (x) => x.MaternalSurname;
                //    break;
                case "2":
                    orderByPredicate = (x) => x.ParentUser.UserName;
                    break;
                case "3":
                    orderByPredicate = (x) => x.ApplicationTerm.Name;
                    break;
                default:
                    break;
            }

            var query = _context.PostulantBenefits.AsNoTracking();

            if (!string.IsNullOrEmpty(search))
            {
                var normalizedSearch = search.ToUpper();
                query = query.Where(x => x.Document.ToUpper().Contains(normalizedSearch));
            }

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .Select(x => new
                {
                    id = x.Id,
                    document = x.Document,
                    name = x.Name,
                    paternalSurname = x.PaternalSurname,
                    maternalSurname = x.MaternalSurname,
                    fullname = $"{x.PaternalSurname} {x.MaternalSurname}, {x.Name}",
                    parentUserId = x.ParentUserId,
                    parentUser = x.ParentUser.UserName,
                    parentName = x.ParentUser.FullName,
                    applicationTermId = x.ApplicationTermId,
                    applicationTerm = x.ApplicationTerm.Name,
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
