using System;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.SuggestionTipViewModels
{
    public class SuggestionTipViewModel
    {
        public Guid Id { get; set; }
        public string GeneralTitle { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Type { get; set; }
        public Guid WelfareCategoryId { get; set; }
    }
}
