using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.INDICATORS.Report.IntranetReports.ReportViews
{
    public interface IIntranetReportViewService
    {
        Task<IActionResult> GetQuantityOfAllPassingStudentsAsView();
        Task<IActionResult> GetQuantityOfAllPassingStudentsByAllTermsAsData();
        Task<IActionResult> GetQuantityOfAllPassingStudentsByTermIdAsData(Guid termId);
        Task<IActionResult> GetQuantityOfAllPassingStudentsByTermIdAndFacultyIdAsData(Guid termId, Guid facultyId);

        IActionResult GetSurveyTeacherSatisfactionAsView();
        Task<IActionResult> GetSurveyTeacherSatisfactionAsData(Guid? careerId = null);
    }
}