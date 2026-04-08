using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.ExternalUserViewModels
{
    public class ExternalUserViewModel
    {
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }

        public int DocumentType { get; set; }
        public string DocumentNumber { get; set; }

        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        public bool IsPublicSector { get; set; }
    }
}
