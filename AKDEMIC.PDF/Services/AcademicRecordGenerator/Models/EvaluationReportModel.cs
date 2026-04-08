using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.PDF.Services.AcademicRecordGenerator.Models
{
    public class EvaluationReportModel
    {
        public string Code { get; set; }
        public DateTime? Date { get; set; }
        public byte Type { get; set; }
        public byte Status { get; set; }
    }
}
