using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.INDICATORS.Report.IntranetReports.ReportDownloadableFiles
{
    public interface IIntranetReportDownloadableFiles
    {
        /// <summary>
        /// Cantidad total de alumnos aprobados por cada periodo.
        /// </summary>
        /// <returns>OkResult</returns>
        Task<IActionResult> DownloadQuantityOfAllPassingStudentsByAllTermsReportAsPdf();

        /// <summary>
        /// Cantidad total de alumnos aprobados por id de periodo.
        /// </summary>
        /// <param name="termId">Id de periodo.</param>
        /// <returns></returns>
        Task<IActionResult> DownloadQuantityOfAllPassingStudentsByTermIdReportAsPdf(Guid termId);

        /// <summary>
        /// Cantidad total de alumnos aprobados por id de periodo e id de facultad.
        /// </summary>
        /// <param name="termId">Id de periodo.</param>
        /// <param name="facultyId">Id de facultad.</param>
        /// <returns></returns>
        Task<IActionResult> DownloadQuantityOfAllPassingStudentsByTermIdAndFacultyIdReportAsPdf(Guid termId, Guid facultyId);
    }
}