using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using System.Security.Claims;
using AKDEMIC.CORE.Structs;
using OpenIddict.Abstractions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Controllers
{
    [AllowAnonymous]
    public class JsonController : BaseController
    {
        private readonly IConceptService _conceptService;
        private readonly ISelect2Service _select2Service;
        private readonly IRecordSubjectTypeService _recordSubjectTypeService;
        private readonly IDocumentTypeService _documentTypeService;
        private readonly IRoleService _roleService;
        private readonly IUserDependencyService _userDependencyService;
        private readonly IExternalUserService _externalUserService;
        private readonly IUserService _userService;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IDependencyService _dependencyService;
        public JsonController(AkdemicContext context, UserManager<ApplicationUser> userManager, IConceptService conceptService,
            IUserDependencyService userDependencyService,
            IExternalUserService externalUserService,
            ISelect2Service select2Service,
            IRecordSubjectTypeService recordSubjectTypeService,
            IDocumentTypeService documentTypeService,
            IRoleService roleService,
            SignInManager<ApplicationUser> signInManager,
            IDependencyService dependencyService,
            IUserService userService) : base(context, userManager)
        {
            _conceptService = conceptService;
            _select2Service = select2Service;
            _recordSubjectTypeService = recordSubjectTypeService;
            _documentTypeService = documentTypeService;
            _roleService = roleService;
            _userDependencyService = userDependencyService;
            _externalUserService = externalUserService;
            _userService = userService;
            _signInManager = signInManager;
            _dependencyService = dependencyService;
        }

        /// <summary>
        /// Obtiene el listado de periodos
        /// </summary>
        /// <returns>Listado de periodos</returns>
        [HttpGet("periodos/get")]
        public JsonResult GetTerms()
        {
            var result = _context.Terms
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).OrderByDescending(x => x.text).ToList();

            var active = _context.Terms.FirstOrDefault(x => x.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE);

            return Json(new { items = result, selected = (active?.Id.ToString()) });
        }

        /// <summary>
        /// Obtien el listado de cursos aperturados
        /// </summary>
        /// <param name="cid">Identificador del curso</param>
        /// <param name="q">Texto de búsqueda</param>
        /// <returns></returns>
        [HttpGet("cursos/{cid}/periodos/get")]
        public JsonResult GetCourseTerms(Guid cid, string q)
        {
            var result = (from c in _context.Courses
                          join ct in _context.CourseTerms on c.Id equals ct.Course.Id
                          join t in _context.Terms on ct.Term.Id equals t.Id
                          where c.Id.Equals(cid)
                          select t).AsQueryable();

            if (!string.IsNullOrEmpty(q))
                result = result.Where(x => x.Name.Contains(q));

            return Json(new
            {
                items = result.Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                })
            });
        }

        /// <summary>
        /// Obtiene la información de un periodo académico
        /// </summary>
        /// <param name="pid">Identificador del periodo académico</param>
        /// <returns>Información del periodo académico</returns>
        [HttpGet("periodos/{pid}/get")]
        public JsonResult GetTerm(Guid pid)
        {
            var result = (from t in _context.Terms
                          where t.Id.Equals(pid)
                          select new
                          {
                              id = t.Id,
                              text = t.Name
                          }).SingleOrDefault();
            return Json(result);
        }

        /// <summary>
        /// Obtiene el listado de estudiantes en base a los siguientes parámetros
        /// </summary>
        /// <param name="id">Identificador de la escuela profesional</param>
        /// <returns>Listado de estudiantes</returns>
        [HttpGet("carreras/{id}/alumnos/get")]
        public async Task<IActionResult> GetStudentsbyFaculties(Guid id)
        {
            var query = _context.Students.AsQueryable();
            var result = await query.Where(x => x.CareerId == id).Select(x => new
            {
                id = x.Id,
                text = x.User.FullName
            }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listdo de facultades
        /// </summary>
        /// <param name="q">Texto de búsqueda</param>
        /// <returns>Listado de facultades</returns>
        [HttpGet("facultades/get")]
        public async Task<IActionResult> GetFaculties(string q)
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

        /// <summary>
        /// Obtiene el listado de facultades incluyendo un encabezado de 'Todos'
        /// </summary>
        /// <returns>Listado de facultades</returns>
        [HttpGet("facultades/v2/get")]
        public async Task<IActionResult> GetFacultiesAll()
        {
            var faculties = await _context.Faculties
                .Select(f => new
                {
                    id = f.Id,
                    text = f.Name
                })
                .ToListAsync();

            faculties.Insert(0, new { id = new Guid(), text = "Todas" });

            var result = new
            {
                items = faculties
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de escuelas profesionales de una facultad
        /// </summary>
        /// <param name="id">Identificador de la facultad</param>
        /// <returns>Listado de escuelas profesionales</returns>
        [HttpGet("facultades/{id}/carreras/get")]
        public async Task<IActionResult> GetFacultyCareers(Guid id)
        {
            var careers = await _context.Careers
                .Where(c => c.FacultyId == id)
                .Select(c => new
                {
                    id = c.Id,
                    text = c.Name
                }).ToListAsync();

            var result = new
            {
                items = careers
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de escuelas profesionales de una facultad incluyendo un encabezado de 'Todos'
        /// </summary>
        /// <param name="id">Identificador de la facultad</param>
        /// <returns>Listado de escuelas profesionales</returns>
        [HttpGet("facultades/{id}/carreras/v2/get")]
        public async Task<IActionResult> GetFacultyCareersAll(Guid id)
        {
            var careers = await _context.Careers
                .Where(c => c.FacultyId == id)
                .Select(c => new
                {
                    id = c.Id,
                    text = c.Name
                }).ToListAsync();

            careers.Insert(0, new { id = new Guid(), text = "Todas" });

            var result = new
            {
                items = careers
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de tipos de admisión
        /// </summary>
        /// <returns>Listado de tipos de admisión</returns>
        [HttpGet("admissionTypes/get")]
        public async Task<IActionResult> GetAdmissionTypes()
        {
            var result = await _context.AdmissionTypes.Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).ToListAsync();
            return Json(new { items = result });
        }


        /// <summary>
        /// Obtiene el listado de diagnósticos psicológicos
        /// </summary>
        /// <returns>Listado de diagnósticos psicológicos</returns>
        [HttpGet("diagnostics-psicologicos/get")]
        public async Task<IActionResult> GetPsychologicalDiagnostics()
        {
            var result = await _context.PsychologicalDiagnostics.Select(x => new
            {
                id = x.Id,
                text = x.Description
            }).ToListAsync();
            return Json(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de docentes 
        /// </summary>
        /// <param name="q">Texto de búsqueda</param>
        /// <returns>Listado de docentes</returns>
        [HttpGet("profesores/get")]
        public async Task<IActionResult> GetTeachers(string q)
        {
            var result = _context.Teachers.AsQueryable();

            if (!string.IsNullOrEmpty(q))
                result = result.Where(x =>
                    x.User.Name.Contains(q) || x.User.PaternalSurname.Contains(q) ||
                    x.User.MaternalSurname.Contains(q));

            return Json(new
            {
                items = await result.OrderBy(x => x.User.PaternalSurname).Select(x => new
                {
                    id = x.UserId,
                    text = x.User.FullName
                }).ToListAsync()
            });
        }

        /// <summary>
        /// Obtiene el listado de docentes
        /// </summary>
        /// <returns>Listado de docentes</returns>
        [HttpGet("profesores/{tid}/get")]
        public async Task<IActionResult> GetTeacher()
        {
            var result = await _context
                .Teachers.Select(t => new
                {
                    id = t.UserId,
                    text = t.User.FullName
                }).FirstOrDefaultAsync();
            return Json(result);
        }

        /// <summary>
        /// Obtiene el listado de áreas y de escuelas profesionales
        /// </summary>
        /// <returns>Listado de áreas y escuelas profesionales</returns>
        [HttpGet("areascarreras/get")]
        public async Task<IActionResult> GetAreasAndCareers()
        {
            var careers = await _context.Careers
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();

            var areas = await _context.Areas
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();

            var result = new
            {
                items = new[] {
                    new { text = "Áreas", children = areas },
                    new { text = "Carreras", children = careers }
                }
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle del área o escuela profesional
        /// </summary>
        /// <param name="id">Identificador del área o escuela profesional</param>
        /// <returns>Detalle del área o escuela profesional</returns>
        [HttpGet("areascarreras/{id}/get")]
        public async Task<IActionResult> GetAreaOrCareer(Guid id)
        {
            var area = await _context.Areas
                .Where(x => x.Id == id)
                .Select(x => new { id = x.Id, text = x.Name }).FirstOrDefaultAsync();
            if (area == null)
            {
                var career = await _context.Careers
                    .Where(x => x.Id == id)
                    .Select(x => new { id = x.Id, text = x.Name }).FirstOrDefaultAsync();
                return Ok(career);
            }
            return Ok(area);
        }

        /// <summary>
        /// Obtiene el listado de sedes
        /// </summary>
        /// <returns>Listado de sedes</returns>
        [HttpGet("sedes/get")]
        public async Task<IActionResult> GetCampuses()
        {
            var result = await _context.Campuses
                .Select(c => new
                {
                    id = c.Id,
                    text = c.Name
                }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de especialidades
        /// </summary>
        /// <returns>Listado de especialidades</returns>
        [HttpGet("especialidades/get")]
        public async Task<IActionResult> GetSpecialties()
        {
            var result = await _context.Specialties
                .Select(c => new
                {
                    id = c.Id,
                    text = c.Name
                }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de pabellones
        /// </summary>
        /// <param name="id">Identificador del pabellón</param>
        /// <returns>Listado de pabellones</returns>
        [HttpGet("sedes/{id}/pabellones/get")]
        public async Task<IActionResult> GetBuildings(Guid id)
        {
            var result = await _context.Buildings
                .Where(b => b.CampusId == id)
                .Select(b => new
                {
                    id = b.Id,
                    text = b.Name
                }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de aulas de un pabellón
        /// </summary>
        /// <param name="bid">Identificador del pabellón</param>
        /// <returns>Listado de aulas</returns>
        [HttpGet("sedes/{cid}/pabellones/{bid}/aulas/get")]
        public async Task<IActionResult> GetBuildingClassrooms(Guid bid)
        {
            var result = await _context.Classrooms
                .Where(c => c.BuildingId == bid)
                .OrderBy(c => c.Description)
                .Select(c => new
                {
                    id = c.Id,
                    text = c.Description
                }).ToListAsync();
            return Json(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de aulas
        /// </summary>
        /// <returns>Listado de aulas</returns>
        [HttpGet("aulas/get")]
        public async Task<IActionResult> GetClassrooms()
        {
            var result = await _context.Classrooms
                .OrderBy(c => c.Description)
                .Select(c => new
                {
                    id = c.Id,
                    text = c.Description
                }).ToListAsync();
            return Json(new { items = result });
        }

        /// <summary>
        /// Obtiene el detalle de un aula
        /// </summary>
        /// <param name="id">Identificador del aula</param>
        /// <returns>Detalles del aula</returns>
        [HttpGet("aulas/{id}/get/")]
        public async Task<IActionResult> GetClassroom(Guid id)
        {
            var result = await _context.Classrooms
                .Where(c => c.Id == id)
                .Select(c => new
                {
                    id = c.Id,
                    text = c.Description
                }).FirstOrDefaultAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de dependencias
        /// </summary>
        /// <param name="q">Texto de búsqueda</param>
        /// <returns>Listado de dependencias</returns>
        [HttpGet("dependencias/get")]
        public async Task<IActionResult> GetDependencies(string q)
        {
            var query = _context.Dependencies.AsQueryable();
            if (!string.IsNullOrEmpty(q))
                query = query.Where(x => x.Name.Contains(q));
            var result = await query.Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).ToListAsync();
            return Ok(new { items = result });
        }

        [HttpGet("dependencias-por-usuario/get")]
        public async Task<IActionResult> GetDependenciesByUserSelect()
        {
            var query = _context.Dependencies.AsQueryable();
            
            var result = await query.Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de dependencias
        /// </summary>
        /// <returns>Listado de dependencias</returns>
        [HttpGet("dependencias/get/{id}")]
        public async Task<IActionResult> GetDependenciesByUser()
        {
            var query = _context.Dependencies.AsQueryable();
            //if (!string.IsNullOrEmpty(q))
            //    query = query.Where(x => x.Name.Contains(q));
            var result = await query.Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de usuarios asociados a una dependencia
        /// </summary>
        /// <param name="id">Identificador de la dependencia</param>
        /// <returns>Listado de usuarios</returns>
        [HttpGet("usuarios/get/{id}")]
        public async Task<IActionResult> GetUsersByDependency(Guid id)
        {
            var query = _context.UserDependencies.AsQueryable();
            if (id != Guid.Empty)
                query = query.Where(x => x.DependencyId.Equals(id));
            var result = await query.Select(x => new
            {
                id = x.UserId,
                text = !string.IsNullOrEmpty(x.User.FullName) ? x.User.FullName : $"{x.User.PaternalSurname} {x.User.MaternalSurname}, {x.User.Name}"
            }).Distinct().ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los datos de la dependencia
        /// </summary>
        /// <param name="id">Identificador de la dependencia</param>
        /// <returns>Detalles de la dependencia</returns>
        [HttpGet("dependencias/{id}/get")]
        public JsonResult GetDependency(Guid id)
        {
            var result = _context.Dependencies
                .Find(id);
            return Json(new { id = result.Id, text = result.Name });
        }

        /// <summary>
        /// Obtiene el listado de roles administrativos
        /// </summary>
        /// <param name="q">Texto de búsqueda</param>
        /// <returns>Listado de roles</returns>
        [HttpGet("roles/get")]
        public JsonResult GetRoles(string q)
        {
            var result = _context.Roles
                .Where(x => !x.Name.Equals(ConstantHelpers.ROLES.STUDENTS))
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).AsQueryable();
            if (!string.IsNullOrEmpty(q))
                result = result.Where(x => x.text.Contains(q));
            return Json(new { items = result.ToList() });
        }

        /// <summary>
        /// Obtiene el listado de roles
        /// </summary>
        /// <returns>Listado de roles</returns>
        [HttpGet("roles_todos/get")]
        public JsonResult GetAllRoles()
        {
            var result = _context.Roles
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();

            return Json(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de roles
        /// </summary>
        /// <returns>Listado de roles</returns>
        [HttpGet("roles_todos/get/v2")]
        public async Task<IActionResult> GetAllRolesV2()
        {
            var parameters = _select2Service.GetRequestParameters();
            var result = await _roleService.GetRolesSelect2(parameters, parameters.SearchTerm);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los datos de un rol
        /// </summary>
        /// <param name="id">Identificador del rol</param>
        /// <returns>Datos de un rol</returns>
        [HttpGet("roles/{id}/get")]
        public JsonResult GetRole(string id)
        {
            var result = _context.Roles
                .Find(id);
            return Json(new { id = result.Id, text = result.Name });

        }

        /// <summary>
        /// Obtiene el listado de escuelas profesionales
        /// </summary>
        /// <param name="q">Texto de búsqueda</param>
        /// <param name="fid">Identificador de la facultad</param>
        /// <returns>Listado de escuelas profesionales</returns>
        [HttpGet("carreras/get")]
        public async Task<IActionResult> GetCareers(string q, [FromQuery] Guid? fid)
        {
            var query = _context.Careers.AsQueryable();
            if (!string.IsNullOrEmpty(q))
                query = query.Where(x => x.Name.Contains(q));
            if (fid.HasValue)
                query = query.Where(x => x.FacultyId == fid);
            var result = await query.Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).ToListAsync();

            return Json(new { items = result });
        }

        /// <summary>
        /// Obtiene los datos de la escuela profesional
        /// </summary>
        /// <param name="id">Identificador de la escuela profesional</param>
        /// <returns>Datos de la escuela profesional</returns>
        [HttpGet("carreras/{id}/get")]
        public async Task<IActionResult> GetCareer(Guid id)
        {
            var result = await _context.Careers.FindAsync(id);
            return Ok(new { id = result.Id, text = result.Name });
        }

        /// <summary>
        /// Obtiene el listado de alumnos matriculados de una sección
        /// </summary>
        /// <param name="sid">Identificador de la sección</param>
        /// <returns>Listado de alumnos matriculados</returns>
        [HttpGet("alumnos/get")]
        public async Task<IActionResult> GetStudents(Guid sid)
        {
            var query = _context.Students.AsQueryable();

            if (!sid.Equals(Guid.Empty))
                query = query.Where(s => s.StudentSections.Any(ss => ss.SectionId.Equals(sid)));

            var result = await query.Select(s => new
            {
                id = s.Id,
                text = s.User.FullName
            }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de secciones asignadas al docente logueado
        /// </summary>
        /// <returns>Listado de secciones</returns>
        [HttpGet("profesor/seccionescurso/get")]
        public async Task<IActionResult> GetTeacherSectionCourse()
        {
            var term = await GetActiveTerm();
            var result = await _context.Sections
                .Where(x => x.CourseTerm.TermId == term.Id && x.ClassSchedules.Any(cs =>
                                cs.TeacherSchedules.Any(ts => ts.TeacherId.Equals(_userManager.GetUserId(User)))))
                .Select(x => new
                {
                    id = x.Id,
                    text = x.CourseTerm.Course.Name + " - Sección " + x.Code
                }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de estudiantes asignados a una tutoría
        /// </summary>
        /// <param name="tid">Identificador de la tutoría</param>
        /// <returns>Listado de estudiantes</returns>
        [HttpGet("tutorias/{tid}/alumnos/get")]
        public async Task<IActionResult> GetTutorialStudents(Guid tid)
        {
            var result = await _context.TutorialStudents
                .Where(x => x.TutorialId.Equals(tid))
                .Select(x => new
                {
                    id = x.StudentId,
                    text = x.Student.User.FullName
                }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de cursos y secciones del alumno logueado
        /// </summary>
        /// <returns>Listado de cursos y secciones</returns>
        [HttpGet("alumno/seccionescurso/get")]
        public async Task<IActionResult> GetStudentSectionCourse()
        {
            var term = await GetActiveTerm();
            var result = await _context.StudentSections
                .Where(x => x.Student.UserId.Equals(_userManager.GetUserId(User)) && x.Section.CourseTerm.TermId.Equals(term.Id))
                .Select(x => new
                {
                    id = x.SectionId,
                    text = x.Section.CourseTerm.Course.Name + " - " + x.Section.Code
                }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de inasistencias de una sección
        /// </summary>
        /// <param name="sid">Identificador de la sección</param>
        /// <returns>Listado de inasistencias</returns>
        [HttpGet("alumno/secciones/{sid}/inasistencias/get")]
        public async Task<IActionResult> GetStudentAbsences(Guid sid)
        {
            var result = await _context.ClassStudents
                .Where(x => x.Class.SectionId.Equals(sid) && x.Student.UserId.Equals(_userManager.GetUserId(User)) && x.IsAbsent)
                .Select(x => new
                {
                    id = x.Id,
                    text = "Clase del " + x.Class.StartTime.ToLocalDateFormat()
                }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de periodos finalizados
        /// </summary>
        /// <returns>Listado de periodos finalizados</returns>
        [HttpGet("periodos-finalizados/get")]
        public async Task<IActionResult> GetFinishedTerms()
        {
            var result = await _context.Terms
                .Where(x => x.Status == ConstantHelpers.TERM_STATES.FINISHED)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de doctores
        /// </summary>
        /// <returns>Listado de doctores</returns>
        [HttpGet("doctores/get")]
        public async Task<IActionResult> GetDoctors()
        {
            var result = await _context.Users
                .Where(x => x.UserRoles.Any(y => y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY))
                .Select(x => new
                {
                    id = x.Id,
                    text = x.FullName
                }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de cursos de una escuela profesional
        /// </summary>
        /// <param name="cid">Escuela profesional</param>
        /// <returns>Listado de cursos</returns>
        [HttpGet("carreras/{cid}/cursos/get")]
        public async Task<IActionResult> GetCoursesFromCareer(Guid cid)
        {
            var result = await _context.AcademicYearCourses
                .Where(x => x.Curriculum.CareerId == cid && x.Curriculum.IsActive)
                .Select(x => new
                {
                    id = x.CourseId,
                    text = x.Course.FullName
                }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de departamentos
        /// </summary>
        /// <param name="q">Texto de búsqueda</param>
        /// <param name="countryCode">Código del País</param>
        /// <returns>Listado de departamentos</returns>
        [AllowAnonymous]
        [HttpGet("departamentos/get")]
        public async Task<IActionResult> GetDepartments(string q, string countryCode)
        {
            var result = _context.Departments
                .Select(d => new
                {
                    id = d.Id,
                    countryCode = (d.Country != null) ? d.Country.Code : null,
                    text = d.Name
                }).AsQueryable();

            if (!string.IsNullOrEmpty(countryCode))
                result = result.Where(d => d.countryCode.Equals(countryCode));

            if (!string.IsNullOrEmpty(q))
                result = result.Where(d => d.text.Contains(q));

            return Ok(new { items = await result.OrderBy(d => d.text).ToListAsync() });
        }

        /// <summary>
        /// Obtiene el listado de provincias
        /// </summary>
        /// <param name="did">Identificador del departamento</param>
        /// <param name="q">Texto de búsqueda</param>
        /// <returns>Listado de provincias</returns>
        [HttpGet("departamentos/{did}/provincias/get")]
        public async Task<IActionResult> GetProvinces(Guid did, string q)
        {
            var result = _context.Provinces
                .Where(p => p.DepartmentId.Equals(did))
                .Select(p => new
                {
                    id = p.Id,
                    text = p.Name
                }).AsQueryable();

            if (!string.IsNullOrEmpty(q))
                result = result.Where(p => p.text.Contains(q));

            return Ok(new { items = await result.OrderBy(p => p.text).ToListAsync() });
        }

        /// <summary>
        /// Obtiene el listado distritos
        /// </summary>
        /// <param name="pid">Identificador de la provincia</param>
        /// <param name="q">Texot de búsqueda</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet("departamentos/{did}/provincias/{pid}/distritos/get")]
        public async Task<IActionResult> GetDistricts(Guid pid, string q)
        {
            var result = _context.Districts
                .Where(d => d.ProvinceId.Equals(pid))
                .Select(d => new
                {
                    id = d.Id,
                    text = d.Name
                }).AsQueryable();

            if (!string.IsNullOrEmpty(q))
                result = result.Where(d => d.text.Contains(q));

            return Ok(new { items = await result.OrderBy(d => d.text).ToListAsync() });
        }

        /// <summary>
        /// Obtiene el listado de unidades de un curso del periodo actual
        /// </summary>
        /// <param name="id">Identificador del curso</param>
        /// <returns>Listado de unidades</returns>
        [HttpGet("cursos/{id}/temario/get")]
        public async Task<IActionResult> GetCourseSyllabus(Guid id)
        {
            var term = await GetActiveTerm();
            var result = await _context.CourseUnits
                .Where(cu => cu.CourseSyllabus.CourseId == id && cu.CourseSyllabus.TermId == term.Id)
                .Select(cu => new
                {
                    text = cu.Name,
                    children = cu.UnitActivities
                        .Select(ua => new
                        {
                            id = ua.Id,
                            text = ua.Name
                        }).ToList()
                }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de ausencias de los usuarios
        /// </summary>
        /// <returns>Listado de ausencias</returns>
        [HttpGet("personal/inasistencias/get")]
        public async Task<IActionResult> GetUserAbsences()
        {
            var term = await GetActiveTerm();
            var result = await _context.WorkingDays
                .Where(wd => wd.Status == ConstantHelpers.WORKING_DAY.STATUS.ABSENT && wd.TermId == term.Id && wd.UserId == _userManager.GetUserId(User))
                .Select(wd => new
                {
                    id = wd.Id,
                    text = wd.RegisterDate.ToDateFormat()
                }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de escuelas profesionales asociadas al decano loegado
        /// </summary>
        /// <param name="q">Texto de búsqueda</param>
        /// <returns>Listado de escuelas profesionales</returns>
        [HttpGet("decano/carreras/get")]
        [Authorize(Roles = ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.DEAN_SECRETARY)]
        public async Task<IActionResult> GetDeanCareers(string q)
        {
            var dean = await _context.Deans.FindAsync(_userManager.GetUserId(User));
            var result = _context.Careers
                .Where(c => c.FacultyId == dean.FacultyId)
                .Select(c => new
                {
                    id = c.Id,
                    text = c.Name
                })
                .AsQueryable();
            if (!string.IsNullOrEmpty(q))
                result = result.Where(c => c.text.Contains(q));
            return Ok(new { items = await result.ToListAsync() });
        }

        /// <summary>
        /// Obtiene el el avance académico del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <param name="aid">Semestre académico</param>
        /// <returns>Avance académico</returns>
        [HttpGet("alumnos/{id}/situacion/nivel/{aid}/get")]
        public async Task<IActionResult> GetAcademicYearDetail(Guid id, byte aid)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se pudo encontrar un usuario con el id {id}.");
            //if (aid == Guid.Empty)
            //    return BadRequest($"No se pudo encontrar un año académico con el id {aid}.");

            var student = await _context.Students.Include(x => x.Career).Include(x => x.User).FirstAsync(x => x.Id == id);
            var term = await GetActiveTerm();
            var result = Enumerable.Empty<object>()
                .Select(r => new { course = "", credits = "", @try = "", grade = "", term = "", status = false })
                .ToList();

            await _context.AcademicYearCourses.Include(x => x.Course).Where(x => x.AcademicYear == aid).ForEachAsync((ENTITIES.Models.Enrollment.AcademicYearCourse ac) =>
            {
                var academicHistory = _context.AcademicHistories.Include(x => x.Term)
                    .Where(x => x.CourseId == ac.CourseId && x.StudentId == student.Id && x.Approved).OrderBy(x => x.Try)
                    .LastOrDefault();

                result.Add(new
                {
                    course = ac.Course.FullName,
                    credits = ac.Course.Credits.ToString(),
                    @try = (academicHistory == null) ? "-" : academicHistory.Try.ToString(),
                    grade = (academicHistory == null) ? "-" : academicHistory.Validated ? "Convalidado" : academicHistory.Grade.ToString(),
                    term = (academicHistory == null) ? "-" : academicHistory.Term.Name,
                    status = academicHistory?.Approved ?? false
                });
            });

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de cursos matriculados del alumno en base de los siguientes parámetros
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <param name="pid">Identificador del periodo académico</param>
        /// <returns>Listado de cursos matriculados</returns>
        [HttpGet("alumnos/{id}/historial/periodo/{pid}/get")]
        public async Task<IActionResult> GetAcademicSummaryDetail(Guid id, Guid pid)
        {
            if (pid.Equals(Guid.Empty))
                return BadRequest($"No se pudo encontrar un periodo con el id {pid}.");

            var student = await _context.Students.Include(x => x.AcademicSummaries).FirstAsync(x => x.Id == id);

            var result = await _context.StudentSections.Where(x => x.StudentId.Equals(student.Id) && x.Section.CourseTerm.TermId == pid)
                .Select(x => new
                {
                    course = x.Section.CourseTerm.Course.FullName,
                    credits = x.Section.CourseTerm.Course.Credits,
                    @try = x.Try,
                    finalGrade = (x.Status == ConstantHelpers.STUDENT_SECTION_STATES.IN_PROCESS) ? "-" : (x.Status == ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN ? "Retirado" : x.FinalGrade.ToString()),
                    status = x.Status,
                    academicYear = _context.AcademicYearCourses.First(ac => ac.CourseId == x.Section.CourseTerm.CourseId && ac.Curriculum.CareerId == student.CareerId && ac.Curriculum.IsActive).AcademicYear
                }).ToListAsync();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de estados de los trámites
        /// </summary>
        /// <returns>Listado de estados</returns>
        [HttpGet("status/get")]
        public async Task<IActionResult> GetStatusProcedure()
        {
            var result = ConstantHelpers.USER_PROCEDURES.STATUS.VALUES.Select(x => new
            {
                id = x.Key,
                text = x.Value
            }).ToList();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de tareas
        /// </summary>
        /// <param name="q">Texto de búsqueda</param>
        /// <returns>Listado de tareas</returns>
        [HttpGet("tareas/get")]
        public async Task<IActionResult> GetActivity(string q)
        {
            var query = _context.ActivityProcedures.AsQueryable();
            if (!string.IsNullOrEmpty(q))
                query = query.Where(x => x.Description.Contains(q));
            var result = await query.Select(x => new
            {
                id = x.Id,
                text = x.Description
            }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de dependencias
        /// </summary>
        /// <returns>Listado de dependencias</returns>
        [HttpGet("get-dependencias")]
        public async Task<IActionResult> GetDependencies()
        {
            var userId = _userManager.GetUserId(User);

            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == userId).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (!hasDependency)
                return Ok();

            var currentDependencyId = Guid.Parse(userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue);
            var dependency = await _userDependencyService.GetDependeciesByUserIdList(userId);
            var result = dependency.Where(x => x.DependencyId != currentDependencyId).Select(x => new
            {
                dependencyId = x.Id,
                dependencyName = x.Dependency.Name
            });

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de dependencias
        /// </summary>
        /// <returns>listado de dependencias</returns>
        [HttpGet("get2-dependencias")]
        public async Task<IActionResult> GetMyDependencies()
        {
            var userId = _userManager.GetUserId(User);
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == userId).ToListAsync();

            var dependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            var dependencyClaimId = await _dependencyService.Get(Guid.Parse(dependencyId));

            var dependency = await _userDependencyService.GetDependeciesByUserIdList(userId);
            var result = dependency.Where(x => x.DependencyId == dependencyClaimId.Id).Select(x => new
            {
                id = x.DependencyId,
                text = x.Dependency.Name
            }).ToList();

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de dependencias
        /// </summary>
        /// <returns>Listado de dependencias</returns>
        [HttpGet("get3-dependencias")]
        public async Task<IActionResult> GetMyDependencies3()
        {
            var dependency = await _userDependencyService.GetUserDependencies();
            var result = dependency.Select(x => new
            {
                id = x.DependencyId,
                text = x.Dependency.Name
            }).Distinct().ToList();

            return Ok(new { items = result });
        }

        /// <summary>
        /// Método para guardar la dependencia en las claims del usuario
        /// </summary>
        /// <param name="dependencyId">Identificador de la dependencia</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("cambiar-dependencia")]
        public async Task<IActionResult> ChangeInterestGroup(Guid dependencyId)
        {

            var userDependency = await _userDependencyService.GetUserDependency(dependencyId);
            var userId = _userManager.GetUserId(User);
            var user = await _userService.Get(userId);

            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();
            //var userClaimsDB = await _userManager.GetClaimsAsync(user);

            var claimsUserDependencyName = userClaimsDB.Where(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_NAME).ToList();
            var claimsUserDependencyId = userClaimsDB.Where(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ToList();

            _context.UserClaims.RemoveRange(claimsUserDependencyName);
            _context.UserClaims.RemoveRange(claimsUserDependencyId);

            await _userManager.AddClaimAsync(user, new Claim(ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID, $"{userDependency.Dependency.Id}"));
            await _userManager.AddClaimAsync(user, new Claim(ConstantHelpers.CLAIMS_USER.DEPENDENCY_NAME, $"{userDependency.Dependency.Name}"));

            await _context.SaveChangesAsync();

            //if (!claimsDB.Any(x => x.Type == ConstantHelpers.CLAIMS_USER.DEPENDENCY_NAME))
            //{
            //    await _userManager.AddClaimAsync(user, new Claim(ConstantHelpers.CLAIMS_USER.DEPENDENCY_NAME, $"{userDependency.Dependency.Name}"));
            //}
            //else
            //{
            //    await _userManager.RemoveClaimAsync(user, User.Claims.Where(X => X.Type == ConstantHelpers.CLAIMS_USER.DEPENDENCY_NAME).First());
            //    await _userManager.AddClaimAsync(user, new Claim(ConstantHelpers.CLAIMS_USER.DEPENDENCY_NAME, $"{userDependency.Dependency.Name}"));
            //}

            //if (!claimsDB.Any(x => x.Type == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID))
            //{
            //    await _userManager.AddClaimAsync(user, new Claim(ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID, $"{userDependency.Dependency.Id}"));
            //}
            //else
            //{
            //    await _userManager.RemoveClaimAsync(user, User.Claims.Where(X => X.Type == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).First());
            //    await _userManager.AddClaimAsync(user, new Claim(ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID, $"{userDependency.Dependency.Id}"));
            //}

            await _signInManager.RefreshSignInAsync(user);

            return Ok();
        }


        [HttpGet("get-dependencia-tramite-tipo-select")]
        public async Task<IActionResult> GetDependencyByTypeSelect(string search, byte procedureType)
        {
            var parameters = _select2Service.GetRequestParameters();

            var query = _context.Dependencies.AsNoTracking();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x => x.Name.ToLower().Trim().Contains(search.ToLower().Trim()));
            }

            switch (procedureType)
            {
                //case ConstantHelpers.PROCEDURES.TYPE.DEPENDENCY:
                //    query = query.Where(x => !x.CareerId.HasValue && !x.FacultyId.HasValue);
                //break;
                case ConstantHelpers.PROCEDURES.TYPE.CAREER:
                    query = query.Where(x => x.CareerId.HasValue);
                    break;
                case ConstantHelpers.PROCEDURES.TYPE.FACULTY:
                    query = query.Where(x => x.FacultyId.HasValue);
                    break;
                default:
                    break;
            }

            var currentPage = parameters.CurrentPage != 0 ? parameters.CurrentPage - 1 : 0;

            var results = await query
               .Skip(currentPage * ConstantHelpers.SELECT2.DEFAULT.PAGE_SIZE)
               .Take(ConstantHelpers.SELECT2.DEFAULT.PAGE_SIZE)
               .Select(x => new Select2Structs.Result
               {
                   Id = x.Id,
                   Text = $"{x.Name}"
               })
               .ToListAsync();

            return Ok(new Select2Structs.ResponseParameters
            {
                Pagination = new Select2Structs.Pagination
                {
                    More = results.Count >= ConstantHelpers.SELECT2.DEFAULT.PAGE_SIZE
                },
                Results = results
            });
        }

        [HttpGet("validar-externo-dni-correo")]
        public async Task<IActionResult> ValidateExternalUser(string email, string dni)
        {
            var userEmail = await _userManager.FindByEmailAsync(email);
            var userDni = await _userManager.FindByNameAsync(dni);

            if (userEmail != null)
                return BadRequest($"El correo {email} ya se encuentra registrado.");

            if (userDni != null)
                return BadRequest($"El documento {userDni} ya se encuentra registrado.");

            return Ok();
        }

        [HttpGet("get-usuario-externo")]
        public async Task<IActionResult> GetExternalUser(string document, int documentType)
        {
            var externalUser = await _externalUserService.GetByDocument(documentType, document);
            return Ok(externalUser);
        }

        [HttpGet("tipos-documento-select")]
        public async Task<IActionResult> GetRecordDocumentTypeselect()
        {
            var result = (await _documentTypeService.GetAll())
               .Select(x => new
               {
                   id = x.Id,
                   text = x.Name
               });
            return Ok(result);
        }

        [HttpGet("tipos-asunto-select")]
        public async Task<IActionResult> GetRecordSubjectSelect()
        {
            var result = (await _recordSubjectTypeService.GetAll())
             .Select(x => new
             {
                 id = x.Id,
                 text = x.Name
             });

            return Ok(result);
        }

        [HttpGet("get-tramites-externos-select")]
        public async Task<IActionResult> GetExternalProcedureselect2()
        {
            var procedures = await _context.ExternalProcedures
                .Where(x=>!x.Dependency.DeletedAt.HasValue)
                .Select(x => new
                {
                    x.Id,
                    Text = x.Name
                })
                .ToListAsync();

            return Ok(procedures);
        }

        [HttpGet("get-tramites-tarea")]
        public async Task<IActionResult> GetProcedureTaskSelect2(Guid procedureId)
        {
            var result = await _context.ProcedureTasks.Where(x => x.ProcedureId == procedureId)
                .Select(x => new
                {
                    x.Id,
                    Text = x.Description
                })
                .ToListAsync();

            return Ok(result);
        }
    }
}
