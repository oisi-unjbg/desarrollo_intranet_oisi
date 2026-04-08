using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.ChannelViewModels
{
    public class ChannelViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [Display(Name = "Nombre")]
        public string Name { get; set; }
    }
}
