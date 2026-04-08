using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AKDEMIC.INDICATORS.Report.DegreeReports.ReportModels;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INDICATORS.Report.DegreeReports.ReportViews
{
    public interface IDegreeReportViewService
    {
        /*Reporte 1*/
        Task<IActionResult> GetTotalNumberOfBachelorsAsView();
        Task<IActionResult> GetFacultiesAsData(string q);
        Task<IActionResult> GetCareersByFacultyAsData(Guid faculyId);
        Task<IActionResult> GetAcademicProgramsAsData(Guid cid);
        Task<IActionResult> GetBachelorsAsData(TotalNumberOfBachelorsDataViewModel model);
        Task<IActionResult> GetBachelorsByCareerAsData(Guid cid);

        /*Reporte 2*/
        Task<IActionResult> GetTotalAmountOfDegreesAccordingToProcedureModeAsView();
        Task<IActionResult> GetTotalAmountOfDegreesAccordingToProcedureModeAsData(bool userIsInRoleSuperadmin, Guid? careerId = null);

        /*Reporte3 */
        IActionResult GetGraduatedReport();
        Task<IActionResult> GetGraduatedReportChart(List <Guid> careers);
    }
}