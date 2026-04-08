using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Scale.Templates.Education
{
    public class LanguageStudiesTemplate
    {
        public Guid Id { get; set; }
        public string InstitutionName { get; set; }
        public string LanguageName { get; set; } 
        public string Level { get; set; }
        public string WorkerStudyModality { get; set; }
        public string StudyDocument { get; set; }
    }
}
