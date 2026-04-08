using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.LAURASSIA.ViewModels.Course
{
    public class AddEditViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public String Code { get; set; }

        public int Cycle { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public String Name { get; set; }
        
        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public Boolean State { get; set; }

        public String Area { get; set; }

        public String Faculty { get; set; }

        public String Type { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public String Deparment { get; set; }
    }
}
