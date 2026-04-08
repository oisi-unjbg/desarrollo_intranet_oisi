using System;
using System.Collections.Generic;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.Computer
{
    public class ComputerViewModel
    {
        public Guid Id { get; set; }

        public string Code { get; set; }
        public string NSerie { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string YearModel { get; set; }
        public Guid StateId { get; set; } //Nuevo, Malogrado ,etc
        public Guid PersonalId { get; set; } //Nuevo, Malogrado ,etc
        public string PDate { get; set; } //PurchaseDate
        public string WarrantyEndDate { get; set; }

        public Guid TypeId { get; set; } //Computadoras, Tablet, Servidores , etc
        public Guid ComputerSupplierId { get; set; }
        public Guid DependencyId { get; set; }
        public List<ComputerFileViewModel> Files { get; set; }
    }
}
