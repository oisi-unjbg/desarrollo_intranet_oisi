using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.EconomicActivityViewModels
{
    public class EconomicActivityViewModel
    {
        [Required]
        [StringLength(50)]
        public string Code { get; set; }

        [Required]
        [StringLength(500)]
        public string Name { get; set; }

        public Guid? EconomicActivityDivisionId { get; set; }
    }

    public class EconomicActivityEditViewModel : EconomicActivityViewModel
    {
        public Guid Id { get; set; }
    }
}
