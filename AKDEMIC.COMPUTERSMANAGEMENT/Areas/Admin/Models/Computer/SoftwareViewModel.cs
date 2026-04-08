using System;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.Computer
{
    public class SoftwareViewModel
    {
        public Guid Id { get; set; } //ComputerId

        public string Name { get; set; }
        public string Version { get; set; }
        public int Year { get; set; }
        public string Serie { get; set; }
        public string TypeLicense { get; set; }
        public string Features { get; set; }
        public Guid SoftwareId { get; set; } //SoftwareId
        public Guid TypeId { get; set; }
        public Guid SubTypeId { get; set; }

    }
}
