using System.Collections.Generic;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.RecordViewModels.TemplateRecordsViewModels
{
    public class CreditViewModel
    {
        public string UniversityName { get; set; }
        public string Faculty { get; set; }
        public string StudentName { get; set; }
        public string Code { get; set; }
        public string Date { get; set; }



        public List<CreditRecordViewModel> CreditRecords { get; set; }

    }
    public class CreditRecordViewModel
    {
        public string AcademicYear { get; set; }
        public string Credit { get; set; }
    }
}
