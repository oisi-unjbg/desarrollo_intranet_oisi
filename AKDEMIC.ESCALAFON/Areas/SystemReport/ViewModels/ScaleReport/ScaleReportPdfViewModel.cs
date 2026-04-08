using System.Collections.Generic;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Scale.Entities;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.ViewModels.ScaleReport
{
    public class ScaleReportPdfViewModel
    {
        public ApplicationUser User { get; set; }
        public string UserName { get; set; }
        public string CivilStatus { get; set; }
        public string Birthplace { get; set; }
        public string Birthday { get; set; }
        public string RetirementSystem { get; set; }
        public string LaborType { get; set; }
        public string LaborRegime { get; set; }
        public string LaborCondition { get; set; }
        public string AcademicDepartment { get; set; }

        public double TotalYears { get; set; }
        public double TotalMonths { get; set; }
        public double RemainingDays { get; set; }

        public string ImagePathLogo { get; set; }
        public string Today { get; set; }

        public ScaleResolution Resolution { get; set; }
        public ScaleExtraContractField ContractData { get; set; }

        public List<WorkerTechnicalStudy> LstTechnicalStudies { get; set; }
        public List<WorkerBachelorDegree> LstBachelorDegrees { get; set; }
        public List<WorkerProfessionalTitle> LstProfessionalTitles { get; set; }
        public List<WorkerSecondSpecialty> LstSecondSpecialties { get; set; }
        public List<WorkerMasterDegree> LstMasterDegrees { get; set; }
        public List<WorkerDoctoralDegree> LstDoctoralDegrees { get; set; }
        public List<ScaleResolution> LstLaborRecord { get; set; }
        public List<ScaleResolution> LstQuinquenniums { get; set; }
    }
}
