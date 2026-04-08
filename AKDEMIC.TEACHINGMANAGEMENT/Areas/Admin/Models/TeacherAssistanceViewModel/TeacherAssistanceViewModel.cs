using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherAssistanceViewModel
{
    public class TeacherAssistanceViewModel
    {
        public String TeacherId { get; set; }

        public int Ind { get; set; }

        [Required]
        public String FullName { get; set; }

        [Required]
        public String UserName { get; set; }

        [Required]
        public byte Status { get; set; }
        public string StatusName { get; set; }

        public DateTime Time { get; set; }

        public string StartDate { get; set; }

        public string EndDate { get; set; }
    }
}
