using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.SupplierViewModels
{
    public class SupplierViewModel
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string RUC { get; set; }

        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public int State { get; set; }

        public Guid SupplierCategoryId { get; set; }
    }
}
