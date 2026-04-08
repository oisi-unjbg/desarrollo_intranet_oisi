using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AKDEMIC.INDICATORS.Report.EvaluationReports.ReportViews
{
    public interface IEvaluationReportViewService
    {
        IActionResult GetAllOfProjectsByStatusAsView();
        IActionResult GetAllOfProjectsByStatusAsData(int year = 0);
    }
}