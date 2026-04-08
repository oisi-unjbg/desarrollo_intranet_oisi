using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.LAURASSIA.ViewModels.Support
{
    public class FrequentQuestionViewModel
    {
        public Guid? FrequentQuestionId { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [MinLength(1, ErrorMessage = "FieldMinLength")]
        [MaxLength(200, ErrorMessage = "FieldMaxLength")]
        public String Title { get; set; }

        public String Description { get; set; }
        public Boolean State { get; set; }
        public List<FrequentQuestionLink> Links { get; set; }

        public List<FrequentQuestion> lstFrequentQuestion { get; set; }

        private readonly AkdemicContext _context;

        public FrequentQuestionViewModel() { }

        public FrequentQuestionViewModel(AkdemicContext context)
        {
            _context = context;
        }

        public async Task LoadAllData()
        {
            lstFrequentQuestion = await _context.FrequentQuestions.ToListAsync();
        }

        public async Task LoadData(Guid FrequentQuestion)
        {
            var questions = await _context.FrequentQuestions.Include(x=>x.Links).FirstOrDefaultAsync(x => x.Id == FrequentQuestion);
            Title = questions.Title;
            Description = questions.Description;
            State = questions.State;
            FrequentQuestionId = questions.Id;
            Links = questions.Links?.ToList();
        }
    }
}
