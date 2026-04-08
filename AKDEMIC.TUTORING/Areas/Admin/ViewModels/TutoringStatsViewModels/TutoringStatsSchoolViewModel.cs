using System;

namespace AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutoringStatsViewModels
{
    public class TutoringStatsSchoolViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string TermName { get; set; }

        public Guid TermId { get; set; }
    }
}
