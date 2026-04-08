using System;

namespace AKDEMIC.ESCALAFON.Areas.Resolution.ViewModels.Section
{
    public class DetailViewModel
    {
        public string Id { get; set; }

        public Guid ResolutionTypeId { get; set; }
        
        public string ResolutionTypeName { get; set; }

        public string UserName { get; set; }
        public string UserDni { get; set; }
    }
}
