using System;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    [Route("admin/reporte-horario-docentes")]
    public class TeacherScheduleReportController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ITermService _termService;
        private readonly ITeacherScheduleService _teacherScheduleService;

        public TeacherScheduleReportController(
            IDataTablesService dataTablesService,
            ITermService termService,
            ITeacherScheduleService teacherScheduleService
            )
        {
            _dataTablesService = dataTablesService;
            _termService = termService;
            _teacherScheduleService = teacherScheduleService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get-datatable")]
        public async Task<IActionResult> GetDatatable(Guid termId, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _teacherScheduleService.GetReportTeacherSchedulesDatatable(parameters, termId, search);
            return Ok(result);
        }

        [HttpGet("get-excel")]
        public async Task<IActionResult> GetExcel(Guid termId)
        {
            var term = await _termService.Get(termId);
            var result = await _teacherScheduleService.GetReportTeacherSchedulesTemplate(termId);

            var dt = new DataTable
            {
                TableName = "Horarios Asignados"
            };

            dt.Columns.Add("Departamento Académico");
            dt.Columns.Add("Usuario Docente");
            dt.Columns.Add("Nombre Completo");
            dt.Columns.Add("Cod. Curso");
            dt.Columns.Add("Curso");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Programa de Estudio");
            dt.Columns.Add("Plan de Estudio");
            dt.Columns.Add("Ciclo");
            dt.Columns.Add("Sección");
            dt.Columns.Add("Número de Matriculados");
            dt.Columns.Add("Día");
            dt.Columns.Add("Horario");
            dt.Columns.Add("Aula");
            dt.Columns.Add("Tipo de Hora");

            foreach (var item in result)
            {
                dt.Rows.Add(
                    item.AcademicDepartment,
                    item.TeacherUserName,
                    item.TeacherFullName,
                    item.CourseCode,
                    item.CourseName,
                    item.Career,
                    item.AcademicProgram,
                    item.Curriculum,
                    item.AcademicYear,
                    item.Section,
                    item.Enrolled,
                    item.WeekDay,
                    $"{item.StartTimeLocalFormat} - {item.EndTimeLocalFormat}",
                    item.Classroom,
                    item.ScheduleSessionType
                    );
            }

            dt.AcceptChanges();

            var fileName = $"Listado de Horarios Asignados {term.Name}.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Listado de Horarios Asignados {term.Name}", null, 15);

                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
