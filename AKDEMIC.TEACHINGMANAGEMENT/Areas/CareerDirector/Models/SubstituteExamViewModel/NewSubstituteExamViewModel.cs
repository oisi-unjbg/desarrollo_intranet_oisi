using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Models.SubstituteExamViewModel
{
    public class NewSubstituteExamViewModel
    {
        public Guid StudentId { get; set; }
        public Guid CourseId { get; set; }
        public string PaymentReceipt { get; set; }
        public string Underpin { get; set; }
    }
}