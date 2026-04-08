using System;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Models.MenuPlate
{
    public class MenuPlateSupplyCreationViewModel
    {
        public Guid Id { get; set; }
        public Guid MenuPlateId { get; set; }
        public Guid ProviderSupplyId { get; set; }
        public decimal Quantity { get; set; }
        public byte TurnId { get; set; }
        public Guid CafeteriaWeeklyScheduleId  { get; set; }
    }
}
