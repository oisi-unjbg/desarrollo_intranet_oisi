using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Structs;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.ContinuingEducation.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.ContinuingEducation.Templates.FormationRegisterSection;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.ContinuingEducation.Implementations
{
    public class FormationRegisterSectionRepository : Repository<ENTITIES.Models.ContinuingEducation.RegisterSection>, IFormationRegisterSectionRepository
    {
        public FormationRegisterSectionRepository(AkdemicContext context) : base(context) { }


        public async Task<bool> AnyBySectionDni(Guid sectionId, string dni)
        {
            return await _context.FormationRegisterSections.AnyAsync(x => !x.IsInternal && x.SectionId == sectionId && x.Dni == dni);
        }

        public async Task<bool> AnyBySectionUser(Guid sectionId, string userId)
        {
            return await _context.FormationRegisterSections.AnyAsync(x => x.SectionId == sectionId && x.UserId == userId);
        }

        public async Task<FormationRegisterSectionTemplate> GetInformation(Guid id)
        {
            var data = await _context.FormationRegisterSections
                .Where(x => x.Id == id)
                .Select(x => new FormationRegisterSectionTemplate
                {
                    Id = x.Id,
                    SectionId = x.SectionId,
                    UserId = x.UserId,
                    CourseName = x.Section.Course.Name,
                    PaternalSurname = x.UserId != null ? x.User.PaternalSurname: x.PaternalSurname,
                    MaternalSurname = x.UserId != null ? x.User.MaternalSurname : x.MaternalSurname,
                    Name = x.UserId != null ? x.User.Name : x.Name,
                    Dni = x.UserId != null ? x.User.Dni : x.Dni,
                    Cellphone = x.UserId != null ? x.User.PhoneNumber : x.Cellphone,
                    Email = x.UserId != null ? x.User.Email : x.Email,
                    Address = x.UserId != null ? x.User.Address : x.Address,
                })
                .FirstOrDefaultAsync();

            return data;
        }

        public async Task<DataTablesStructs.ReturnedData<object>> GetUserRegisterSectionDatatable(DataTablesStructs.SentParameters sentParameters, Guid sectionId, string searchValue = null)
        {         
            var query = _context.FormationRegisterSections
                .Where(x => x.SectionId == sectionId)
                .AsNoTracking();

            if (!string.IsNullOrEmpty(searchValue))
            {
                var searchTrim = searchValue.Trim();
                query = query.Where(x => x.User.FullName.ToUpper().Contains(searchTrim.ToUpper()) ||
                                    x.User.PaternalSurname.ToUpper().Contains(searchTrim.ToUpper()) ||
                                    x.User.MaternalSurname.ToUpper().Contains(searchTrim.ToUpper()) ||
                                    x.User.Name.ToUpper().Contains(searchTrim.ToUpper()) ||
                                    x.User.UserName.ToUpper().Contains(searchTrim.ToUpper()) ||
                                    x.PaternalSurname.ToUpper().Contains(searchTrim.ToUpper()) ||
                                    x.MaternalSurname.ToUpper().Contains(searchTrim.ToUpper()) ||
                                    x.Name.ToUpper().Contains(searchTrim.ToUpper()));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .Select(x => new
                {
                    x.Id,
                    PaternalSurname = x.UserId != null ? x.User.PaternalSurname : x.PaternalSurname,
                    MaternalSurname = x.UserId != null ? x.User.MaternalSurname : x.MaternalSurname,
                    Name = x.UserId != null ? x.User.Name : x.Name,
                    Dni = x.UserId != null ? x.User.Dni : x.Dni,
                    Email = x.UserId != null ? x.User.Email : x.Email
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
