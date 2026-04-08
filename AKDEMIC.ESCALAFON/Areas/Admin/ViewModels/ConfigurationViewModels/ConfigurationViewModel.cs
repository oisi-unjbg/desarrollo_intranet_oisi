using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.ConfigurationViewModels
{
    public class ConfigurationViewModel
    {
        [Display(Name = "Máximo dias de Licencia por Año")]
        public int MaxLicenseDays { get; set; }

        [Display(Name = "Vigencia de la Ley N° 30220")]
        public string Law30220 { get; set; }

        [Display(Name = "Fecha de Licenciamiento de la Universidad")]
        public string LicenseInstitutionDate { get; set; }
    }
}
