using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CourseSyllabusViewModels
{
    public class ReportComplianceViewModel
    {
        public Guid TermId { get; set; }
        public string TermName { get; set; }
        public Guid SyllabusRequestId { get; set; }
        public byte RequestType { get; set; }
        public string StartDateTime { get; set; }
        public string EndDateTime { get; set; }
        public string RequestName { get; set; }
        public bool TermHasSyllabusRequest { get; set; }
        public bool ReportByTeacherAvailable { get; set; }
        public bool EnabledSyllabusValidation { get; set; }
    }
}
