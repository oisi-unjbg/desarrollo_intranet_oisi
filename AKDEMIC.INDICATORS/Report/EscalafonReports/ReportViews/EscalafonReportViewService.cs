using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.INDICATORS.Helpers;
using AKDEMIC.INDICATORS.Report.EscalafonReports.ReportModels;
using AKDEMIC.INDICATORS.Views.InformationSystem.Report.Escalafon.ReportViewModels;
using AKDEMIC.REPOSITORY.Data;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using static AKDEMIC.INDICATORS.Helpers.ConstantHelpers;

namespace AKDEMIC.INDICATORS.Report.EscalafonReports.ReportViews
{
    public class EscalafonReportViewService : CommonReportsService, IEscalafonReportViewService
    {
        private readonly AkdemicContext _context;
        private readonly IDataTablesService _dataTablesService;

        public EscalafonReportViewService(AkdemicContext context, IDataTablesService dataTablesService)
        {
            _context = context;
            _dataTablesService = dataTablesService;
            SystemUrl = InformationSystems.Escalafon.URL;
            SystemName = InformationSystems.Escalafon.NAME;
        }

        public async Task<IActionResult> GetQuantityOfAllHiredTeachersAsView()
        {
            ReportUrl = InformationSystems.Escalafon.CANTIDAD_TOTAL_DE_DOCENTES_CONTRATADOS;

            // Select de "Periodo Académico"
            var terms = await _context.Terms.Select(x => new SelectListItem { Value = $"{x.Id}", Text = x.Name }).OrderByDescending(x => x.Text).ToListAsync();
            var currentTerm = await _context.Terms.Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE).Select(x => x.Id).FirstOrDefaultAsync();

            var model = new QuantityOfAllHiredTeachers
            {
                TermsSelectList = new SelectList(terms, "Value", "Text", $"{currentTerm}")
            };


            return View("Report/Escalafon/ReportViews/CantidadTotalDeDocentesContratados", model);
        }

        public async Task<IActionResult> GetQuantityOfAllTeachersAsView()
        {
            ReportUrl = InformationSystems.Escalafon.CANTIDAD_TOTAL_DE_DOCENTES;

            // Select de "Periodo Académico"
            var terms = await _context.Terms.Select(x => new SelectListItem { Value = $"{x.Id}", Text = x.Name }).OrderByDescending(x => x.Text).ToListAsync();
            var currentTerm = await _context.Terms.Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE).Select(x => x.Id).FirstOrDefaultAsync();

            var model = new QuantityOfAllTeachers
            {
                TermsSelectList = new SelectList(terms, "Value", "Text", $"{currentTerm}")
            };


            return View("Report/Escalafon/ReportViews/CantidadTotalDeDocentes", model);
        }

        public IActionResult GetQuantityOfAllTeachersByAcademicDegreeAsView()
        {
            ReportUrl = InformationSystems.Escalafon.CANTIDAD_TOTAL_DE_DOCENTES_POR_GRADO_ACADEMICO;

            var model = new QuantityOfAllTeachersByAcademicDegree();

            return View("Report/Escalafon/ReportViews/CantidadTotalDeDocentesPorGradoAcademico", model);
        }

        public async Task<IActionResult> GetQuantityOfAllTeachersByTermIdAsChart(Guid? termId = null , Guid? academicDepartmentId = null , Guid? dedicationId = null, Guid? categoryId = null, Guid? conditionId = null)
        {
            var teacherSections = _context.TeacherSections.AsQueryable();

            if (termId != null)
                teacherSections = teacherSections.Where(x => x.Section.CourseTerm.TermId == termId);

            if (academicDepartmentId != null)
                teacherSections = teacherSections.Where(x => x.Teacher.AcademicDepartmentId == academicDepartmentId);

            if (dedicationId != null)
                teacherSections = teacherSections.Where(x => x.Teacher.TeacherDedicationId == dedicationId);

            if (conditionId != null)
                teacherSections = teacherSections.Where(x => x.Teacher.User.WorkerLaborInformation.WorkerLaborConditionId == conditionId);

            if (categoryId != null)
                teacherSections = teacherSections.Where(x => x.Teacher.User.WorkerLaborInformation.WorkerLaborCategoryId == categoryId);


            var teachers = _context.Teachers.AsNoTracking();

            teachers = teachers.Where(x => teacherSections.Any(y => y.TeacherId == x.UserId));

            var academicDepartments = await _context.AcademicDepartments
                .Select(x => new
                {
                    AcademicDepartment = x.Name,
                    Teachers = teachers.Where(y => y.AcademicDepartmentId == x.Id).Select(y => y.UserId).Count()
                }).ToListAsync();

            var result = new
            {
                categories = academicDepartments.Select(x => x.AcademicDepartment).ToList(),
                data = academicDepartments.Select(x => x.Teachers).ToList()
            };

            return Ok(result);
        }

        public async Task<IActionResult> GetQuantityOfAllHiredTeachersByTermIdAsData(Guid termId)
        {
            var query = _context.TeacherSections
                .Where(x => x.Section.CourseTerm.TermId == termId)
                .AsNoTracking();

            var academicDepartments = await _context.AcademicDepartments
                .Select(x => new
                {
                    x.Name,
                    Count = query.Where(y => y.Teacher.AcademicDepartmentId == x.Id).Select(y => y.TeacherId).Distinct().Count()
                }).ToListAsync();

            var result = new
            {
                categories = academicDepartments.Select(x => x.Name).ToList(),
                data = academicDepartments.Select(x => x.Count).ToList()
            };

            return Ok(result);
        }

        public async Task<IActionResult> GetQuantityOfAllTeachersByAcademicDegreeAsData(Guid? termId = null , Guid? academicDepartmentId = null)
        {
            var academicDegrees = ConstantHelpers.USER_LABOR_INFORMATION.TEACHER_LEVEL_STUDIE.VALUES.OrderByDescending(x => ConstantHelpers.USER_LABOR_INFORMATION.TEACHER_LEVEL_STUDIE.HIERARCHICAL_ORDER[x.Key]).ToList();

            var query = _context.TeacherSections.AsNoTracking();

            if (termId != null)
                query = query.Where(x => x.Section.CourseTerm.TermId == termId);

            if (academicDepartmentId != null)
                query = query.Where(x => x.Teacher.AcademicDepartmentId == academicDepartmentId);

            var teachersId = await query.Select(x => x.TeacherId).Distinct().ToListAsync();

            var doctoralCount = await _context.WorkerDoctoralDegrees.CountAsync(x => teachersId.Any(y => y == x.UserId));
            var masterCount = await _context.WorkerMasterDegrees.CountAsync(x => teachersId.Any(y => y == x.UserId));
            var professionalCount = await _context.WorkerProfessionalTitles.CountAsync(x => teachersId.Any(y => y == x.UserId));
            var bachelorCount = await _context.WorkerBachelorDegrees.CountAsync(x => teachersId.Any(y => y == x.UserId));
            var technicalCount = await _context.WorkerTechnicalStudies.CountAsync(x => teachersId.Any(y => y == x.UserId));
            var elementaryCount = await _context.WorkerSchoolDegrees.CountAsync(x => teachersId.Any(y => y == x.UserId));

            var studies = new List<string>
            {
                "Doctorado", "Maestría", "Titutlo Profesional" , "Bachiller" , "Estudios Tecnicos", "Secundaria/Primaria"
            };

            var studiesCount = new List<int>
            {
                doctoralCount , masterCount , professionalCount , bachelorCount , technicalCount , elementaryCount
            };


            var result = new
            {
                categories = studies,
                data = studiesCount
            };


            return Ok(result);
        }

        public async Task<IActionResult> GetQuantityOfAllTeachersByTermIdAsData(Guid? termId = null, Guid? academicDepartmentId = null, Guid? dedicationId = null, Guid? categoryId = null, Guid? conditionId = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            Expression<Func<TeacherInformationViewModel, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.AcademicDepartment);
                    break;
                case "1":
                    orderByPredicate = ((x) => x.Dedication);
                    break;
                case "2":
                    orderByPredicate = ((x) => x.Condition);
                    break;
                case "3":
                    orderByPredicate = ((x) => x.Category);
                    break;
            }

            var teacherSections = _context.TeacherSections.AsNoTracking();

            if (termId != null)
                teacherSections = teacherSections.Where(x => x.Section.CourseTerm.TermId == termId);

            if (academicDepartmentId != null)
                teacherSections = teacherSections.Where(x => x.Teacher.AcademicDepartmentId == academicDepartmentId);

            if (dedicationId != null)
                teacherSections = teacherSections.Where(x => x.Teacher.TeacherDedicationId == dedicationId);

            if (conditionId != null)
                teacherSections = teacherSections.Where(x => x.Teacher.User.WorkerLaborInformation.WorkerLaborConditionId == conditionId);

            if (categoryId != null)
                teacherSections = teacherSections.Where(x => x.Teacher.User.WorkerLaborInformation.WorkerLaborCategoryId == categoryId);

            var teachers = _context.Teachers.AsNoTracking();

            teachers = teachers.Where(x => teacherSections.Any(y => y.TeacherId == x.UserId));

            var recordsFiltered = await teachers
                .GroupBy(x => new { x.AcademicDepartmentId, x.TeacherDedicationId, x.User.WorkerLaborInformation.WorkerLaborConditionId, x.User.WorkerLaborInformation.WorkerLaborCategoryId })
                .Select(x => x.Key.AcademicDepartmentId)
                .CountAsync();

            //no usar string interpolation por alguna razon el query no me funciona con eso, y cambia la estrucutra del mismo por eso que se cae
            var data = await teachers
                .Select(x => new
                {
                    AcademicDepartment = x.AcademicDepartment.Name,
                    x.AcademicDepartmentId,
                    Dedication = x.TeacherDedication.Name,
                    x.TeacherDedicationId,
                    Condition = "Reg. " + x.User.WorkerLaborInformation.WorkerLaborCondition.WorkerLaborRegime.Name + " - " + x.User.WorkerLaborInformation.WorkerLaborCondition.Name,
                    x.User.WorkerLaborInformation.WorkerLaborConditionId,
                    Category = "Reg. " + x.User.WorkerLaborInformation.WorkerLaborCategory.WorkerLaborRegime.Name + " - " + x.User.WorkerLaborInformation.WorkerLaborCategory.Name,
                    x.User.WorkerLaborInformation.WorkerLaborCategoryId
                })
                .GroupBy(x => new { x.AcademicDepartment, x.AcademicDepartmentId, x.Dedication, x.TeacherDedicationId, x.Condition, x.WorkerLaborConditionId, x.Category, x.WorkerLaborCategoryId })
                .Select(x => new TeacherInformationViewModel
                {
                    AcademicDepartment = x.Key.AcademicDepartment,
                    Dedication = x.Key.Dedication,
                    Condition = x.Key.Condition,
                    Category = x.Key.Category,
                    Total = x.Count(),
                })
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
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

        public IActionResult GetAllTeacherByDedicationAsView()
        {
            ReportUrl = InformationSystems.Escalafon.CANTIDAD_TOTAL_DE_DOCENTES_POR_DEDICACION;

            var model = new QuantityOfAllTeachersByAcademicDegree();

            return View("Report/Escalafon/ReportViews/CantidadTotalDeDocentesPorDedicacion", model);
        }

        public async Task<IActionResult> GetAllTeacherByDedicationAsData(Guid? academicDepartmentId = null, Guid? regimeId = null)
        {
            var teachers = _context.Teachers.AsNoTracking();
            var query = _context.TeacherDedication.AsNoTracking();

            if (academicDepartmentId != null)
                teachers = teachers.Where(x => x.AcademicDepartmentId == academicDepartmentId);

            if (regimeId != null)
            {
                teachers = teachers.Where(x => x.TeacherDedication.WorkerLaborRegimeId == regimeId);
                query = query.Where(x => x.WorkerLaborRegimeId == regimeId);
            }


            var data = await query
                .Where(x => x.Status == ConstantHelpers.STATES.ACTIVE)
                .Select(x => new
                {
                    x.Name,
                    Count = teachers.Count(y => y.TeacherDedicationId == x.Id)
                }).ToListAsync();

            var result = new
            {
                categories = data.Select(x => x.Name).ToList(),
                data = data.Select(x => x.Count).ToList()
            };

            return Ok(result);
        }

        public IActionResult GetAllTeacherByInstitutionTopAsView()
        {
            ReportUrl = InformationSystems.Escalafon.CANTIDAD_TOTAL_DE_DOCENTES_CON_ESTUDIOS_EN_INSTITUCIONES_TOP1000;

            var model = new TeacherByInstitutionTop();

            return View("Report/Escalafon/ReportViews/DocentesPorEducacionEnInstitucionesTop", model);
        }

        public async Task<IActionResult> GetAllTeacherByInstitutionTopAsData(Guid? academicDepartmentId = null)
        {
            var teacherQuery = _context.Teachers.AsNoTracking();

            if (academicDepartmentId != null)
                teacherQuery = teacherQuery.Where(x => x.AcademicDepartmentId == academicDepartmentId);

            //Docentes
            var teachers = await teacherQuery
                .Select(x => new
                {
                    x.UserId,
                    x.AcademicDepartmentId,
                    x.User.UserName
                })
                .ToListAsync();

            //Departamentos Academicos
            var academicDepartments = await _context.AcademicDepartments
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.FacultyId
                })
                .ToListAsync();

            //Docentes con maestria en UniversidadesToP
            var teacherWithMasterDegree = await _context.WorkerMasterDegrees
                .Where(x => x.Institution.IsTop1000)
                .Select(x => x.UserId)
                .Distinct()
                .ToListAsync();

            //Docentes con bachiller en UniversidadesToP
            var teacherWithBachelorDegree = await _context.WorkerBachelorDegrees
                .Where(x => x.Institution.IsTop1000)
                .Select(x => x.UserId)
                .Distinct()
                .ToListAsync();

            //Docentes con Titulo profesional en UniversidadesToP
            var teacherWithProfesionalTittleDegree = await _context.WorkerProfessionalTitles
                .Where(x => x.Institution.IsTop1000)
                .Select(x => x.UserId)
                .Distinct()
                .ToListAsync();


            var data = academicDepartments
                .Select(x => new
                {
                    x.Name,
                    TeacherWithInstitutionTop = teachers.Where(y => y.AcademicDepartmentId == x.Id && (teacherWithMasterDegree.Contains(y.UserId) || teacherWithBachelorDegree.Contains(y.UserId) || teacherWithProfesionalTittleDegree.Contains(y.UserId))).Count(),
                    TotalTeacher = teachers.Where(y => y.AcademicDepartmentId == x.Id).Count(),
                    Count = teachers.Where(y => y.AcademicDepartmentId == x.Id).Count() == 0 ? 0 : ((teachers.Where(y => y.AcademicDepartmentId == x.Id && (teacherWithMasterDegree.Contains(y.UserId) || teacherWithBachelorDegree.Contains(y.UserId) || teacherWithProfesionalTittleDegree.Contains(y.UserId))).Count() * 100.0) / (teachers.Where(y => y.AcademicDepartmentId == x.Id).Count() * 1.0))
                })
                .ToList();

            var result = new
            {
                categories = data.Select(x => x.Name).ToList(),
                data = data.Select(x => x.Count).ToList()
            };

            return Ok(result);
        }
    }
}
