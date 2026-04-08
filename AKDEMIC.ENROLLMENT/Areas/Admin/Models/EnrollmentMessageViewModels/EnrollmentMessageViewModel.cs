using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentMessageViewModels
{
    public class EnrollmentMessageViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Usuario")]
        public string UserName { get; set; }

        [Display(Name = "Nombre")]
        public string Name { get; set; }

        [Display(Name = "Correo")]
        public string Email { get; set; }

        [Display(Name = "Mensaje")]
        public string Message { get; set; }

        [Display(Name = "Teléfono")]
        public string PhoneNumber { get; set; }

        [Display(Name = "Fecha")]
        public string Date { get; set; }
        public bool WasAttended { get; set; }
    }
}
