using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CareerViewModel
{
    public class CareerPdfViewModel
    {
        public List<CareerModelAViewModel> careers { get; set; }
    }
    public class CareerModelAViewModel
    {
        public string AcademicCoordinator { get;  set; }
        public string CareerDirector { get;  set; }
        public string AcademicSecretary { get;  set; }
        public string AcademicDepartmentDirector { get;  set; }
        public string Name { get;  set; }
    }
}
