using System.Collections.Generic;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Models.CafeteriaServiceSchedule
{
    public class OutPutBySupplyModel
    {
        public byte TurnType { get; set; }
        public List<OutPutBySupplyDetailModel> OutPutBySupplyDetails { get; set; }
    }
}
