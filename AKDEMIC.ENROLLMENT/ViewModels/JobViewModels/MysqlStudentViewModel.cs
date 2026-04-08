using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.ViewModels.JobViewModels
{
    public class MysqlStudentViewModel
    {
        public string StudentCode { get; set; }

        public string CareerCode { get; set; }

        public string CareerNumber { get; set; }

        public Guid AcademicProgramId { get; set; }

        public string AcademicProgramCode { get; set; }

        public Guid CurriculumId { get; set; }

        public string CurriculumCode { get; set; }

        public string PaternalSurname { get; set; }

        public string MaternalSurname { get; set; }

        public string Names { get; set; }

        public string Document { get; set; }

        public string DocumentType { get; set; }

        public DateTime Birthday { get; set; }

        public string Sex { get; set; }

        public string DepartmentCode { get; set; }

        public string ProvinceCode { get; set; }

        public string DistrictCode { get; set; }

        public string Address { get; set; }

        public string Email { get; set; }

        public string MysqlPassword { get; set; }

        public string MysqlPasswordHint { get; set; }

        public string UserWeb { get; set; }

        public string Phone { get; set; }

        public string AdmissionType { get; set; }

        public string CivilStatus { get; set; }

        public Guid StudentId { get; set; }

        public string AdmissionTermRelationId { get; set; }
        public string FirstTermRelationId { get; set; }

    }
}
