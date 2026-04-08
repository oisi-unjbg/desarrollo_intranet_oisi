using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.INDICATORS.Report.MatriculaReports.ReportModels;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using static AKDEMIC.INDICATORS.Helpers.ConstantHelpers;

namespace AKDEMIC.INDICATORS.Report.MatriculaReports.ReportViews
{
    public class MatriculaReportViewService : CommonReportsService, IMatriculaReportViewService
    {
        private readonly AkdemicContext _context;

        public MatriculaReportViewService(AkdemicContext context)
        {
            _context = context;

            SystemUrl = InformationSystems.Matricula.URL;
            SystemName = InformationSystems.Matricula.NAME;
        }
        #region Private

        private IQueryable<Postulant> GetPostulantByAdmissionStateQuery(byte? admissionState = null, Guid? termId = null, Guid? careerId = null, Guid? admissionTypeId = null , Guid? academicProgramId = null)
        {
            var postulants = _context.Postulants
                .AsQueryable();

            if (admissionState != null)
                postulants = postulants.Where(x => x.AdmissionState == admissionState);

            if (termId != null)
                postulants = postulants.Where(x => x.ApplicationTerm.TermId == termId);

            if (admissionTypeId != null)
                postulants = postulants.Where(x => x.AdmissionTypeId == admissionTypeId);

            if (careerId != null)
                postulants = postulants.Where(x => x.CareerId == careerId);

            if (academicProgramId != null)
                postulants = postulants.Where(x => x.AcademicProgramId == academicProgramId);

            return postulants;
        }

        private async Task<object> GetAdmissionReportByState(byte? admissionState = null, Guid? termId = null, Guid? careerId = null, Guid? admissionTypeId = null , Guid? academicProgramId = null)
        {
            var postulants = GetPostulantByAdmissionStateQuery(admissionState, termId, careerId, admissionTypeId,academicProgramId);

            var careers = await _context.Careers
                .Select(x => new
                {
                    Career = x.Name,
                    Accepted = postulants.Where(y => y.CareerId == x.Id).Count()
                }).ToListAsync();

            var result = new
            {
                categories = careers.Select(x => x.Career).ToList(),
                data = careers.Select(x => x.Accepted).ToList()
            };
            return result;
        }
        #endregion

        async Task<IActionResult> IMatriculaReportViewService.GetTotalNumberOfStudentsEnrolledByCareerPerAcademicPeriodAsView()
        {
            ReportUrl = InformationSystems.Matricula.CANTIDAD_TOTAL_DE_ALUMNOS_MATRICULDOS_POR_ESCUELA_POR_PERIODO_ACADEMICO;
            var model = new TotalNumberOfStudentsEnrolledByFacultyPerAcademicPeriodReportViewModel();

            var termId = await _context.Terms.Where(x => x.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE).Select(x => x.Id).FirstOrDefaultAsync();

            var terms = await _context.Terms
                                    .Select(x => new SelectListItem { Value = $"{x.Id}", Text = x.Name, Selected = (x.Id == termId) }).ToListAsync();

            model.Terms = new SelectList(terms, "Value", "Text");

            return View("Report/Matricula/ReportViews/CantidadTotalAlumnosMatriculadosEscuelasPeriodoAcademico", model);
        }
        async Task<IActionResult> IMatriculaReportViewService.GetTotalNumberOfStudentsEnrolledByCareerPerAcademicPeriodAsData(Guid termId)
        {
            var total = await  _context.Students
                        .Where(s => s.StudentSections.Any(ss => ss.Section.CourseTerm.TermId == termId))
                        .GroupBy(x => x.Career.Name)
                        .Select(x => new
                        {
                            Name = x.Key,
                            y = x.Count()
                        }).ToListAsync();

            return Ok(total);
        }

        public IActionResult GetTotalNumberOfEntrantsOfTheAdmissionExamByCareerAsView()
        {
            ReportUrl = InformationSystems.Matricula.CANTIDAD_TOTAL_DE_INGRESANTES_DEL_EXAMEN_DE_ADMISION_POR_ESCUELA;
            var model = new TotalNumberOfStudentsEnrolledByFacultyPerAcademicPeriodReportViewModel();
            return View("Report/Matricula/ReportViews/CantidadTotalIngresantesExamenAdmisiónFacultad", model);
        }

        public async Task<IActionResult> GetTotalNumberOfEntrantsOfTheAdmissionExamByCareerAsData(Guid ? termId = null, Guid? careerId = null, Guid? admissionTypeId = null, Guid? academicProgramId = null)
        {
            byte admissionState = ConstantHelpers.POSTULANTS.ApplicationStatus.ADMITTED;

            var result = await GetAdmissionReportByState(admissionState,termId,careerId,admissionTypeId,academicProgramId);

            return Ok(result);
        }

        //public IActionResult GetTotalNumberOfPostulantsOfTheAdmissionExamByCareerAsView()
        //{
        //    ReportUrl = InformationSystems.Matricula.CANTIDAD_TOTAL_DE_POSTULANTES_INSCRITOS_PARA_EL_EXAMEN_DE_ADMISION;
        //    var model = new TotalNumberOfStudentsEnrolledByFacultyPerAcademicPeriodReportViewModel();
        //    return View("Report/Matricula/ReportViews/CantidadTotalPostulantesExamenAdmisiónFacultad", model);
        //}

        //public async Task<IActionResult> GetTotalNumberOfPostulantsOfTheAdmissionExamByCareerAsData(Guid? termId = null, Guid? careerId = null, Guid? admissionTypeId = null, Guid? academicProgramId = null)
        //{
        //    var result = await GetAdmissionReportByState(null, termId, careerId, admissionTypeId,academicProgramId);

        //    return Ok(result);
        //}

        public IActionResult GetStudentsEnrolledByTermAsView()
        {
            ReportUrl = InformationSystems.Matricula.CANTIDAD_TOTAL_DE_ALUMNOS_MATRICULDOS_POR_CICLO;
            var model = new TotalNumberOfStudentsEnrolledByFacultyPerAcademicPeriodReportViewModel();
            return View("Report/Matricula/ReportViews/CantidadTotalDeAlumnosPorCiclo", model);
        }

        public async Task<IActionResult> GetStudentsEnrolledByTermAsData(Guid? termId = null, Guid? careerId = null , Guid? academicProgramId = null)
        {
            var query = _context.StudentSections.AsQueryable();

            if (termId != null)
                query = query.Where(x => x.Section.CourseTerm.TermId == termId);

            if (careerId != null)
                query = query.Where(x => x.Student.CareerId == careerId);

            if (academicProgramId != null)
                query = query.Where(x => x.Student.AcademicProgramId == academicProgramId);

            var enrolledStudents = await query
                .Select(x => new
                {
                    x.Section.CourseTerm.TermId,
                    x.StudentId
                }).Distinct()
                .GroupBy(x => x.TermId)
                .Select(x => new 
                {
                    TermId = x.Key,
                    Count = x.Count()
                })
                .ToListAsync();

            var terms = await _context.Terms
                .Select(x => new
                {
                    x.Id,
                    x.Name
                }).ToListAsync();

            var data = terms
                .Select(x => new
                {
                    x.Name,
                    Count = enrolledStudents.Where(y => y.TermId == x.Id).Select(x => x.Count).FirstOrDefault()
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
