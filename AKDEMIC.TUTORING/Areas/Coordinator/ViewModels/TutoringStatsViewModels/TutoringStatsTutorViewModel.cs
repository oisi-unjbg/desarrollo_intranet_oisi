using System;

namespace AKDEMIC.TUTORING.Areas.Coordinator.ViewModels.TutoringStatsViewModels
{
    public class TutoringStatsTutorViewModel
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public Guid CareerId { get; set; }

        public string CareerName { get; set; }

        public string TermName { get; set; }

        public Guid TermId { get; set; }
    }
}
