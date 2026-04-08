using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Scale.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Scale.Implementations
{
    public class PrivateManagementPensionFundHistoryRepository : Repository<PrivateManagementPensionFundHistory>, IPrivateManagementPensionFundHistoryRepository
    {
        public PrivateManagementPensionFundHistoryRepository(AkdemicContext context) : base(context) { }

        public async Task<bool> AnyByName(Guid afp, string termcode, Guid? id = null)
        {
            return await _context.PrivateManagementPensionFundHistories.AnyAsync(x => x.PrivateManagementPensionFundId == afp && x.TermCode == termcode && x.Id != id);
        }

        public async Task<DataTablesStructs.ReturnedData<object>> GetPayrollPrivateManagementPensionHistoryDatatable(DataTablesStructs.SentParameters sentParameters, string termCode = null ,string searchValue = null)
        {
            Expression<Func<PrivateManagementPensionFundHistory, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.PrivateManagementPensionFund.Name);
                    break;
                case "1":
                    orderByPredicate = ((x) => x.CommissionPercentage);
                    break;
                case "2":
                    orderByPredicate = ((x) => x.AnnualCommissionPercentage);
                    break;
                case "3":
                    orderByPredicate = ((x) => x.InsurancePercentage);
                    break;
                case "4":
                    orderByPredicate = ((x) => x.ContributionPercentage);
                    break;
                case "5":
                    orderByPredicate = ((x) => x.InsurableAmount);
                    break;

            }

            var query = _context.PrivateManagementPensionFundHistories.AsNoTracking();

            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(x => x.PrivateManagementPensionFund.Name.ToUpper().Contains(searchValue.ToUpper()));
            }

            if(!string.IsNullOrEmpty(termCode) && termCode != "0")
            {
                query = query.Where(x => x.TermCode == termCode);
            }


            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    PrivateManagementPensionFundName = x.PrivateManagementPensionFund.Name,
                    CommissionPercentage = $"{x.CommissionPercentage} %",
                    AnnualCommissionPercentage = $"{x.AnnualCommissionPercentage} %",
                    InsurancePercentage = $"{x.InsurancePercentage} %",
                    ContributionPercentage = $"{x.ContributionPercentage} %",
                    x.InsurableAmount,
                    x.TermCode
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
