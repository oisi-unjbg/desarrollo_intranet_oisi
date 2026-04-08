using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.INDICATORS.Report.TutoringReports.ReportViews
{
    public interface ITutoringReportViewService
    {
        IActionResult GetAllTutorsAsView();
        IActionResult GetAllTutoringsAsView();
        Task<IActionResult> GetAllTutoringsMadeByTutorByFacultyIdAsView();


        Task<IActionResult> GetAllTutorsAsData(Guid? termId = null);
        Task<IActionResult> GetAllTutoringsAsData(Guid? termId = null);
        Task<IActionResult> GetAllTutoringsMadeByTutorByFacultyIdAsData(int tutoringSessionType ,Guid? careerId = null , Guid? termId = null);
        Task<IActionResult> GetAllTutoringsMadeByTutorByFacultyIdAsDataTable(Guid? careerId = null);
    }
}