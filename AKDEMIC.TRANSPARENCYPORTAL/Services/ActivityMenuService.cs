using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.TRANSPARENCYPORTAL.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TRANSPARENCYPORTAL.Services
{
    public class ActivityMenuService : IActivityMenuService
    {
        private readonly AkdemicContext _context;

        public ActivityMenuService(AkdemicContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ActivityViewModel>> GetActivityMenu()
        {
            var menu = await _context.InstitutionalActivities
                .Select(x => new ActivityViewModel
                {
                    Title = x.Title,
                    Slug = x.Slug
                }).ToListAsync();

            return menu;
        }

        public async Task<IEnumerable<MenuViewModel>> GetFinancialStatementMenu()
        {
            var menu = await _context.FinancialStatements
               .Select(x => new MenuViewModel
               {
                   Title = x.Name,
                   Slug = x.Slug
               }).ToListAsync();

            return menu;
        }

        public async Task<IEnumerable<MenuViewModel>> GetSessionRecordMenu()
        {
            var menu = await _context.SessionRecords
                 .Select(x => new MenuViewModel
                 {
                     Title = x.Name,
                     Slug = x.Slug
                 }).ToListAsync();

            return menu;
        }
    }
}
