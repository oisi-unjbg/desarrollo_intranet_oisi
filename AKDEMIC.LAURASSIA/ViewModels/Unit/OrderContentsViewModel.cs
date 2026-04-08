using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.ViewModels.Unit
{
    public class OrderContentViewModel
    {
        public Guid Id { get; set; }
        public byte Index { get; set; }
    }

    public class OrderContentsViewModel
    {
        public List<OrderContentViewModel> List { get; set; }
        public Guid UnitId { get; set; }
        public Guid SectionId { get; set; }
    }
}
