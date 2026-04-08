using System;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Topic.Models.ClinicHistoryViewModels
{
    public class ClinicHistoryViewModel
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Birthday { get; set; }
        public string DNI { get; set; }
        public int Age { get; set; }
        public int UserType { get; set; }
        public string AcademicDepartment { get; set; }
        public string ComeFrom { get; set; }
        public string HomeAddress { get; set; }
        public string Phone { get; set; }
        public string CareerName { get; set; }
        public string TypeInsurance { get; set; }
        public string WorkPlace { get; set; }

    }
}
