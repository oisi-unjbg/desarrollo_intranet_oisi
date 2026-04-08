using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace AKDEMIC.LAURASSIA.ViewModels.Support
{
    public class ConsultTypeViewModel
    {
        public Guid? ConsultTypeId { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [MinLength(1, ErrorMessage = "FieldMinLength")]
        [MaxLength(150, ErrorMessage = "FieldMaxLength")]
        public String Description { get; set; }

        public List<ConsultType> lstConsultType { get; set; }
        
        private readonly AkdemicContext _context;

        public ConsultTypeViewModel(AkdemicContext context)
        {
            _context = context;
        }

        public ConsultTypeViewModel() { }


        public async Task LoadAllData()
        {
            lstConsultType = await _context.ConsultTypes.ToListAsync();
        }

        public async Task LoadData(Guid ConsultTypeId)
        {
            var consult = await _context.ConsultTypes.FirstOrDefaultAsync(x => x.Id == ConsultTypeId);
            Description = consult.Description;
        }
    }
}
