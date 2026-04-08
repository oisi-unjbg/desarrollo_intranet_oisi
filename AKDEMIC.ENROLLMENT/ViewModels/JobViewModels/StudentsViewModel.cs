using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.ViewModels.JobViewModels
{
    public class StudentsViewModel
    {
        public string UserName { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
        public string Name { get; set; }
        public string Career { get; set; }
        public string CareerCode { get; set; }
        public int CurrentAcademicYear { get; set; }
        public string Curriculum { get; set; }
        public string CurriculumRelationId { get; set; }
        public string academicProgramRelationId { get; set; }
        public string CampusName { get; set; }
        public string DNI { get; set; }
        public byte DocumentType { get; set; }
        public string Document { get; set; }
        public string Email { get; set; }
        public string PersonalEmail { get; set; }
        public string PhoneNumber { get; set; }
        public string DepartmentName { get; set; }
        public string ProvinceName { get; set; }
        public string DistrictName { get; set; }
        public string Address { get; set; }
        public string BirthDate { get; set; }
        public string Sex { get; set; }
        public string AdmissionTermRelationId { get; set; }
        public string AdmissionTypeRelationId { get; set; }
        public int StudentStatus { get; set; }
        public string FirstEnrollmentTermRelationId { get; set; }
        public string EnrollmentFeeName { get; set; }
    }

    public class TeachersViewModel
    {
        public string UserName { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
        public string Name { get; set; }
        public string FullName { get; set; }
        public string DNI { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string BirthDate { get; set; }
        public string AcademicDepartment { get; set; }
        public string LaborRegime { get; set; }
        public string LaborCondition { get; set; }
        public string LaborCategory { get; set; }
    }

    public class TeacherSectionJaguarSoft
    {
        public string UserName { get; set; }
        public string TermRelationId { get; set; }
        public string CourseCode { get; set; }
        public string CourseCareer { get; set; }
        public string SectionName { get; set; }
    }

    //UNAH job
    public class StudentEmailAdmissionTermViewModel
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string AdmissionTermYear { get; set; }
        public string AdmissionTermNumber { get; set; }
    }
}
