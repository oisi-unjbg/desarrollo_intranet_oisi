using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.LAURASSIA.ViewModels
{
    public class TeacherCourseManage
    {
        public Guid SectionId { get; set; }

        public List<TeacherSection> LstSectionTeacher { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public String UserId { get; set; }

        public IEnumerable<Object> LstUsers { get; set; }

        public readonly AkdemicContext _context;

        public TeacherCourseManage()
        {
        }

        public TeacherCourseManage(AkdemicContext context)
        {
            _context = context;
        }

        public async Task CargarDatos(AkdemicContext dataContext, RoleManager<ApplicationRole> roleManager, Guid SectionId)
        {
            try
            {
                this.SectionId = SectionId;

                var roleId = (await dataContext.Roles.FirstOrDefaultAsync(x => x.Name == ConstantHelpers.ROLE_TEACHER)).Id;
                LstSectionTeacher = await _context.TeacherSections.Include(x => x.Teacher.User).Where(x => x.SectionId == SectionId).OrderBy(x => x.Teacher.User.PaternalSurname).ToListAsync();
                LstSectionTeacher = LstSectionTeacher.Where(x => x.Teacher.User != null).ToList();
            }
            catch (Exception)
            {
                throw;
            }            
        }
    }
}
