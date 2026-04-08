using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PettyCashViewModels
{
    public class NewPettyCashViewModel
    {
        //[Required]
        //public Guid SerialId { get; set; }

        [Required]
        [Range(0, 9999999999999999.99)]
        public decimal InitialAmount { get; set; }
    }
}
