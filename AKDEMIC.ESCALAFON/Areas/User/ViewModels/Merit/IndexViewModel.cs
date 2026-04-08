using System;
using System.Collections.Generic;
using AKDEMIC.ENTITIES.Models.Scale.Entities;

namespace AKDEMIC.ESCALAFON.Areas.User.ViewModels.Merit
{
    public class IndexViewModel
    {
        public string Id { get; set; }

        public Guid MeritSectionId { get; set; }
        public Guid DemeritSectionId { get; set; }

        public string UserName { get; set; }
        public string UserDni { get; set; }

        public List<ScaleResolutionType> LstDemeritResolutions { get; set; }
        public List<ScaleResolutionType> LstMeritResolutions { get; set; }
    }
}
