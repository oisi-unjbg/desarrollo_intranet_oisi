using System;
using System.Threading.Tasks;
//using AKDEMIC.INDICATORS.Report.BolsaReports.ReportModels;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INDICATORS.Report.BolsaReports.ReportViews
{
    public interface IBolsaReportViewService
    {
        IActionResult GetJobsOffersForCompaniesAsView();
        Task<IActionResult> GetJobsOffersForCompaniesAsData(string startSearchDate = null, string endSearchDate = null);

        IActionResult GetWorkingBachelorsAsView();
        Task<IActionResult> GetWorkingBachelorsAsData(string startSearchDate = null, string endSearchDate = null);

        Task<IActionResult> GetStudentsGraduatedAndQualifiedAsView();
        Task<IActionResult> GetStudentsGraduatedAndQualifiedAsData(int studentState = 0, Guid? careerId = null, string startSearchDate = null, string endSearchDate = null);
        Task<IActionResult> GetStudentsGraduatedAndQualifiedDatatable(int studentState = 0, Guid? careerId = null, string startSearchDate = null, string endSearchDate = null);

        IActionResult GetStudentsGraduatedInLessThan5YearsAsView();
        Task<IActionResult> GetStudentsGraduatedInLessThan5YearsAsData(Guid? termId = null);

        Task<IActionResult> GetJobOfferByCareersAsView();
        Task<IActionResult> GetJobOfferByCareersAsData(Guid? careerId = null, string startSearchDate = null, string endSearchDate = null);

        IActionResult GetBachelorAndQualifiedBySuneduAsView();
        Task<IActionResult> GetBachelorAndQualifiedBySuneduAsData(Guid? careerId = null, string startSearchDate = null, string endSearchDate = null);

    }
}