using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Extensions;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Cafeteria.Implementations
{
    public class CafeteriaWeekRepository : Repository<CafeteriaWeek>, ICafeteriaWeekRepository
    {
        public CafeteriaWeekRepository(AkdemicContext context) : base(context)
        {
        }

        public async Task<CafeteriaWeek> GetActiveWeek()
        {
            return await _context.CafeteriaWeeks.FirstOrDefaultAsync(x => (x.DateBegin.Date <= DateTime.UtcNow.Date && x.DateEnd.Date > DateTime.UtcNow));
        }


        public async Task DeleteByServiceTermId(Guid cafeteriaTermId)
        {
            var list = await _context.CafeteriaWeeks.Where(x => x.CafeteriaTermId == cafeteriaTermId).ToListAsync();

            _context.CafeteriaWeeks.RemoveRange(list);

            await _context.SaveChangesAsync();
        }
    }
}
