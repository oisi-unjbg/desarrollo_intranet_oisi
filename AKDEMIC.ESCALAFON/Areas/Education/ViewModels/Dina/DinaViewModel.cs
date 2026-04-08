using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ESCALAFON.Areas.Education.ViewModels.Dina
{
    public class DinaViewModel
    {
        [Display(Name ="Código ORCID")]
        public string OrcidCode { get; set; }
        [Display(Name = "Experiencia en Asesoria de Tesis")]
        public string ThesisAdvisoryExperience { get; set; }
        [Display(Name = "Experiencia como Evaluador y/o Formulador de Proyectos")]
        public string EvaluatorExperience { get; set; }
        [Display(Name = "Otras Producciones - Publicaciones de articulos, libros, informes, manuales, etc")]
        public string Publications { get; set; }
        [Display(Name = "Proyectos de Investigación")]
        public string ResearchProjects { get; set; }
        [Display(Name = "Proyectos de ORCID")]
        public string OrcidProjects { get; set; }
        [Display(Name = "Derechos de Propiedad Intelectual")]
        public string IntellectualPropertyRights { get; set; }
        [Display(Name = "Productos de Desarrollo Industrial")]
        public string IndustrialDevelopmentProducts { get; set; }
        [Display(Name = "Experiencia como integrante de sustentación de tesis")]
        public List<byte> ExperienceAsThesisSupportMember { get; set; } = new List<byte>();
        public Guid? DinaId { get; set; }
        public string UserFullName { get; set; }
        public string UserName { get; set; }
        public string Id { get; set; }
    }
}
