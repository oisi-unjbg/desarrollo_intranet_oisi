using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AKDEMIC.LAURASSIA.ViewModels
{
    public class SectionStudentManageViewModel
    {
        public List<StudentSection> LstSectionStudent { get; set; }
        public Guid SectionId { get; set; }
        public readonly AkdemicContext _context;

        public SectionStudentManageViewModel(AkdemicContext context, Guid SectionId)
        {
            _context = context;
            this.SectionId = SectionId;
            LoadData();
        }

        public void LoadData()
        {
            this.SectionId = SectionId;
            LstSectionStudent = _context.StudentSections.Include("Student").Where(x => x.SectionId == this.SectionId && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).ToList();
        }
    }
}
