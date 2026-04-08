using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.SerialNumberViewModels
{
    public class SerialNumberViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [DisplayName("Nro. serie")]
        public string Series { get; set; }

        [DisplayName("Usuario")]
        public string UserId { get; set; }

        [Required]
        [DisplayName("Tipo de documento")]
        public byte DocumentType { get; set; }

        [DisplayName("¿Usar serie en pagos en línea por banco?")]
        public bool IsBankSerialNumber { get; set; }
    }
}
