using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.INDICATORS.Report.EscalafonReports.ReportViews
{
    public interface IEscalafonReportViewService
    {
        Task<IActionResult> GetQuantityOfAllTeachersAsView();
        Task<IActionResult> GetQuantityOfAllHiredTeachersAsView();
        IActionResult GetQuantityOfAllTeachersByAcademicDegreeAsView();

        Task<IActionResult> GetQuantityOfAllTeachersByTermIdAsData(Guid? termId = null, Guid? academicDepartmentId = null , Guid? dedicationId = null, Guid? categoryId = null, Guid? conditionId = null);
        Task<IActionResult> GetQuantityOfAllTeachersByTermIdAsChart(Guid? termId = null , Guid? academicDepartmentId = null , Guid? dedicationId = null, Guid? categoryId = null, Guid? conditionId = null);

        Task<IActionResult> GetQuantityOfAllHiredTeachersByTermIdAsData(Guid termId);
        Task<IActionResult> GetQuantityOfAllTeachersByAcademicDegreeAsData(Guid? termId = null , Guid? academicDepartmentId = null);

        IActionResult GetAllTeacherByDedicationAsView();
        Task<IActionResult> GetAllTeacherByDedicationAsData(Guid? academicDepartmentId = null , Guid? regimeId = null);

        IActionResult GetAllTeacherByInstitutionTopAsView();
        Task<IActionResult> GetAllTeacherByInstitutionTopAsData(Guid? academicDepartmentId = null);
    }
}
