using Microsoft.CodeAnalysis.MSBuild;
using System;
using System.Collections.Generic;
using System.Text;

namespace AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Templates.PerformanceEvaluationUser
{
    public class PerformanceEvaluationUserReportTemplate
    {
        public bool VigesimalScale { get; set; }

        public string PerformanceEvaluation { get; set; }
        public string AcademicDepartment { get; set; }
        public int TeachersSurveyed { get; set; }
        public decimal Average { get; set; }
        public string Image { get; set; }
        public string Term { get; set; }
        public byte Target { get; set; }
        public List<PerformanceEvaluationUserReportDetailTemplate> Users { get; set; }
        public List<PerformanceEvaluationRubricTemplate> Rubrics { get; set; }

    }

    public class PerformanceEvaluationUserReportDetailTemplate
    {
        public string AcademicDepartment { get; set; }

        public int Number { get; set; }
        public string UserId { get; set; }
        public string UserCode { get; set; }
        public string UserFullName { get; set; }
        public string RaitingStr { get; set; }
        public PerformanceEvaluationStudentTemplate StudentsEvaluation { get ; set; }
        public List<PerformanceEvaluationTeacherSectionTemplate> TeacherSections { get; set; }
        //
        public decimal VigesimalStudentFinalGrade { get; set; }
        public decimal VigesimalDeanFinalGrade { get; set; }
        public decimal VigesimalAcademicDepartmentDirectorFinalGrade { get; set; }
        public decimal VigesimalCareerDirectorFinalGrade { get; set; }
        public decimal VigesimalResearchCoordinatorFinalGrade { get; set; }
        public decimal VigesimalSocialResponsabilityCoordinatorFinalGrade { get; set; }
        public decimal VigesimalTutoringCoordinatorFinalGrade { get; set; }
        public decimal VigesimalFinalGradeAuthorities { get ; set; }
        public decimal VigesimalFinalGrade { get; set; }
        //
        public decimal TotalStudentFinalGrade { get; set; }
        public decimal TotalDeanFinalGrade { get; set; }
        public decimal TotalAcademicDepartmentDirectorFinalGrade { get; set; }
        public decimal TotalCareerDirectorFinalGrade { get; set; }
        public decimal TotalResearchCoordinatorFinalGrade { get; set; }
        public decimal TotalSocialResponsabilityCoordinatorFinalGrade { get; set; }
        public decimal TotalTutoringCoordinatorFinalGrade { get; set; }
        public decimal TotalFinalGradeAuthorities { get; set; }
        public decimal TotalFinalGrade { get; set; }
    }

    public class PerformanceEvaluationStudentTemplate
    {
        public int Total { get; set; }
        public int Answered { get; set; }
        public int Remaining { get; set; }
        public decimal VigesimalFinalGrade { get; set; }
        public decimal TotalFinalGrade { get; set; }
    }

    public class PerformanceEvaluationTeacherSectionTemplate
    {
        public int AcademicYear { get; set; }
        public string Section { get; set; }
        public string Faculty { get; set; }
        public string Career { get; set; }
        public string CourseCode { get; set; }
        public string Course { get; set; }
        public decimal TotalFinalGrade { get; set; }
        public int Surveyed { get; set; }
        public decimal Score { get; set; }
    }

    public class PerformanceEvaluationRubricTemplate
    {
        public string Description { get; set; }
        public decimal Min { get; set; }
        public decimal Max { get; set; }
    }
}
