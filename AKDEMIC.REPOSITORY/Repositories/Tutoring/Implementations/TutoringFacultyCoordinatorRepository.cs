using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Tutoring.Interfaces;
using AKDEMIC.WEBSERVICE.Services.Chat.Models.Request;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Tutoring.Implementations
{
    public class TutoringFacultyCoordinatorRepository : Repository<TutoringFacultyCoordinator>, ITutoringFacultyCoordinatorRepository
    {
        public TutoringFacultyCoordinatorRepository(AkdemicContext context) : base(context) { }

        public async Task<TutoringFacultyCoordinator> GetWithIncludes(Guid id)
        {
            return await _context.TutoringFacultyCoordinators
                .Include(x => x.User)
                .Include(x => x.Faculty)
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
        }
        public async Task<bool> AnyByFacultyAndUser(Guid facultyId, string userId, Guid? id = null)
        {
            return await _context.TutoringFacultyCoordinators.AnyAsync(x => x.FacultyId == facultyId && x.UserId == userId && x.Id != id);
        }

        public async Task<bool> AnyByFaculty(Guid facultyId, Guid? id = null)
        {
            return await _context.TutoringFacultyCoordinators.AnyAsync(x => x.FacultyId == facultyId && x.Id != id);
        }

        public async Task<bool> AnyByUser(string userId, Guid? id = null)
        {
            return await _context.TutoringFacultyCoordinators.AnyAsync(x => x.UserId == userId && x.Id != id);
        }

        public async Task<DataTablesStructs.ReturnedData<object>> GetAllFacultyCoordinatorsDatatable(DataTablesStructs.SentParameters sentParameters, string searchValue = null)
        {
            Expression<Func<TutoringFacultyCoordinator, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.User.UserName);
                    break;
                case "1":
                    orderByPredicate = (x) => x.User.FullName;
                    break;
                case "2":
                    orderByPredicate = ((x) => x.User.Dni);
                    break;
                case "3":
                    orderByPredicate = ((x) => x.Faculty.Name);
                    break;
            }

            var query = _context.TutoringFacultyCoordinators.AsNoTracking();

            if (!string.IsNullOrEmpty(searchValue))
            {
                var trimSearch = searchValue.Trim();
                query = query.Where(x => x.User.Name.ToUpper().Contains(trimSearch.ToUpper()) || 
                                         x.User.PaternalSurname.ToUpper().Contains(trimSearch.ToUpper()) ||
                                         x.User.MaternalSurname.ToUpper().Contains(trimSearch.ToUpper()) ||
                                         x.User.FullName.ToUpper().Contains(trimSearch.ToUpper()));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    x.User.UserName,
                    x.User.FullName,
                    x.User.Dni,
                    FacultyName = x.Faculty.Name,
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

        public async Task<List<Guid>> GetCareersFromFacultyCoordinator(string userId)
        {
            var faculties = await _context.TutoringFacultyCoordinators
                .Where(x => x.UserId == userId)
                .Select(x => x.FacultyId)
                .Distinct()
                .ToListAsync();

            var careers = await _context.Careers
                .Where(x => faculties.Any(y => y == x.FacultyId))
                .Select(x => x.Id)
                .Distinct()
                .ToListAsync();

            return careers;
        }
    }
}
