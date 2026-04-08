using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using AKDEMIC.CORE.Structs;
using AKDEMIC.INDICATORS.Helpers;
using AKDEMIC.INDICATORS.ViewModels.JsonViewModels;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Newtonsoft.Json;

namespace AKDEMIC.INDICATORS.Controllers
{
    [Authorize]
    public class JsonController : BaseController
    {
        private readonly ITermService _termService;
        private readonly ICountryService _countryService;
        private readonly IFacultyService _facultyService;
        private readonly ICareerService _careerService;
        private readonly ICurriculumService _curriculumService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private static readonly HttpClient _httpClient = new HttpClient();

        public JsonController(
            AkdemicContext context,
            ITermService termService,
            IFacultyService facultyService,
            ICountryService countryService,
            ICareerService careerService,
            ICurriculumService curriculumService,
            IAcademicYearCourseService academicYearCourseService
        ) : base(context)
        {
            _termService = termService;
            _countryService = countryService;
            _facultyService = facultyService;
            _careerService = careerService;
            _curriculumService = curriculumService;
            _academicYearCourseService = academicYearCourseService;
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        [HttpGet("niveles-estudio/get")]
        public IActionResult GetStudyLevels()
        {
            var result = ConstantHelpers.STUDIES_LEVEL
                .VALUES.Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                }).ToList();

            return Ok(result);
        }


        [HttpGet("periodos/v3/get")]
        public async Task<IActionResult> GetTermsV3()
        {
            IEnumerable<Select2Structs.Result> terms = await _termService.GetTermsSelect2ClientSide();
            var activeTerm = await _termService.GetActiveTerm();
            return Ok(new { items = terms, selected = activeTerm?.Id });
        }

        [HttpGet("facultades/v3/get")]
        public async Task<IActionResult> GetFacultiesV3(string q)
        {
            object result = await _facultyService.GetFacultiesSelect2ClientSide(false, User);
            return Ok(new { items = result });
        }

        [HttpGet("carreras/v4/get")]
        public async Task<IActionResult> GetCareersV4(string q, [FromQuery] Guid? fid)
        {
            object careers = await _careerService.GetCareerSelect2ClientSide(null, fid, false, null, User);
            return Json(new { items = careers });
        }

        [HttpGet("carreras/{id}/planestudio/get")]
        public async Task<IActionResult> GetCurriculumByCareer(Guid id)
        {
            object result = await _curriculumService.GetCareerCurriculumJson(id);
            return Ok(new { items = result });
        }

        [HttpGet("planes-estudio/{curriculumid}/niveles/get")]
        public async Task<IActionResult> GetCurriculumAcademicYears(Guid curriculumid)
        {
            object result = await _academicYearCourseService.GetCurriculumAcademicYearsJson(curriculumid);
            return Ok(new { items = result });
        }

        [HttpGet("planes-estudio/{curriculumid}/niveles/{academicyear}/get")]
        public async Task<IActionResult> GetAcademicYearCourses(Guid curriculumid, byte academicyear)
        {
            var result = await _academicYearCourseService.GetCoursesByCurriculum(curriculumid, academicyear);
            return Ok(new { items = result });
        }

        [HttpGet("countries/get")]
        public async Task<IActionResult> GetCountries()
        {
            var result = await _context.Countries
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();

            return Ok(result);
        }

        [HttpGet("estudiantes-colegios/get")]
        public async Task<IActionResult> GetOriginSchoolStudents()
        {
            var result = await _context.StudentInformations
                .Where(x => !string.IsNullOrEmpty(x.OriginSchool))
                .Select(x => new 
                {
                    id = x.OriginSchool.ToUpper().Trim(),
                    text = x.OriginSchool.ToUpper().Trim()
                })
                .Distinct()
                .OrderBy(x => x.text)
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("years/get")]
        public IActionResult GetCurrentYears()
        {
            var currentYear = DateTime.UtcNow.Year;
            var minyear = 2012;

            var result = new[] { new { id = currentYear, text = currentYear } }.ToList();

            for (int i = currentYear - 1; i > minyear; i--)
            {
                result.Add(new { id = i, text = i });
            }

            return Ok(result);
        }

        [HttpGet("estados-estudiantes-seleccionados/get")]
        public IActionResult GetStudentStatesSelected()
        {
            var result = new[] 
            {
                new { id = ConstantHelpers.Student.States.BACHELOR, text = ConstantHelpers.Student.States.VALUES[ConstantHelpers.Student.States.BACHELOR] },
                new { id = ConstantHelpers.Student.States.GRADUATED, text = ConstantHelpers.Student.States.VALUES[ConstantHelpers.Student.States.GRADUATED] },
                new { id = ConstantHelpers.Student.States.QUALIFIED, text = ConstantHelpers.Student.States.VALUES[ConstantHelpers.Student.States.QUALIFIED] }
            }.ToList();

            return Ok(result);
        }

        [HttpGet("regimenes-laborales/get")]
        public async Task<IActionResult> GetLaborRegimen()
        {
            var result = await _context.WorkerLaborRegimes
                .Where(x => x.Status == ConstantHelpers.STATES.ACTIVE)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();

            return Ok(result);
        }

        [HttpGet("sexousuarios/get")]
        public IActionResult GetSexUsers()
        {
            var result = CORE.Helpers.ConstantHelpers.SEX
                    .VALUES.Select(x => new
                    {
                        id = x.Key,
                        text = x.Value
                    }).ToList();


            return Ok(new { items = result });
        }

        [HttpGet("tipo-informes/get")]
        public IActionResult GetTermInformTypes()
        {
            var result = CORE.Helpers.ConstantHelpers.TERM_INFORM.TYPE.VALUES
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                }).ToList();

            return Ok(result);
        }

        [HttpGet("departamentos-academicos/get")]
        public async Task<IActionResult> GetAcademicDepartments()
        {
            var result = await _context.AcademicDepartments
                .Where(x => x.Status == ConstantHelpers.STATES.ACTIVE)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();

            return Ok(result);
        }

        [HttpGet("modalidadingreso/get")]
        public async Task<IActionResult> AdmissionType()
        {
            var result = await _context.AdmissionTypes
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();

            return Ok(new { items = result });
        }

        [HttpGet("periodos-academicos/get")]
        public async Task<IActionResult> GetEnrolledTerms()
        {
            var result = await _context.Terms
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Number)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();


            return Ok(new { items = result });
        }

        [HttpGet("periodos-admision/anios/get")]
        public async Task<IActionResult> GetApplicationTermYears()
        {
            var result = await _context.ApplicationTerms
                .OrderByDescending(x => x.StartDate)
                .Select(x => new
                {
                    id = x.Term.Year,
                    text = x.Term.Year
                }).ToListAsync();


            return Ok(new { items = result });
        }

        [HttpGet("periodoadmision/get")]
        public async Task<IActionResult> GetApplicationTerms()
        {
            var result = await _context.ApplicationTerms
                .OrderByDescending(x => x.StartDate)
                .Select(x => new
                {
                    id = x.Id,
                    text = $"{x.Term.Name} - {x.Name}"
                }).ToListAsync();


            return Ok(new { items = result });
        }

        [HttpGet("periodoadmision/v2/get")]
        public async Task<IActionResult> GetApplicationTermsByTerm(Guid? termId = null)
        {
            var query = _context.ApplicationTerms.AsNoTracking();

            if (termId != null) query = query.Where(x => x.TermId == termId);

            var result = await query
                .OrderByDescending(x => x.StartDate)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();


            return Ok(new { items = result });
        }


        [HttpGet("graduationTerms/get")]
        public async Task<IActionResult> GetGraduationTerms()
        {
            var result = await _context.Terms
                .OrderByDescending(x => x.StartDate)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();

            return Ok(new { items = result });
        }

        [HttpGet("periodos/v2/get")]
        public async Task<IActionResult> GetAllTerms()
        {

            var activeTerm = await _context.Terms
                    .OrderByDescending(x => x.Year)
                    .ThenByDescending(x => x.Number)
                    .FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);

            var result = await _context.Terms
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Number)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();

            return Ok(new { items = result, selected = activeTerm?.Id });
        }

        [HttpGet("periodos/get")]
        public async Task<IActionResult> GetTerms()
        {
            var result = await _termService.GetTermsSelect2ClientSide();
            return Ok(new { items = result });
        }

        [HttpGet("periodos-pasados/get")]
        public async Task<IActionResult> GetPastTerms()
        {
            var result = await _context.Terms
                .Where(x => x.Status != ConstantHelpers.TERM_STATES.INACTIVE)
                .OrderByDescending(x => x.StartDate)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();
            return Ok(new {items = result});
        }

        [HttpGet("facultades/get")]
        public async Task<IActionResult> GetFaculties(string q)
        {
            var result = _context.Faculties
                .Select(f => new
                {
                    id = f.Id,
                    text = f.Name
                }).AsQueryable();

            if (!string.IsNullOrEmpty(q))
                result = result.Where(x => x.text.Contains(q));

            return Ok(new
            {
                items = await result.ToListAsync()
            });
        }

        [HttpGet("carreras/v3/get")]
        public async Task<IActionResult> GetAllCareersByFaculty(Guid? id)
        {
            var query = _context.Careers.AsQueryable();

            if(id!= null)
            {
                query = query.Where(x => x.FacultyId == id);
            }

            var result = await query
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();

            return Ok(result);
        }

        [HttpGet("cantidad-tutorias/tutor")]
        public async Task<IActionResult> GetTutoringCount(string teacherId = null)
        {
            var tutorSessions = _context.TutoringSessions
                .Where(x => x.IsDictated)
                .AsQueryable();

            int result = 0;

            if (!string.IsNullOrEmpty(teacherId))
            {
                result = await tutorSessions.Where(x => x.TutorId == teacherId).CountAsync();
            }

            return Ok(result);
        }

        [HttpGet("tutores/get")]
        public async Task<IActionResult> GetTutorsTeacher()
        {
            var tutors = _context.TutoringSessions.AsQueryable();

            var result = await tutors
                    .Select(x => new
                    {
                        id = x.Tutor.UserId,
                        text = x.Tutor.User.FullName
                    })
                    .Distinct()
                    .ToListAsync();

            return Ok(result);
        }

        [HttpGet("bibliotecas-especializadas/get")]
        public async Task<IActionResult> GetLibrarys()
        {
            var requestUrl = $"{ConstantHelpers.QUIBUKAPIS.VALUES[ConstantHelpers.GENERAL.Institution.Value]}api/ubication/all_ub2";

            var result = new List<JsonDefaultModel>();

            var response = await _httpClient.GetAsync(requestUrl);
            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                var jsonitem = JsonConvert.DeserializeObject<QuibukLibraryViewModels>(jsonString);

                result = jsonitem.result
                    .Select(x => new JsonDefaultModel
                    {
                        Id = x.ident.ToString(),
                        Text = x.nombre
                    }).ToList();
            }

            return Ok(result);
        }

        [HttpGet("facultades/v2/get")]
        public async Task<IActionResult> GetAllFaculties()
        {
            var result = await _context.Faculties
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();

            return Ok(result);
        }

        [HttpGet("nivelacademico/get")]
        public IActionResult GetStudyLevel()
        {
            var result = CORE.Helpers.ConstantHelpers.TEACHER_LEVEL_STUDIE
                    .VALUES.Select(x => new
                    {
                        id = x.Key,
                        text = x.Value
                    }).ToList();


            return Ok(result);
        }


        [HttpGet("carreras/get")]
        public async Task<IActionResult> GetCareers(Guid id, string q)
        {
            var result = _context.Careers
                .Where(x => x.FacultyId == id)
                .AsQueryable();

            if (!string.IsNullOrEmpty(q))
                result = result.Where(x => x.Name.Contains(q));

            return Ok(new
            {
                items = await result.Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync()
            });
        }

        [HttpGet("carreras/v2/get")]
        public async Task<IActionResult> GetAllCareers()
        {
            var result = await _context.Careers
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                })
                .OrderBy(x => x.text)
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("semanas-pasadas/get")]
        public async Task<IActionResult> GetPastWeeks(Guid? termId)
        {
            var term = await _context.Terms.FindAsync(termId);
            var maxWeeks = 0;
            if (DateTime.UtcNow >= term.ClassStartDate && DateTime.UtcNow <= term.ClassEndDate)
                maxWeeks = (int)Math.Floor((DateTime.UtcNow - term.ClassStartDate).TotalDays / 7);
            else if (DateTime.UtcNow > term.ClassEndDate)
                maxWeeks = (int)Math.Floor((term.ClassEndDate - term.ClassStartDate).TotalDays / 7);
            var result = Enumerable.Range(1, maxWeeks)
                .Select(x => new
                {
                    id = 0,
                    text = $"Semana {x}"
                }).ToList();
            return Ok(new { items = result });
        }

        [HttpGet("dedicaciones-profesor/get")]
        public async Task<IActionResult> GetTeacherDedications()
        {
            var result = await _context.TeacherDedication
                .Where(x => x.Status == ConstantHelpers.STATES.ACTIVE)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();
            return Ok(new {items = result});
        }

        [HttpGet("get/extranjero-nacional")]
        public async Task<IActionResult> GetForeignConstant()
        {
            var currentCountry = await _countryService.GetCountryByCode(ConstantHelpers.CountryCode.Current);

            var result = new List<object>();

            if (currentCountry != null)
            {
                result.Add(new { id = currentCountry.Id, text = currentCountry.Name });
                result.Add(new { id = Guid.Empty, text = "Extranjero" });
            }

            return Ok(result);

        }

        [HttpGet("condiciones-laborales/get")]
        public async Task<IActionResult> GetLaborCondictions()
        {
            var result = await _context.WorkerLaborConditions
                .Where(x => x.Status == ConstantHelpers.STATES.ACTIVE)
                .Select(x => new
                {
                    id = x.Id,
                    text = $"Reg. {x.WorkerLaborRegime.Name} - {x.Name}"
                }).ToListAsync();
            return Ok(new { items = result });
        }

        [HttpGet("categorias-laborales/get")]
        public async Task<IActionResult> GetLaborCategories()
        {
            var result = await _context.WorkerLaborCategories
                .Where(x => x.Status == ConstantHelpers.STATES.ACTIVE)
                .Select(x => new
                {
                    id = x.Id,
                    text = $"Reg. {x.WorkerLaborRegime.Name} - {x.Name}"
                }).ToListAsync();
            return Ok(new { items = result });
        }

        [HttpGet("programas-academico/get")]
        public async Task<IActionResult> GetAcademicPrograms(Guid? careerId = null)
        {
            var query = _context.AcademicPrograms.AsQueryable();


            if (careerId != null)
                query = query.Where(x => x.CareerId == careerId);

            var result = await query
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();

            return Ok(new { items = result });
        }

        [HttpGet("profesores/get")]
        public async Task<IActionResult> GetTeachers(Guid? facultyId)
        {
            var query = _context.Teachers.AsQueryable();
            if(facultyId.HasValue)
                query = query.Where(x => x.Career.FacultyId == facultyId.Value);

            var result = await query.Select(x => new
                {
                    id = x.UserId,
                    text = x.User.FullName
                }).ToListAsync();
            return Ok(new {items = result});
        }
    }
}
