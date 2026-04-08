using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.ViewModels.WorkCertificate
{
    public class WorkCertificateViewModel
    {
        public string ImagePathLogo { get; set; }
        public string FullName { get; set; }
        public string LaborPosition { get; set; }
        public int Sex { get; set; }
        public string Area { get; set; } //DependencyName
        public string BeginDate { get; set; }
        public string EndDate { get; set; }
        public string Dni { get; set; }
    }
}
