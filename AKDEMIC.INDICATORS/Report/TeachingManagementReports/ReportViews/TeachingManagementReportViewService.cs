using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.INDICATORS.Report.TeachingManagementReports.ReportModels;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using static AKDEMIC.INDICATORS.Helpers.ConstantHelpers;

namespace AKDEMIC.INDICATORS.Report.TeachingManagementReports.ReportViews
{
    public class TeachingManagementReportViewService : CommonReportsService , ITeachingManagementReportViewService
    {
        private readonly AkdemicContext _context;
        private readonly IDataTablesService _dataTablesService;

        public TeachingManagementReportViewService(AkdemicContext context, IDataTablesService dataTablesService)
        {
            _context = context;
            _dataTablesService = dataTablesService;
            SystemUrl = InformationSystems.TeachingManagement.URL;
            SystemName = InformationSystems.TeachingManagement.NAME;
        }

        public IActionResult GetTeacherByAcademicDepartmentAsView()
        {
            ReportUrl = InformationSystems.TeachingManagement.CANTIDAD_TOTAL_DE_DOCENTES_POR_DEPARTAMENTO_ACADEMICO;
            var model = new TeachingManagementViewModel();

            return View("Report/TeachingManagement/ReportViews/CantidadDocentesPorDepartamentoAcademico", model);
        }

        public async Task<IActionResult> GetTeacherByAcademicDepartmentAsDatatable(Guid? academicDepartmentId = null)
        {
            //datatable
            var sentParameters = _dataTablesService.GetSentParameters();

            Expression<Func<Teacher, dynamic>> orderByPredicate = null;

            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.User.UserName); break;
                case "1":
                    orderByPredicate = ((x) => x.User.Name); break;
                case "2":
                    orderByPredicate = ((x) => x.User.PaternalSurname); break;
                case "3":
                    orderByPredicate = ((x) => x.User.MaternalSurname); break;
                case "4":
                    orderByPredicate = ((x) => x.AcademicDepartment.Name);  break;
            }

            var query = _context.Teachers
                .AsQueryable();

            if (academicDepartmentId != null)
                query = query.Where(x => x.AcademicDepartmentId == academicDepartmentId);

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection,orderByPredicate)
                .Select(x => new
                {
                    userName = x.User.UserName,
                    name = x.User.Name,
                    paternalSurname = x.User.PaternalSurname,
                    maternalSurname = x.User.MaternalSurname,
                    academicDepartment = x.AcademicDepartment.Name,
                })
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .ToListAsync();

            var recordsTotal = data.Count;

            var result = new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };

            return Ok(result);
        }

        public async Task<IActionResult> GetTeacherByAcademicDepartmentAsChart(Guid? academicDepartmentId = null)
        {
            var query = _context.Teachers
                .AsQueryable();

            if (academicDepartmentId != null)
                query = query.Where(x => x.AcademicDepartmentId == academicDepartmentId);

            var teachers = await query
                .GroupBy(x => x.AcademicDepartmentId)
                .Select(x => new 
                {
                    AcademicDepartmentId = x.Key,
                    Count = x.Count()
                })
                .ToListAsync();

            var academicDepartments = await _context.AcademicDepartments
                .Select(x => new
                {
                    x.Name,
                    x.Id
                }).ToListAsync();

            var data = academicDepartments
                .Select(x => new
                {
                    AcademicDepartment = x.Name,
                    Teachers = teachers.Where(y => y.AcademicDepartmentId == x.Id).Select(x => x.Count).FirstOrDefault()
                }).ToList();

            var result = new
            {
                categories = data.Select(x => x.AcademicDepartment).ToList(),
                data = data.Select(x => x.Teachers).ToList()
            };

            return Ok(result);
        }

        public IActionResult GetTermInformsAsView()
        {
            ReportUrl = InformationSystems.TeachingManagement.CANTIDAD_TOTAL_DE_INFORMES_SUBIDOS_A_TIEMPO_POR_TIPO;
            var model = new TeachingManagementViewModel();

            return View("Report/TeachingManagement/ReportViews/CantidadInformesSubidosATiempoPorTipo", model);
        }

        public async Task<IActionResult> GetTermInformsAsDatatable(int? type = null)
        {
            //datatable
            var sentParameters = _dataTablesService.GetSentParameters();

            Expression<Func<Teacher, dynamic>> orderByPredicate = null;

            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.User.UserName); break;
                case "1":
                    orderByPredicate = ((x) => x.User.Name); break;
                case "2":
                    orderByPredicate = ((x) => x.User.PaternalSurname); break;
                case "3":
                    orderByPredicate = ((x) => x.User.MaternalSurname); break;
                case "4":
                    orderByPredicate = ((x) => x.Career.Name); break;
            }

            var query = _context.Teachers
                .AsNoTracking();

            var teacherInforms = _context.TeacherTermInforms
                            .AsQueryable();

            if (type != null)
            {
                teacherInforms = teacherInforms.Where(x => x.TermInform.Type == type);
            }

            query = query.Where(x => teacherInforms.Any(y => y.TeacherId == x.UserId));

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    userName = x.User.UserName,
                    name = x.User.Name,
                    paternalSurname = x.User.PaternalSurname,
                    maternalSurname = x.User.MaternalSurname,
                    career = x.Career.Name,
                })
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .ToListAsync();

            var recordsTotal = data.Count;

            var result = new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };

            return Ok(result);
        }

        public async Task<IActionResult> GetTermInformsAsChart(int? type = null)
        {
            var teachers = _context.Teachers
                        .AsNoTracking();

            var query = _context.TeacherTermInforms
                            .AsNoTracking();

            if (type != null)
            {
                query = query.Where(x => x.TermInform.Type == type);
            }

            query = query.Where(x => teachers.Any(y => y.UserId == x.TeacherId));

            int finalTerm = 0;
            int midTerm = 0;

            finalTerm = await query.Where(x => x.TermInform.Type == ConstantHelpers.TERM_INFORM.TYPE.ENDTERM).CountAsync();
            midTerm = await query.Where(x => x.TermInform.Type == ConstantHelpers.TERM_INFORM.TYPE.HALFTERM).CountAsync();

            var result = new
            {
                categories = new string[2] { ConstantHelpers.TERM_INFORM.TYPE.VALUES[ConstantHelpers.TERM_INFORM.TYPE.ENDTERM], ConstantHelpers.TERM_INFORM.TYPE.VALUES[ConstantHelpers.TERM_INFORM.TYPE.HALFTERM] },
                data = new int[2] { finalTerm, midTerm }
            };

            return Ok(result);
        }
    }
}
