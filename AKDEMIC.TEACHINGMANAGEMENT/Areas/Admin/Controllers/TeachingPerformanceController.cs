using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeachingPerformanceViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY)]
    [Area("Admin")]
    [Route("admin/rendimiento-docente")]
    public class TeachingPerformanceController : BaseController
    {
        private readonly IScaleExtraPerformanceEvaluationFieldService _scaleExtraPerformanceEvaluationFieldService;
        private readonly AkdemicContext _context;
        private readonly IDataTablesService _dataTablesService;

        public TeachingPerformanceController(
            IScaleExtraPerformanceEvaluationFieldService scaleExtraPerformanceEvaluationFieldService,
            AkdemicContext context,
            IDataTablesService dataTablesService
            )
        {
            _scaleExtraPerformanceEvaluationFieldService = scaleExtraPerformanceEvaluationFieldService;
            _context = context;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get-datatable")]
        public async Task<IActionResult> _TeachingPerformanceDatatable(Guid? academicDeparmentId, string terms, string search)
        {
            var termsList = JsonConvert.DeserializeObject<List<Guid>>(terms);
            var result = await _scaleExtraPerformanceEvaluationFieldService.GetPerformanceEvaluationResult(academicDeparmentId, termsList, search);
            return PartialView(result);
        }

        [HttpGet("get-excel")]
        public async Task<IActionResult> GetTeachingPerformanceExcel(Guid? academicDeparmentId, string terms)
        {
            var termsList = JsonConvert.DeserializeObject<List<Guid>>(terms);
            var result = await _scaleExtraPerformanceEvaluationFieldService.GetPerformanceEvaluationResult(academicDeparmentId, termsList, null);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Departamento Académico");
            dt.Columns.Add("Usuario");
            dt.Columns.Add("Nombre Completo");

            foreach (var term in result.Terms)
            {
                foreach (var eva in term.Evaluations)
                {
                    dt.Columns.Add($"{term.Term} - {eva.EvaluationCode}");
                }
            }

            foreach (var teacher in result.Teachers)
            {
                var teacherEvaluations = new List<string>();

                teacherEvaluations.Add(teacher.AcademicDepartment);
                teacherEvaluations.Add(teacher.UserName);
                teacherEvaluations.Add(teacher.Teacher);

                foreach (var term in result.Terms)
                {

                    foreach (var eva in term.Evaluations)
                    {
                        var teacherTerm = teacher.Terms.Where(x => x.Id == term.Id).SelectMany(x => x.Evaluations).ToList();
                        var evaluationTeacher = teacherTerm.Where(x => x.EvaluationCode == eva.EvaluationCode).FirstOrDefault();

                        if (evaluationTeacher != null)
                        {
                            teacherEvaluations.Add(evaluationTeacher.Qualification.ToString());
                        }
                        else
                        {
                            teacherEvaluations.Add("-");
                        }
                    }
                }

                var data = teacherEvaluations.ToArray();

                dt.Rows.Add(data);
            }

            dt.AcceptChanges();

            var fileName = $"Rendimiento de docentes.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Docentes", null);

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
