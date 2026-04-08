using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.ViewModels.Report
{
    public class CareersViewModel
    {
        public List<CareerViewModel> List { get; set; }
    }

    public class CareerViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}
