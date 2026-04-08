using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherDedicationViewModel
{
    public class TeacherDedicationViewModel
    {
        public Guid Id { get; set; }

        [Required]
        public String Name { get; set; }

        [Required]
        public Decimal MaxLessonsHours { get; set; }

        [Required]
        public Decimal MinLessonsHours { get; set; }

        [Required]
        public Decimal MaxNoLessonsHours { get; set; }

        [Required]
        public Decimal MinNoLessonsHours { get; set; }

        [Required]
        public bool Status { get; set; }
    }
}
