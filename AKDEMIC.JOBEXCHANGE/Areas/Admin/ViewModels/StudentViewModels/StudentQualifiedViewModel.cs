using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.StudentViewModels
{
    public class StudentQualifiedViewModel
    {
        public Guid StudentId { get; set; }
        public Guid GradeReportId { get; set; }
        public Guid RegistryPatternId { get; set; }
        public string DegreeTitleCommision { get; set; } //comisión de grados y títulos
        public string CommisionInform { get; set; } // Informe de la Comisión.
        public string CommisionInformDate { get; set; } // Fecha de Informe de la comisión.

        public IFormFile InformFile { get; set; } //Informe Digital
        public string InformPath { get; set; } //Informe Digital

        public string ResolutionNumber { get; set; } // RESO_NUM  -- Resolución Rectoral o de Consejo Universitario de Bachiller
        public string ResolutionDateByUniversityCouncil { get; set; } // RESO_FEC -- Fecha de Resolución  Rectoral o de Consejo Universitario de Bachiller
        public IFormFile ResolutionByUniversityCouncilFile { get; set; } // Resolución Rectoral o de Consejo Universitario de Bachiller  en digital 
        public string ResolutionByUniversityCouncilPath { get; set; } // Resolución Rectoral o de Consejo Universitario de Bachiller  en digital 

        public string ResolutionNumberByFacultyCouncil { get; set; } // Resolución Decanal o Consejo de Facultad de Bachiller
        public string ResolutionDateByFacultyCouncil { get; set; } // Fecha de Resolución  Decanal o de Consejo de Facultad de Bachiller
        public IFormFile ResolutionByFacultyCouncilFile { get; set; } // Resolución Decanal o de Consejo de Facultad de Bachiller  en digital 
        public string ResolutionByFacultyCouncilPath { get; set; } // Resolución Decanal o de Consejo de Facultad de Bachiller  en digital 

        public IFormFile DegreeGradeFile { get; set; } // Grado Bachiller en Digital  or Título Profesional en digital
        public string DegreeGradeFilePath { get; set; } // Grado Bachiller en Digital  or Título Profesional en digital

        public string SustainabilityMode { get; set; } //MOD_SUSTENTACIÓN(nuevo) -- Modalidad de Titulación
        public string DegreeSustentationDate { get; set; } //FEC_TRAB_GRAD_TIT(nuevo) -- Fecha de Sustentación de Titulación

        public string InvestigationLine { get; set; } // Línea de Investigación
        public string ApplicationSector { get; set; } // Sector de aplicación

        public IFormFile RecordSustentationFile { get; set; } // Acta de Sustentación digital
        public string RecordSustentationFilePath { get; set; } // Acta de Sustentación digital
    }
}
