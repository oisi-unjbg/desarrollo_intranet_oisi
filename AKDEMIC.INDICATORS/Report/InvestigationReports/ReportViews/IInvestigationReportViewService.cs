using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.INDICATORS.Report.InvestigationReports.ReportViews
{
    public interface IInvestigationReportViewService
    {
        IActionResult GetOnGoingInvestigationsAsView();

        Task<IActionResult> GetOnGoingInvestigationsAsData(int investigationType, Guid? academicProgramId = null);





        //IActionResult GetRegisteredResearchersAsView();
        ////
        //Task<IActionResult> GetRegisteredResearchersAsData(string startSearchDate = null, string endSearchDate = null);
    }
}
