using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Store.ViewModels
{
    public class OrderDeliveryViewModel
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public string Observations { get; set; }
        public string NumberFreckle { get; set; }
        public string Datetime { get; set; }
        public string NumberGuide { get; set; }
        public string Status { get; set; }
        public IEnumerable<ReceivedOrderViewModel> ReceivedOrders { get; set; }
        [DataType(DataType.Upload)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.DOCUMENTS)]
        public IFormFile DocumentFile { get; set; }

    }

    public class ReceivedOrderViewModel
    {
        public int QuantityReceived { get; set; }
        public Guid UserRequirementId { get; set; }
    }
}
