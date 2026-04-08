using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.ViewModels.JobViewModels
{
    public class AcademicHistoryViewModel
    {
        public Guid StudentId { get; set; }

        public Guid CourseId { get; set; }

        public Guid Id { get; set; }

        public int TermYear { get; set; }

        public string TermNumber { get; set; }

        public byte Type { get; set; }

        public bool IsSummerTerm { get; set; }
    }

    public class IcaAcademicHistoryViewModel
    {
        public string CourseCode { get; set; }
        public string SectionCode { get; set; }
        public string TermRelationId { get; set; }
        public string UserName { get; set; }
        public string StudentCareerCode { get; set; }
        public string GradeEncrypted { get; set; }
        public int Grade { get; set; }
        public int GradeType { get; set; }
    }

    public class UnabAcademicHistoryViewModel
    {
        public string TermRelationId { get; set; }
        public string CourseCareerCode { get; set; }
        public string CourseCurriculumCode { get; set; }
        public string CourseCode { get; set; }
        public Guid? CourseId { get; set; }
        public string SectionCode { get; set; }
        public string UserName { get; set; }
        public int Grade { get; set; }
    }

    public class IcaCoursesExcelViewModel
    {
        public string CourseCode { get; set; }
        public string CurriculumCode { get; set; }
        public string CourseCareerCode { get; set; }
        public string CourseName { get; set; }
        public int AcademicYearCourse { get; set; }
        public decimal CourseCredits { get; set; }
    }

    public class IcaStudentViewModel
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Dni { get; set; }
        public string Name { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
        public int Sex { get; set; }
        public string CareerCode { get; set; }
        public string AdmissionTermRelationId { get; set; }
        public string AdmissionTypeRelationId { get; set; }
        public string CurriculumCode { get; set; }
        public int CurrentAcademicYear { get; set; }
    }
}
