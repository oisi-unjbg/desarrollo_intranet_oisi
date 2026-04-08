using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.InternalSaleViewModels
{
    public class ClientViewModel
    {
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string PaternalSurname { get; set; }

        public string MaternalSurname { get; set; }

        public byte DocumentType { get; set; }

        [Required]
        public string DocumentNumber { get; set; }

        public string Address { get; set; }

        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        public string Phonenumber { get; set; }

        public bool IsPublicSector { get; set; }
    }
}
