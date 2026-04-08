using System;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.RegulationViewModels
{
    public class RegulationViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public bool IsLink { get; set; }
    }
}
