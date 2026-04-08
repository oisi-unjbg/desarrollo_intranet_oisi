using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.Areas.Student.Models.EnrollmentViewModels
{
    public class ProformaViewModel
    {
        public string TitleText { get; set; }
        public string FooterText { get; set; }

        public string AdmissionTerm { get; set; }
        public string StudentCode { get; set; }
        public string StudentName { get; set; }
        public string SchoolName { get; set; }
        public string Semester { get; set; }
        public string PrintingDate { get; set; }
        public string InstitutionLogo { get; set; }

        public List<ProformaCourseViewModel> Courses { get; set; }
        public List<ProformaProcedureViewModel> Procedures { get; set; }
    }
}
