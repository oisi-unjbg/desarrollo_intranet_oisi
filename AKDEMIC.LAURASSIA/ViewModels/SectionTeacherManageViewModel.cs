using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AKDEMIC.LAURASSIA.ViewModels
{
    public class SectionTeacherManageViewModel
    {
        public List<TeacherSection> LstSectionTeacher { get; set; }
        public Guid SectionId { get; set; }
        public readonly AkdemicContext _context;

        public SectionTeacherManageViewModel(AkdemicContext context, Guid SectionId)
        {
            _context = context;
            this.SectionId = SectionId;
            LoadData();
        }

        public void LoadData()
        {
            this.SectionId = SectionId;
            LstSectionTeacher = _context.TeacherSections.Include("Teacher").Where(x => x.SectionId == this.SectionId).ToList();
        }
    }
}