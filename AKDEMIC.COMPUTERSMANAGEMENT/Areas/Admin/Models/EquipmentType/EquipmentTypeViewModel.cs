using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.EquipmentType
{
    public class EquipmentTypeViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [Display( Name = "Nombre")]
        public string Name { get; set; }
    }
}
