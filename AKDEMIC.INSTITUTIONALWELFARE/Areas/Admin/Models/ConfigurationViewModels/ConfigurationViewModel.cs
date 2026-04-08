using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.ConfigurationViewModels
{
    public class ConfigurationViewModel
    {
        public bool RequireStudentInformation { get; set; }
        public bool StudentInformationVisibility { get; set; }

        //Ficha socioeconomica reiterativa
        public bool StudentInformationReiterative { get; set; }

        //Ficha socioeconomica Activo para todos los estudiantes,
        //si es falso, solo seran para ingresantes.
        public bool StudentInformationAllStudent { get; set; }

        public bool InstitutionalWelfareSurveyVisibility { get; set; }
        public bool IntegrationTutoring { get; set; }
        public Guid SupportOfficeId { get; set; }

        public bool InstitutionalWelfareCafeteriaBenefit { get; set; }
    }
}
