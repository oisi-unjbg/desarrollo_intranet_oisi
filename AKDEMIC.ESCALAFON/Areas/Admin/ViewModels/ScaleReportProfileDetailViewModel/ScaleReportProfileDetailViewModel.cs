using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.ScaleReportProfileDetailViewModel
{
    public class ScaleReportProfileDetailViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Sección")]
        public string Section { get; set; }
        public int SectionNumber { get; set; }
        public Guid ScaleReportProfileId { get; set; }
    }
}
