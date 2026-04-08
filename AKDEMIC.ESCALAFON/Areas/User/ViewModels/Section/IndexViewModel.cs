using System;
using System.Collections.Generic;
using AKDEMIC.ENTITIES.Models.Scale.Entities;

namespace AKDEMIC.ESCALAFON.Areas.User.ViewModels.Section
{
    public class IndexViewModel
    {
        public string Id { get; set; }

        public Guid SectionId { get; set; }

        public List<ScaleResolutionType> LstResolutions { get; set; }

        public string UserName { get; set; }
        public string UserDni { get; set; }
    }
}
