using System;

namespace AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutoringStatsViewModels
{
    public class TutoringStatsSupportOfficeViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string TermName { get; set; }

        public string CareerName { get; set; }

        public string TutorName { get; set; }
        public Guid? CareerId { get; set; }

        public string TutorId { get; set; }
    }
}
