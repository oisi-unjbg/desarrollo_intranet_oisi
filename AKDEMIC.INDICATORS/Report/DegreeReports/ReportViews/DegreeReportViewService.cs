using AKDEMIC.ENTITIES.Models;
using AKDEMIC.INDICATORS.Helpers;
using AKDEMIC.INDICATORS.Report.DegreeReports.ReportModels;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static AKDEMIC.INDICATORS.Helpers.ConstantHelpers;

namespace AKDEMIC.INDICATORS.Report.DegreeReports.ReportViews
{
    public class DegreeReportViewService : CommonReportsService, IDegreeReportViewService
    {
        private readonly AkdemicContext _context;

        public DegreeReportViewService(AkdemicContext context)
        {
            _context = context;

            SystemUrl = InformationSystems.Degree.URL;
            SystemName = InformationSystems.Degree.NAME;
        }

        async Task<IActionResult> IDegreeReportViewService.GetFacultiesAsData(string q)
        {
            var query = _context.Faculties.AsQueryable();
            if (!string.IsNullOrEmpty(q))
                query = query.Where(x => x.Name.Contains(q));
            var result = await query.Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).ToListAsync();
            return Ok(new { items = result });
        }

        async Task<IActionResult> IDegreeReportViewService.GetCareersByFacultyAsData(Guid faculyId)
        {
            var result = await _context.Careers
                .Where(x => x.FacultyId == faculyId)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();
            return Ok(result);
        }

        async Task<IActionResult> IDegreeReportViewService.GetAcademicProgramsAsData(Guid careerId)
        {
            var result = await _context.AcademicPrograms.Where(x => x.CareerId == careerId).Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).ToListAsync();
            return Ok(result);
        }

        async Task<IActionResult> IDegreeReportViewService.GetTotalNumberOfBachelorsAsView()
        {
            // Url del Reporte
            ReportUrl = InformationSystems.Degree.CANTIDAD_TOTAL_DE_BACHILLERES;

            // Select de Carreras
            var faculties = await _context.Faculties.Select(x => new SelectListItem { Value = $"{x.Id}", Text = x.Name }).ToListAsync();
            faculties.Insert(0, new SelectListItem { Value = $"{Guid.Empty}", Text = "Todas" });

            var careers = await _context.Careers.Select(x => new SelectListItem { Value = $"{x.Id}", Text = x.Name }).ToListAsync();
            careers.Insert(0, new SelectListItem { Value = $"{Guid.Empty}", Text = "Todos" });

            var programs = await _context.AcademicPrograms.Select(x => new SelectListItem { Value = $"{x.Id}", Text = x.Name }).ToListAsync();
            programs.Insert(0, new SelectListItem { Value = $"{Guid.Empty}", Text = "Todos" });

            var model = new TotalNumberOfBachelorsViewModel
            {
                FacultiesSelectList = new SelectList(faculties, "Value", "Text"),
                CareerSelectList = new SelectList(careers, "Value", "Text"),
                ProgramSelectList = new SelectList(programs, "Value", "Text")
            };

            return View("Report/Degree/ReportViews/CantidadTotalDeBachilleres", model);
        }

        async Task<IActionResult> IDegreeReportViewService.GetBachelorsAsData(TotalNumberOfBachelorsDataViewModel model)
        {
            var query = _context.AcademicPrograms.AsNoTracking();

            if (model.LstPrograms.Count > 0) query = query.Where(x => model.LstPrograms.Any(y => y == x.Id));


            var studensBachelors = await _context.AcademicPrograms
                .Select(x => new
                {
                    Program = x.Name,
                    BachelorCount = x.Students.Count(y => y.Status == ConstantHelpers.Student.States.BACHELOR)
                }).ToListAsync();

            //var studensBachelors = await _context.Students.Include(x => x.Career).Include(x => x.AcademicProgram)
            //            .Where(x => model.LstPrograms.Contains(x.AcademicProgramId.Value) && x.Status == ConstantHelpers.Student.States.BACHELOR)
            //            .GroupBy(x => new { x.AcademicProgram })
            //            .Select(x => new
            //            {
            //                Program = x.Key.AcademicProgram.Name,
            //                BachelorCount = x.Count()
            //            }).ToListAsync();

            return Ok(studensBachelors);
        }

        async Task<IActionResult> IDegreeReportViewService.GetBachelorsByCareerAsData(Guid cid)
        {
            var studensBachelors = await _context.Students.Include(x => x.Career)
                   .Where(x => x.CareerId == cid && x.Status == ConstantHelpers.Student.States.BACHELOR)
                   .GroupBy(x => new { x.Career.Name })
                   .Select(x => new
                   {
                       Career = x.Key.Name,
                       BachelorCount = x.Count()
                   }).ToListAsync();

            return Ok(studensBachelors);
        }

        /***REPORTE 2***/
        async Task<IActionResult> IDegreeReportViewService.GetTotalAmountOfDegreesAccordingToProcedureModeAsView()
        {
            ReportUrl = InformationSystems.Degree.CANTIDAD_TOTAL_DE_TITULADOS_SEGUN_MODALIDAD_DE_TRAMITE;
            var model = new AmountOfDegreesAccordingToProcedureModeViewModel();

            var careers = await _context.Careers.Select(x => new SelectListItem { Value = $"{x.Id}", Text = x.Name }).ToListAsync();

            model.CareerSelectList = new SelectList(careers, "Value", "Text");

            return View("Report/Degree/ReportViews/CantidadTotalDeBachilleresPorModalidad", model);
        }

        public async Task<IActionResult> GetTotalAmountOfDegreesAccordingToProcedureModeAsData(bool userIsInRoleSuperadmin, Guid? careerId = null)
        {
            var query = _context.RegistryPatterns
                .Where(x => x.ObtainingDegreeModality != null && x.Student.Status == ConstantHelpers.Student.States.QUALIFIED)
                .AsQueryable();

            if (careerId != null)
                query = query.Where(x => x.Student.CareerId == careerId);


            var data = await query
                .GroupBy(x => new { x.ObtainingDegreeModality })
                .Select(x => new
                {
                    DegreeModality = x.Key.ObtainingDegreeModality,
                    TitleCount = x.Count()
                })
                .ToListAsync();

            var result = new
            {
                categories = data.Select(x => x.DegreeModality).ToList(),
                data = data.Select(x => x.TitleCount).ToList()
            };

            return Ok(result);
        }
        private async Task<string> GetConfigurationValue(string key)
        {
            var configuration = await _context.Configurations.FirstOrDefaultAsync(x => x.Key == key);

            if (configuration == null)
            {
                var value = CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DEFAULT_VALUES.ContainsKey(key) ? CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DEFAULT_VALUES[key]
                    : CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.DEFAULT_VALUES.ContainsKey(key) ? CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.DEFAULT_VALUES[key]
                    : CORE.Helpers.ConstantHelpers.Configuration.DegreeManagement.DEFAULT_VALUES.ContainsKey(key) ? CORE.Helpers.ConstantHelpers.Configuration.DegreeManagement.DEFAULT_VALUES[key]
                    : CORE.Helpers.ConstantHelpers.Configuration.General.DEFAULT_VALUES[key];

                configuration = new Configuration
                {
                    Key = key,
                    Value = value
                };

                await _context.Configurations.AddAsync(configuration);
                await _context.SaveChangesAsync();
            }

            return configuration.Value;
        }

        public IActionResult GetGraduatedReport()
        {
            ReportUrl = InformationSystems.Degree.CANTIDAD_TOTAL_DE_EGRESADOS;
            var model = new TotalNumberOfGraduatedViewModel();

            return View("Report/Degree/ReportViews/CantidadTotalDeEgresadosPorEscuela", model);
        }

        public async Task<IActionResult> GetGraduatedReportChart(List<Guid> careers)
        {
            var query = _context.Students
                .Where(x => x.Status == ConstantHelpers.Student.States.GRADUATED ||
                            x.Status == ConstantHelpers.Student.States.BACHELOR ||
                            x.Status == ConstantHelpers.Student.States.QUALIFIED)
                .AsQueryable();

            //Si escogen todas las carreras, esperamos un guid.empty unico en la lista
            int careersCount = careers.Count();

            if (!careers.Contains(Guid.Empty) && careersCount > 0)
            {
                query = query.Where(x => careers.Any(y => y == x.CareerId));
            }

            var students = await query
                .Select(x => new 
                {
                    x.Id,
                    x.CareerId
                })
                .ToListAsync();

            var careersDb = await _context.Careers
                .Select(x => new
                {
                    x.Id,
                    x.Name
                }).ToListAsync();

            var data = careersDb
                .Select(x => new
                {
                    Career = x.Name,
                    Students = students.Where(y => y.CareerId == x.Id).Count()
                }).ToList();

            var result = new
            {
                categories = data.Select(x => x.Career).ToList(),
                data = data.Select(x => x.Students).ToList()
            };

            return Ok(result);
        }
    }
}
