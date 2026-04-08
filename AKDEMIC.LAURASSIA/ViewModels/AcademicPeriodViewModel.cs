using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace AKDEMIC.LAURASSIA.ViewModels
{
    public class AcademicPeriodViewModel
    {
        public Guid? AcademicPeriodId { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [MinLength(1, ErrorMessage = "FieldMinLength")]
        [MaxLength(140, ErrorMessage = "FieldMaxLength")]
        public String Title { get; set; }

        public DateTime DateBegin { get; set; }

        public DateTime DateEnd { get; set; }

        public Boolean isActual { get; set; }

        public List<Term> lstAcademicPeriod { get; set; }

        private readonly AkdemicContext _context;

        public AcademicPeriodViewModel()
        {
            
        }

        public AcademicPeriodViewModel(AkdemicContext context)
        {
            _context = context;
        }

        public async Task LoadAllData()
        {
            lstAcademicPeriod = await _context.Terms.ToListAsync();
        }

        public async Task LoadData(Guid AcademicPeriodId)
        {
            var academicPeriod = await _context.Terms.FirstOrDefaultAsync(x => x.Id == AcademicPeriodId);
            Title = academicPeriod.Name;
            DateBegin = academicPeriod.StartDate.Date;
            DateEnd = academicPeriod.EndDate.Date;
            isActual = academicPeriod.Status == 1;
        }
    }
}
