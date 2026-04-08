using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.ComputerSupplier
{
    public class ComputerSupplierViewModel
    {
        public Guid Id { get; set; }

        [Required]
        public string Ruc { get; set; }

        [Required]
        public string Name { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        [Required]
        public string Email { get; set; }


        [Required]
        public string ContactName { get; set; }
        [Required]
        public string ContactPhone { get; set; }
    }
}
