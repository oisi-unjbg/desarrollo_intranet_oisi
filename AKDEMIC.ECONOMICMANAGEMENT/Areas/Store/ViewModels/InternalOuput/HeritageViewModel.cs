using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Store.ViewModels.InternalOuput
{
    public class HeritageViewModel
    {
        public Guid? Id { get; set; }
        public int Quantity { get; set; }
        public string Code { get; set; }
        public string Ubication { get; set; }
        public string PecosaCode { get; set; }
        public Guid CatalogItemId { get; set; }
    }
}
