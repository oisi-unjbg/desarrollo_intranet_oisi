using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.LAURASSIA.ViewModels
{
    public class CourseCreateViewModel
    {
        [MaxLength(14, ErrorMessage = "FieldMaxLength")]
        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public String Code { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public String GeneralInfo { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public Guid CourseId { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public Boolean State { get; set; }

        public IFormFile Silabo { get; set; }

        public Guid SectionId { get; set; }

        public IEnumerable<Object> lstCourse { get; set; }

        public readonly AkdemicContext _context;

        public CourseCreateViewModel()
        {

        }

        public CourseCreateViewModel(AkdemicContext context)
        {
            _context = context;
        }

        public async Task LoadAllData()
        {
            var list = await _context.Courses.Include(x => x.Career).ToListAsync();
            list = list.OrderBy(x => x.Name).ToList();
            lstCourse = (from obj in list
                         select new
                         {
                             Id = obj.Id,
                             Title = $"{obj.Code} {obj.Name} {obj.Career.Name}"
                         }).ToList();
        }
    }
}
