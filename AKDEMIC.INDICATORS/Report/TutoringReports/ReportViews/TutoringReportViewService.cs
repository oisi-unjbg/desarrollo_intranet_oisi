using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.INDICATORS.Report.TutoringReports.ReportModels;
using AKDEMIC.INDICATORS.ViewModels.JsonViewModels;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using static AKDEMIC.INDICATORS.Helpers.ConstantHelpers;

namespace AKDEMIC.INDICATORS.Report.TutoringReports.ReportViews
{
    public class TutoringReportViewService : CommonReportsService, ITutoringReportViewService
    {
        private readonly AkdemicContext _context;
        private readonly IDataTablesService _dataTablesService;

        public TutoringReportViewService(AkdemicContext context, IDataTablesService dataTablesService)
        {
            _context = context;
            _dataTablesService = dataTablesService;

            SystemUrl = InformationSystems.Tutoring.URL;
            SystemName = InformationSystems.Tutoring.NAME;
        }

        public async Task<IActionResult> GetAllTutoringsAsData(Guid? termId = null)
        {
            var query = _context.TutorTutoringStudents.AsNoTracking();

            if (termId != null)
                query = query.Where(x => x.TutoringStudent.TermId == termId);

            var data = await _context.Careers
                .Select(x => new
                {
                    x.Name,
                    Count = x.Tutors.Count(y => query.Any(z => z.TutorId == y.UserId))
                }).ToListAsync();

            var result = new
            {
                categories = data.Select(x => x.Name).ToList(),
                data = data.Select(x => x.Count).ToList()
            };

            return Ok(result);
        }

        public IActionResult GetAllTutoringsAsView()
        {
            ReportUrl = InformationSystems.Tutoring.CANTIDAD_TOTAL_DE_TUTORADOS_POR_ESCUELA;

            var model = new AllTutorings();

            return View("Report/Tutoring/ReportViews/CantidadTotalDeTutoradosPorEscuela", model);
        }

        public async Task<IActionResult> GetAllTutoringsMadeByTutorByFacultyIdAsData(int tutoringSessionType ,Guid? careerId = null, Guid? termId = null)
        {
            var query = _context.TutoringSessions
                .Where(x => x.IsDictated)
                .AsQueryable();

            if (careerId != null)
                query = query.Where(x => x.Tutor.CareerId == careerId);

            if (termId != null)
                query = query.Where(x => x.TermId == termId);

            var tutoringData = new List<TutoringTypeViewModel>();

            if (tutoringSessionType == 1) //Individual
            {
                tutoringData = await query
                    .Where(x => x.TutoringSessionStudents.Count() == 1)
                    .Select(x => new TutoringTypeViewModel
                    {
                        CareerId = x.Tutor.CareerId
                    })
                    .ToListAsync();

            }
            else if (tutoringSessionType == 2) //Grupal
            {
                tutoringData = await query
                    .Where(x => x.TutoringSessionStudents.Count() > 1)
                    .Select(x => new TutoringTypeViewModel
                    {
                        CareerId = x.Tutor.CareerId
                    })
                    .ToListAsync();
            }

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
                    Count = tutoringData.Where(y => y.CareerId== x.Id).Count()
                }).ToList();


            var result = new
            {
                categories = data.Select(x => x.Name).ToList(),
                data = data.Select(x => x.Count).ToList()
            };

            return Ok(result);
        }

        public async Task<IActionResult> GetAllTutoringsMadeByTutorByFacultyIdAsDataTable(Guid? careerId = null)
        {
            //datatable
            var sentParameters = _dataTablesService.GetSentParameters();

            var query = _context.Tutors.AsQueryable();

            if (careerId != null)
                query = query.Where(x => x.CareerId == careerId);

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .Select(x => new
                {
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

        public async Task<IActionResult> GetAllTutoringsMadeByTutorByFacultyIdAsView()
        {
            ReportUrl = InformationSystems.Tutoring.CANTIDAD_TOTAL_DE_TUTORIAS_EFECTUADAS_POR_DOCENTES_TUTORES_POR_ESCUELA_PROFESIONAL;

            var faculties = await _context.Faculties.Select(x => new SelectListItem { Value = $"{x.Id}", Text = x.Name }).ToListAsync();

            var model = new AllTutoringsMadeByTutor
            {
                Faculties = new SelectList(faculties, "Value", "Text")
            };

            return View("Report/Tutoring/ReportViews/CantidadTotalDeTutoriasEfectuadasPorDocentesTutoresPorEscuelaProfesional", model);
        }

        public async Task<IActionResult> GetAllTutorsAsData(Guid? termId = null)
        {
            var query = _context.TutoringSessions.AsQueryable();

            if (termId != null)
                query = query.Where(x => x.TermId == termId);

            var tutors = await query
                .Select(x => new 
                { 
                    x.TutorId,
                    x.Tutor.CareerId
                })
                .Distinct()
                .ToListAsync();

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
                    Count = tutors.Where(y => y.CareerId == x.Id).Count()
                }).ToList();

            var result = new
            {
                categories = data.Select(x => x.Name).ToList(),
                data = data.Select(x => x.Count).ToList()
            };


            return Ok(result);
        }

        public IActionResult GetAllTutorsAsView()
        {
            ReportUrl = InformationSystems.Tutoring.CANTIDAD_TOTAL_DE_TUTORES_POR_ESCUELA;
            var model = new AllTutors();
            return View("Report/Tutoring/ReportViews/CantidadTotalDeTutoresPorEscuela", model);
        }
    }
}