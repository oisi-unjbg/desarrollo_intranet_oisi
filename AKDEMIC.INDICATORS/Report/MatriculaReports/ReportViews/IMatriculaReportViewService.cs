using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INDICATORS.Report.MatriculaReports.ReportViews
{
    public interface IMatriculaReportViewService
    {
        Task<IActionResult> GetTotalNumberOfStudentsEnrolledByCareerPerAcademicPeriodAsView();
        Task<IActionResult> GetTotalNumberOfStudentsEnrolledByCareerPerAcademicPeriodAsData(Guid termId);

        //Ingresantes
       IActionResult  GetTotalNumberOfEntrantsOfTheAdmissionExamByCareerAsView();
        Task<IActionResult> GetTotalNumberOfEntrantsOfTheAdmissionExamByCareerAsData(Guid? termId = null, Guid? careerId = null , Guid? admissionTypeId = null, Guid? academicProgramId = null);


        //IActionResult GetTotalNumberOfPostulantsOfTheAdmissionExamByCareerAsView();
        //Task<IActionResult> GetTotalNumberOfPostulantsOfTheAdmissionExamByCareerAsData(Guid? termId = null, Guid? careerId = null, Guid? admissionTypeId = null, Guid? academicProgramId = null);

        IActionResult GetStudentsEnrolledByTermAsView();
        Task<IActionResult> GetStudentsEnrolledByTermAsData(Guid? termId = null , Guid? careerId = null, Guid? academicProgramId = null );
    }
}
