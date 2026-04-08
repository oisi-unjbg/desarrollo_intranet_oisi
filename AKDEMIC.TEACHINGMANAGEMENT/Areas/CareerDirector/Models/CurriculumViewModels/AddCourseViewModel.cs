using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Models.CurriculumViewModels
{
    public class AddCourseViewModel
    {
        [Required]
        public byte AcademicYear { get; set; }

        public string Code { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public Guid CurriculumId { get; set; }

        [Required]
        public decimal Credits { get; set; }

        [Required]
        public Guid TypeId { get; set; }

        //[Required]
        //public byte IsElective { get; set; }
        
        [Required]
        public byte PracticalHours { get; set; } = 0;

        [Required]
        public byte TheoreticalHours { get; set; } = 0;

        [Required]
        public byte SeminarHours { get; set; } = 0;

        [Required]
        public byte VirtualHours { get; set; } = 0;

        [Required]
        public Guid CareerId { get; set; }
        public Guid? AreaId { get; set; }
        public Guid? AcademicProgramId { get; set; }

        [Required]
        public bool IsElective { get; set; }

        public Guid ComponentId { get; set; }
        public int RequiredCredits { get; set; } = 0;
    }
}
