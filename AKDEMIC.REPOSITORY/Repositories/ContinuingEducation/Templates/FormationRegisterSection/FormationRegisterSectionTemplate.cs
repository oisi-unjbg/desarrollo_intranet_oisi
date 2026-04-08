using AKDEMIC.ENTITIES.Models.Generals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.ContinuingEducation.Templates.FormationRegisterSection
{
    public class FormationRegisterSectionTemplate
    {
        public Guid Id { get; set; }
        public Guid SectionId { get; set; }
        public string CourseName { get; set; }
        public string UserId { get; set; }

        public string Name { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
        public string Dni { get; set; }
        public string Email { get; set; }
        public string Cellphone { get; set; }
        public string Address { get; set; }
    }
}
