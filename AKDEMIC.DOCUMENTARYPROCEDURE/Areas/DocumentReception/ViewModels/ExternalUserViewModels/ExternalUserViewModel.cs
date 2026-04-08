using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.ExternalUserViewModels
{
    public class ExternalUserViewModel
    {
        public Guid Id { get; set; }
        public Guid DependencyId { get; set; }

        [Required]
        public string Name { get; set; }
        [Required]
        public string PaternalSurname { get; set; }
        [Required]
        public string MaternalSurname { get; set; }

        public int DocumentType { get; set; }
        public string DocumentNumber { get; set; }

        public string BirthDate { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string BussinessName { get; set; }
        public string WorkPosition { get; set; }

        public string DependencyName { get; set; }
    }
}
