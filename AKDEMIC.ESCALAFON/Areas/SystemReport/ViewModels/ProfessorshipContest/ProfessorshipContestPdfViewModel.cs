using System.Collections.Generic;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.ViewModels.ProfessorshipContest
{
    public class ProfessorshipContestPdfViewModel
    {
        public string Faculty { get; set; }
        public string ImagePathLogo { get; set; }
        public List<TeacherDataViewModel> Teachers { get; set; }
    }

    public class TeacherDataViewModel
    {
        public string Name { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
        public string FullName { get; set; }
        public string EntryDate { get; set; }
        public string PromotionDate { get; set; }
        public string WorkerCategory { get; set; }
        public string Dedication { get; set; }
        public string ProfessionalTitle { get; set; }
        public string MasterDegree { get; set; }
        public string DoctoralDegree { get; set; }
    }
}
