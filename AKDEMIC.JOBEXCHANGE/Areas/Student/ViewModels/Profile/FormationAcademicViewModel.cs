using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.Profile
{
    public class DataViewModel
    {
        public string UserId { get; set; }
        public string OrganizationName { get; set; }
        public byte AcademicLevel { get; set; }
        public int DateInit { get; set; }
        public int DateEnd { get; set; }
        public bool IsStudying { get; set; }
    }
    public class FormationAcademicViewModel
    {
        public List<DataViewModel> ListRendered { get; set; }      
    }
}
