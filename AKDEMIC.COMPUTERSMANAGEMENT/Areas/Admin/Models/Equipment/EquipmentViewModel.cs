using System;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.Equipment
{
    public class EquipmentViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string YearModel { get; set; }
        public Guid StateId { get; set; }
        public string PurchaseDate { get; set; }

        public Guid PersonalId { get; set; }

        public Guid EquipmentTypeId { get; set; }

        public Guid DependencyId { get; set; }
    }
}
