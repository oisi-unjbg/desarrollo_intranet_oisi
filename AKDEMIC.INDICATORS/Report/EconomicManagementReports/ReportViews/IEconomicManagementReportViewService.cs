using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AKDEMIC.INDICATORS.Report.EconomicManagementReports.ReportViews
{
    public interface IEconomicManagementReportViewService
    {
        IActionResult IncomeByCostCenters();
        Task<IActionResult> IncomeByCostCentersData(string startSearchDate = null, string endSearchDate = null);
        Task<IActionResult> IncomeByCostCentersChart(string startSearchDate = null, string endSearchDate = null);

        IActionResult BudgetBalanceByCostCenters();
        Task<IActionResult> BudgetBalanceByCostCentersData(string startSearchDate = null, string endSearchDate = null);
        Task<IActionResult> BudgetBalanceByCostCentersChart(string startSearchDate = null, string endSearchDate = null);
    }
}