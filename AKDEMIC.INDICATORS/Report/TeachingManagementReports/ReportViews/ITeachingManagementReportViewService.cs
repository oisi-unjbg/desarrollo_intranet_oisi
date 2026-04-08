using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.INDICATORS.Report.TeachingManagementReports.ReportViews
{
    public interface ITeachingManagementReportViewService
    {
        IActionResult GetTeacherByAcademicDepartmentAsView();
        Task<IActionResult> GetTeacherByAcademicDepartmentAsDatatable(Guid? academicDepartmentId = null);
        Task<IActionResult> GetTeacherByAcademicDepartmentAsChart(Guid? academicDepartmentId = null);

        IActionResult GetTermInformsAsView();
        Task<IActionResult> GetTermInformsAsDatatable(int? type = null);
        Task<IActionResult> GetTermInformsAsChart(int? type = null);




    }
}
