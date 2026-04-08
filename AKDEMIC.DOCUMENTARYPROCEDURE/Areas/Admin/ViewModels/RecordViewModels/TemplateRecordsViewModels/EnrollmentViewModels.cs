using System.Collections.Generic;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.RecordViewModels.TemplateRecordsViewModels
{
    public class EnrollmentViewModels
    { 
        public string UniversityName { get; set; }
        public string Faculty { get; set; }
        public string StudentName { get; set; }
        public string Code { get; set; }
        public string Date { get; set; }
        public List<EnrollmentRecordViewModel> enrollmentRecords { get; set; }

    }
    public class EnrollmentRecordViewModel
    {
        public string Number { get; set; }
        public string AcademicYear { get; set; }
        public string Date { get; set; }
    }
}
