using AKDEMIC.ENTITIES.Models.Scale.Entities;
using System.Collections.Generic;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.ViewModels.Contract
{
    public class DetailViewModel
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string UserDni { get; set; }
        public List<ScaleResolution> Contracts { get; set; }
    }
}
