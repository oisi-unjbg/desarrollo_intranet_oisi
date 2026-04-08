using System;

namespace AKDEMIC.ENROLLMENT.ViewModels.JobViewModels
{
    public class StudentPromotionalViewModel
    {
        public Guid StudentId { get; set; }

        public string Promotion { get; set; }

        public string Code { get; set; }

        public decimal Grade { get; set; }

        public bool GraduatedInTime { get; set; }

        public bool UnbeatenWithReservation { get; set; }

        public bool TransferGraduatedInTime { get; set; }

        public decimal TotalDisaprovedCourseCredits { get; set; }

        public int Order { get; set; }
    }
}
