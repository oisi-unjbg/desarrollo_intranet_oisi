using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ConfigurationViewModels
{
    public class ConfigurationViewModel
    {
        public int MinimumCycle { get; set; }
        public bool GraduatedSurveyEnabled { get; set; }
        public string UnitLogoPath { get; set; }
        public IFormFile UnitLogoImage { get; set; }

        public string JobLoginBackgroundImagePath { get; set; }

        [Display(Name = "Fondo de pantalla del Login")]
        public IFormFile JobLoginBackgroundImage { get; set; }
    }
}
