using System;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.Computer
{
    public class ComputerStateViewModel
    {
        public Guid Id { get; set; } //StateId

        public string Name { get; set; }
        public string Description { get; set; }
    }
}
