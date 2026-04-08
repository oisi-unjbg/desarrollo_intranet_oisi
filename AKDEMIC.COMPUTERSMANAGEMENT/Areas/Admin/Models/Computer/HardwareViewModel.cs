using System;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.Computer
{
    public class HardwareViewModel
    {
        public Guid Id { get; set; } //ComputerId
        public Guid HardwareId { get; set; }
        public Guid StateId { get; set; }
        public Guid HardwareTypeId { get; set; }

        public string Brand { get; set; }
        public string Model { get; set; }
        public string Description { get; set; }

    }
}
