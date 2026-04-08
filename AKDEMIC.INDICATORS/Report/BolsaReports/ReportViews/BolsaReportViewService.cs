//using AKDEMIC.INDICATORS.Report.BolsaReports.ReportModels;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.INDICATORS.Report.BolsaReports.ReportModels;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static AKDEMIC.INDICATORS.Helpers.ConstantHelpers;

namespace AKDEMIC.INDICATORS.Report.BolsaReports.ReportViews
{
    public class BolsaReportViewService : CommonReportsService, IBolsaReportViewService
    {
        private readonly AkdemicContext _context;
        private readonly IDataTablesService _dataTablesService;

        public BolsaReportViewService(AkdemicContext context , IDataTablesService dataTablesService)
        {
            _context = context;
            _dataTablesService = dataTablesService;
            SystemUrl = InformationSystems.Bolsa.URL;
            SystemName = InformationSystems.Bolsa.NAME;
        }

        public IActionResult GetJobsOffersForCompaniesAsView()
        {
            // Url del Reporte
            ReportUrl = InformationSystems.Bolsa.CANTIDAD_TOTAL_DE_OFERTAS_POR_EMPRESA;

            var model = new JobsForCompaniesViewModel();

            return View("Report/Bolsa/ReportViews/CantidadTotalOfertasEmpresa", model);
        }

        public async Task<IActionResult> GetJobsOffersForCompaniesAsData(string startSearchDate = null, string endSearchDate = null)
        {
            var query = _context.JobOffers.AsQueryable();

            if (!string.IsNullOrEmpty(startSearchDate))
            {
                var StartDate = ConvertHelpers.DatepickerToUtcDateTime(startSearchDate);
                query = query.Where(x => x.StartDate >= StartDate);
            }

            if (!string.IsNullOrEmpty(endSearchDate))
            {
                var EndDate = ConvertHelpers.DatepickerToUtcDateTime(endSearchDate);
                query = query.Where(x => x.EndDate <= EndDate);
            }


            var companies = await _context.Companies
                .Select(x => new
                {
                    Name = x.Description,
                    Count = query.Where(y => y.CompanyId == x.Id).Count()
                }).ToListAsync();

            var result = new
            {
                categories = companies.Select(x => x.Name).ToList(),
                data = companies.Select(x => x.Count).ToList()
            };

            return Ok(result);
        }

        public IActionResult GetWorkingBachelorsAsView()
        {
            // Url del Reporte
            ReportUrl = InformationSystems.Bolsa.CANTIDAD_TOTAL_DE_ALUMNOS_Y_EGRESADOS_LABORANDO;

            var model = new JobsForCompaniesViewModel();

            return View("Report/Bolsa/ReportViews/BachilleresTrabajando", model);
        }

        //x2
        public async Task<IActionResult> GetWorkingBachelorsAsData(string startSearchDate = null, string endSearchDate = null)
        {
            //Todas las experiencias de trabajo de los estudiantes
            var query = _context.StudentExperiences
                .Where(x => x.CurrentWork)
                .AsQueryable();

            if (!string.IsNullOrEmpty(startSearchDate))
            {
                var StartDate = ConvertHelpers.DatepickerToUtcDateTime(startSearchDate);
                query = query.Where(x => x.StartDate >= StartDate);
            }

            if (!string.IsNullOrEmpty(endSearchDate))
            {
                var EndDate = ConvertHelpers.DatepickerToUtcDateTime(endSearchDate);
                query = query.Where(x => x.EndDate <= EndDate);
            }

            var bachellorWorking = await query.Where(x => x.Student.Status == ConstantHelpers.Student.States.BACHELOR).Select(x => x.StudentId).Distinct().CountAsync();
            var notBachellorWorking = await query.Select(x => x.StudentId).Distinct().CountAsync();

            var result = new
            {
                categories = new List<string>() { "Bachiller" , "No Bachiller"},
                data = new List<int>() { bachellorWorking , notBachellorWorking }
            };

            return Ok(result);
        }
      

        public IActionResult GetStudentsGraduatedInLessThan5YearsAsView()
        {
            // Url del Reporte
            ReportUrl = InformationSystems.Bolsa.CANTIDAD_TOTAL_DE_ALUMNOS_EGRESADOS_EN_CINCO_ANIOS_O_MENOS;

            var model = new JobsForCompaniesViewModel();
            return View("Report/Bolsa/ReportViews/CantidadDeGraduadosEn5AniosOMenos", model);
        }

        public async Task<IActionResult> GetStudentsGraduatedInLessThan5YearsAsData(Guid? termId = null)
        {
            var query = _context.AcademicSummaries
                .Where(x => x.StudentStatus == ConstantHelpers.Student.States.GRADUATED)
                .AsQueryable();

            if (termId != null)
                query = query.Where(x => x.TermId == termId);

            var lessThan = await query.Where(x => x.StudentAcademicYear <= 10).CountAsync();
            var moreThat = await query.Where(x => x.StudentAcademicYear > 10).CountAsync();

            var result = new
            {
                categories = new string[2] { "Menos o Igual a 5 años", "Mayor a 5 años" },
                data = new int[2] { lessThan  , moreThat}
            };

            return Ok(result);
        }

        /***/
        public async Task<IActionResult> GetJobOfferByCareersAsView()
        {
            // Url del Reporte
            ReportUrl = InformationSystems.Bolsa.CANTIDAD_TOTAL_DE_OFERTAS_LABORALES_POR_ESCUELAS;

            var model = new JobsForCompaniesViewModel();
            var faculties = await _context.Faculties.Select(x => new SelectListItem { Value = $"{x.Id}", Text = x.Name }).ToListAsync();
            faculties.Insert(0, new SelectListItem { Value = $"{Guid.Empty}", Text = "Todas" });
            model.FacultyId = new SelectList(faculties, "Value", "Text");
            return View("Report/Bolsa/ReportViews/CantidadDeOfertasLaboralesPorFacultades", model);
        }

        public async Task<IActionResult> GetJobOfferByCareersAsData(Guid? careerId = null, string startSearchDate = null, string endSearchDate = null)
        {
            var query = _context.JobOfferCareers.AsQueryable();

            if (careerId != null)
                query = query.Where(x => x.CareerId == careerId);

            var group = await query
                .GroupBy(x => new { x.CareerId })
                .Select(x => new
                {
                    x.Key.CareerId,
                    Count = x.Count()
                }).ToListAsync();

            var careers = await _context.Careers
                .Select(x => new
                {
                    x.Name,
                    x.Id
                }).ToListAsync();

            var data = careers
                .Select(x => new
                {
                    x.Name,
                    Count = group.Where(y => y.CareerId == x.Id).Select(y => y.Count).FirstOrDefault()
                }).ToList();

            var result = new
            {
                categories = data.Select(x => x.Name).ToList(),
                data = data.Select(x => x.Count).ToList()
            };

            return Ok(result);
        }

        public IActionResult GetBachelorAndQualifiedBySuneduAsView()
        {
            // Url del Reporte
            ReportUrl = InformationSystems.Bolsa.CANTIDAD_TOTAL_DE_BACHILLERES_Y_TITULADOS_SUNEDU;

            var model = new JobsForCompaniesViewModel();

            return View("Report/Bolsa/ReportViews/CantidadDeBachillerYTituladosSunedu", model);
        }

        public async Task<IActionResult> GetBachelorAndQualifiedBySuneduAsData(Guid? careerId = null, string startSearchDate = null, string endSearchDate = null)
        {
            var query = _context.Students
                            .AsQueryable();

            if (careerId != null)
                query = query.Where(x => x.CareerId == careerId);

            if (!string.IsNullOrEmpty(startSearchDate))
            {
                var startDate = ConvertHelpers.DatepickerToUtcDateTime(startSearchDate);
                query = query.Where(x => x.RegisterDate >= startDate);
            }

            if (!string.IsNullOrEmpty(endSearchDate))
            {
                var endDate = ConvertHelpers.DatepickerToUtcDateTime(endSearchDate);
                query = query.Where(x => x.RegisterDate <= endDate);
            }

            var cantidadBachiller = await query.Where(x => x.Status == ConstantHelpers.Student.States.BACHELOR).CountAsync();
            var cantidadTitulados = await query.Where(x => x.Status == ConstantHelpers.Student.States.QUALIFIED).CountAsync();

            var result = new
            {
                categories = new string[2] { "Bachiller", "Titulados" },
                data = new int[2] { cantidadBachiller, cantidadTitulados }
            };

            return Ok(result);
        }

        public async Task<IActionResult> GetStudentsGraduatedAndQualifiedAsView()
        {
            // Url del Reporte
            ReportUrl = InformationSystems.Bolsa.CANTIDAD_TOTAL_DE_ESTUDIANTES_EGRESADOS_Y_TITULADOS;

            var model = new JobsForCompaniesViewModel();
            // Select de Carreras
            var faculties = await _context.Faculties.Select(x => new SelectListItem { Value = $"{x.Id}", Text = x.Name }).ToListAsync();
            faculties.Insert(0, new SelectListItem { Value = $"{Guid.Empty}", Text = "Todas" });
            model.FacultyId = new SelectList(faculties, "Value", "Text");


            return View("Report/Bolsa/ReportViews/CantidadEstudiantesEgresadosYTitulados", model);
        }

        public async Task<IActionResult> GetStudentsGraduatedAndQualifiedAsData(int studentState = 0, Guid? careerId = null, string startSearchDate = null, string endSearchDate = null)
        {
            var query = _context.Students
                .AsQueryable();

            if (studentState != 0)
                query = query.Where(x => x.Status == studentState);

            if (careerId != null)
                query = query.Where(x => x.CareerId == careerId);

            if (!string.IsNullOrEmpty(startSearchDate))
            {
                var startDate = ConvertHelpers.DatepickerToUtcDateTime(startSearchDate);
                query = query.Where(x => x.RegisterDate >= startDate);
            }

            if (!string.IsNullOrEmpty(endSearchDate))
            {
                var endDate = ConvertHelpers.DatepickerToUtcDateTime(endSearchDate);
                query = query.Where(x => x.RegisterDate <= endDate);
            }

            var cantidadGraduados = await query.Where(x => x.Status == ConstantHelpers.Student.States.GRADUATED).CountAsync();
            var cantidadEgresados = await query.Where(x => x.Status == ConstantHelpers.Student.States.BACHELOR).CountAsync();
            var cantidadTitulados = await query.Where(x => x.Status == ConstantHelpers.Student.States.QUALIFIED).CountAsync();

            var result = new
            {
                categories = new string[3] { "Egresados", "Bachiller", "Titulados" },
                data = new int[3] { cantidadGraduados, cantidadEgresados, cantidadTitulados }
            };

            return Ok(result);
        }

        public async Task<IActionResult> GetStudentsGraduatedAndQualifiedDatatable(int studentState = 0, Guid? careerId = null, string startSearchDate = null, string endSearchDate = null)
        {
            //datatable

            var sentParameters = _dataTablesService.GetSentParameters();

            var query = _context.Students
                .Where(x => x.Status == ConstantHelpers.Student.States.GRADUATED ||
                            x.Status == ConstantHelpers.Student.States.BACHELOR ||
                            x.Status == ConstantHelpers.Student.States.QUALIFIED )
                .AsQueryable();

            if (studentState != 0)
                query = query.Where(x => x.Status == studentState);

            if (careerId != null)
                query = query.Where(x => x.CareerId == careerId);

            if (!string.IsNullOrEmpty(startSearchDate))
            {
                var startDate = ConvertHelpers.DatepickerToUtcDateTime(startSearchDate);
                query = query.Where(x => x.RegisterDate >= startDate);
            }

            if (!string.IsNullOrEmpty(endSearchDate))
            {
                var endDate = ConvertHelpers.DatepickerToUtcDateTime(endSearchDate);
                query = query.Where(x => x.RegisterDate <= endDate);
            }

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .Select(x => new
                {
                    name = x.User.Name,
                    paternalSurname = x.User.PaternalSurname,
                    maternalSurname = x.User.MaternalSurname,
                    career = x.Career.Name,
                    status = x.StatusString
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
    }
}
