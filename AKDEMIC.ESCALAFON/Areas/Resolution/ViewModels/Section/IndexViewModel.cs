using System;
using System.Collections.Generic;
using AKDEMIC.REPOSITORY.Repositories.Scale.Templates.Resolution;

namespace AKDEMIC.ESCALAFON.Areas.Resolution.ViewModels.Section
{
    public class IndexViewModel
    {
        public string Id { get; set; }

        public Guid SectionId { get; set; }

        public List<ScaleResolutionTypeTemplate> LstResolutions { get; set; }

        public string UserName { get; set; }
        public string UserDni { get; set; }
    }
}
