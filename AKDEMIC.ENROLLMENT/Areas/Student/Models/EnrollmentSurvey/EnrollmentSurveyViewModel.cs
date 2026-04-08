using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Student.Models.EnrollmentSurvey
{
    public class EnrollmentSurveyViewModel
    {
        [Display(Name = "1) ¿Cuenta con laptop o computadora?")]
        public bool HasComputerOrLaptop { get; set; }
        [Display(Name = "2) ¿Cuenta con smartphone?")]
        public bool HasSmartphone { get; set; }
        [Display(Name = "3) ¿Cuenta con acceso a internet permanente?")]
        public bool HasInternet { get; set; }
        [Display(Name = "4) ¿Con qué tipo de conexión a internet cuenta?")]
        public byte InternetConnectionType { get; set; }
    }
}
