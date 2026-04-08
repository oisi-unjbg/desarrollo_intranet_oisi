using System;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.CompetitionViewModels
{
    public class CompetitionViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public int Vacancies { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
    }
}
