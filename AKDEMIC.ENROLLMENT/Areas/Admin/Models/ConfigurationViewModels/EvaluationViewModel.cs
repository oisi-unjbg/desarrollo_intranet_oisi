using System;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.ConfigurationViewModels
{
    public class EvaluationViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public int Percentage { get; set; }

        public Guid TypeId { get; set; }

        public string Type { get; set; }
    }
}
