using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.LAURASSIA.Utils.Classroom
{
    public class CreateClassRequest
    {
        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public string title { get; set; }
        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public string description { get; set; }
        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public DateTime start_time { get; set; }
        public int minutes { get; set; }
        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public DateTime date { get; set; }
        public Guid sectionId { get; set; }
        public string joinUrl { get; set; }
    }
}
