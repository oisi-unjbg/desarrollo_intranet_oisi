using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles = 
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY+ "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR+ "," + ConstantHelpers.ROLES.ACADEMIC_RECORD + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.VICERRECTOR)]
    [Area("Report")]
    [Route("reporte/encuesta-matriculados")]
    public class EnrollmentSurveyController : BaseController
    {
        private readonly IEnrollmentSurveyStudentService _enrollmentSurveyStudentService;

        public EnrollmentSurveyController(IEnrollmentSurveyStudentService enrollmentSurveyStudentService)
        {
            _enrollmentSurveyStudentService = enrollmentSurveyStudentService;
        }
        /// <summary>
        /// Retorna la vista inicial del reporte de la encuesta de matriculados
        /// </summary>
        /// <returns>Vista del reporte de la encuesta</returns>
        public IActionResult Index()
            => View();

        /// <summary>
        /// Retorna el objeto con los datos del reporte gráfico de la encuesta estática y sus totales de alumnos por respuesta
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="facultyId">Id de la faculta</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Objeto con los datos del gráfico</returns>
        [HttpGet("get-chart")]
        public async Task<IActionResult> GetChart(Guid? termId, Guid? facultyId, Guid? careerId)
        {
            var result = await _enrollmentSurveyStudentService.GetSurveyChart(termId, facultyId, careerId, User);
            return Ok(result);
        }
        /// <summary>
        /// Retorna el objeto con los datos del reporte gráfico del total de alumnos que han respondido la encuesta por escuela profesional
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns>Objeto con los datos del gráfico</returns>
        [HttpGet("get-chart-career")]
        public async Task<IActionResult> GetChartCareer(Guid? termId)
        {
            var result = await _enrollmentSurveyStudentService.GetSurveyStudentsByCareerChart(termId, User);
            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte en formato Excel con el detalle de respuestas por cada estudiante
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("reporte-detallado")]
        public async Task<IActionResult> DetailedReport(Guid? termId)
        {
            var data = await _enrollmentSurveyStudentService.GetDetailedReport(termId);
            var dt = new System.Data.DataTable
            {
                TableName = "Reporte detallado de Encuesta"
            };

            dt.Columns.Add("Usuario");
            dt.Columns.Add("Estudiante");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("¿Cuenta con laptop o computadora?");
            dt.Columns.Add("¿Cuenta con acceso a internet permanente?");
            dt.Columns.Add("Cuenta con smartphone?");
            dt.Columns.Add("Tipo de Conexión a internet");

            foreach (var student in data.Answers)
            {
                dt.Rows.Add(
                    student.UserName,
                    student.FullName,
                    student.Career,
                    student.HasComputerOrLaptop,
                    student.HasInternet,
                    student.HasSmartphone,
                    student.InternetConnectionType
                    );
            }

            dt.AcceptChanges();
            var fileName = $"Reporte detallado - Perido {data.TermName}.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Reporte Detallado - Periodo {data.TermName}",null);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
