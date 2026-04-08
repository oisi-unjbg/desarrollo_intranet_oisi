using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CareerViewModel
{
    public class NewCareerViewModel
    {
        public Guid CareerId { get; set; }
        public string CoordinatorId { get; set; }
        public string SecretaryId { get; set; }
        public string CareerDirectorId { get; set; }
        //public string AcademicDepartmentDirectorId { get; set; }
    }
}