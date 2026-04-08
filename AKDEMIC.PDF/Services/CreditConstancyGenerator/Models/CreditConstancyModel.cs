using System.Collections.Generic;

namespace AKDEMIC.PDF.Services.CreditConstancyGenerator.Models
{
    public class CreditConstancyModel
    {
        public string LogoImgPath { get; set; }
        public string GeneratedBy { get; set; }
        public StudentModel Student { get; set; }
        public List<AcademicYearModel> AcademicYears { get; set; }
    }
}
