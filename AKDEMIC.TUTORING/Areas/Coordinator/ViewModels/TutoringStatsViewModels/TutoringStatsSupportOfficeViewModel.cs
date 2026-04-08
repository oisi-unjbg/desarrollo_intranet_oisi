using System;

namespace AKDEMIC.TUTORING.Areas.Coordinator.ViewModels.TutoringStatsViewModels
{
    public class TutoringStatsSupportOfficeViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string TermName { get; set; }

        public string CareerName { get; set; }

        public string TutorName { get; set; }

        public Guid TermId { get; set; }
    }
}
