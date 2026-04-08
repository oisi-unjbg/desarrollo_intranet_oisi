using AKDEMIC.ENTITIES.Models.Laurassia;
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
    public class ManualViewModel
    {
        public Guid? ManualId { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [MinLength(1, ErrorMessage = "FieldMinLength")]
        [MaxLength(140, ErrorMessage = "FieldMaxLength")]
        public string Title { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [MinLength(1, ErrorMessage = "FieldMinLength")]
        [MaxLength(500, ErrorMessage = "FieldMaxLength")]
        public string Content { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public string Type { get; set; }

        public bool Available { get; set; }

        public IFormFile URL { get; set; }

        public List<Manual>? LstManual { get; set; }

        private readonly AkdemicContext _context;

        public ManualViewModel()
        {
        }

        public ManualViewModel(AkdemicContext context)
        {
            _context = context;
        }

        public async Task LoadAllData()
        {
            try
            {
                LstManual = await _context.Manuals.Select(x => new Manual
                {
                    Content = x.Content,
                    Id = x.Id,
                    Title = x.Title,
                    URL = x.URL,
                    Type = x.Type,
                    Available = x.Available
                }).ToListAsync();
            }
            catch (Exception)
            {
                LstManual = new List<Manual>();
            }
        }

        public async Task LoadData(Guid ManualId)
        {
            Manual manual = await _context.Manuals.FirstOrDefaultAsync(x => x.Id == ManualId);
            Type = manual.Type;
            Title = manual.Title;
            Content = manual.Content;
            Available = manual.Available;
        }
    }
}
