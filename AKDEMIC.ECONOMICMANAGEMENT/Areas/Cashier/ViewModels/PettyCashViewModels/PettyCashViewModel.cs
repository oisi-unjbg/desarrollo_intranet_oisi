using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PettyCashViewModels
{
    public class PettyCashViewModel
    {
        public Guid Id { get; set; }
        //public string SerialNumber { get; set; }
        public decimal InitialAmount { get; set; }
        public DateTime Date { get; set; }
        public int Invoices { get; set; }
        public bool CanEditTicket { get; set; }
    }
}
