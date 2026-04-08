using AKDEMIC.CORE.Helpers;

namespace AKDEMIC.CORE.Structs
{
    public class AppCustomSettings
    {
        public AppCustomSettings()
        {
            EvaluationReport = "StandardFormat";
            AcademicSituationRecordReport = "StandardFormat";
            CertificatePDF = "StandardFormat";
            BlockEvaluationReport = "StandardBlockReport";
            GradeDetails = "StandardDetail";
            AcademicChargeReport = ConstantHelpers.GENERAL.Institution.Value == ConstantHelpers.Institution.UNJBG ? "ReportFormat1" :  "StandardFormat";
            SaveCourse = "SaveStandard";
            PaymentMethod = "LoadBatchMethodStandard";
        }
        //intranet
        public string EvaluationReport { get; set; }
        public string GradeDetails { get; set; }
        public string AcademicSituationRecordReport { get; set; }
        public string CertificatePDF { get; set; }
        public string BlockEvaluationReport { get; set; }


        //teaching management
        public string SaveCourse { get; set; }
        public string AcademicChargeReport { get; set; }

        //economic Managemente
        public string PaymentMethod { get; set; }
    }
}
