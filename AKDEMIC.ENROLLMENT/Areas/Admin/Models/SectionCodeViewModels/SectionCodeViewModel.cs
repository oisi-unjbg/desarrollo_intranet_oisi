using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.SectionCodeViewModels
{
    public class SectionCodeViewModel
    {
        [Required]
        public string Description { get; set; }
        [Required]
        public int Order { get; set; }
    }

    public class SectionCodeEditViewModel
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string Description { get; set; }
        [Required]
        public int Order { get; set; }
    }
}
