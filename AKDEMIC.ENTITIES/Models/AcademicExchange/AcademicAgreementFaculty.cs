using AKDEMIC.ENTITIES.Models.Enrollment;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.ENTITIES.Models.AcademicExchange
{
    public class AcademicAgreementFaculty
    {
        [Key]
        public Guid AcademicAgreementId { get; set; }
        public AcademicAgreement AcademicAgreement { get; set; }
        [Key]
        public Guid FacultyId { get; set; }
        public Faculty Faculty { get; set; }
    }
}
