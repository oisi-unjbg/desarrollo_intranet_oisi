using System;
using System.Collections.Generic;
using AKDEMIC.REPOSITORY.Repositories.Scale.Templates.Resolution;

namespace AKDEMIC.ESCALAFON.Areas.Resolution.ViewModels.Merit
{
    public class IndexViewModel
    {
        public string Id { get; set; }

        public Guid MeritSectionId { get; set; }
        public Guid DemeritSectionId { get; set; }

        public string UserName { get; set; }
        public string UserDni { get; set; }

        public List<ScaleResolutionTypeTemplate> LstDemeritResolutions { get; set; }
        public List<ScaleResolutionTypeTemplate> LstMeritResolutions { get; set; }
    }
}
