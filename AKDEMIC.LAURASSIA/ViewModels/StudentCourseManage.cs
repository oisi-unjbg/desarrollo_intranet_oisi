using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.LAURASSIA.ViewModels
{
    public class StudentCourseManage
    {
        public Guid SectionId { get; set; }

        public List<StudentSection> LstSectionStudent { get; set; }

        //[Required(ErrorMessage = "FieldRequiredErroMessage")]
        //public String UserId { get; set; }

        public List<String> LstUsers { get; set; } = new List<string>();

        public readonly AkdemicContext _context;

        public StudentCourseManage()
        {
        }

        public StudentCourseManage(AkdemicContext context)
        {
            _context = context;
        }

        public async Task CargarDatos(AkdemicContext dataContext, RoleManager<ApplicationRole> roleManager, Guid SectionId)
        {
            this.SectionId = SectionId;

            var roleId = (await dataContext.Roles.FirstOrDefaultAsync(x => x.Name == ConstantHelpers.ROLE_STUDENT)).Id;
            LstSectionStudent = await _context.StudentSections.Include(x => x.Student.User).Where(x => x.SectionId == this.SectionId && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).OrderBy(x => x.Student.User.PaternalSurname).ToListAsync();
        }
    }
}
