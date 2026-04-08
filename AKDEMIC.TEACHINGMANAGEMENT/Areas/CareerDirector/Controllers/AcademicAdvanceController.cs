using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Templates.Course;
using AKDEMIC.REPOSITORY.Repositories.Generals.Templates.Teacher;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS+ "," + 
        ConstantHelpers.ROLES.DEAN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + 
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," + 
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + 
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," + 
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY)]
    [Area("CareerDirector")]
    [Route("coordinador-academico/avance-academico")]
    public class AcademicAdvanceController : BaseController
    {
        private readonly ICourseTypeService _courseTypeService;
        private readonly ICourseService _courseService;
        private readonly ISectionService _sectionService;
        private readonly ICourseTermService _courseTermService;
        private readonly IUnitActivityService _unitActivityService;
        private readonly ITeacherService _teacherService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly IFacultyService _facultyService;

        public AcademicAdvanceController(UserManager<ApplicationUser> _userManager, ICourseTypeService courseTypeService, ICourseService courseService, ITermService termService,
            ISectionService sectionService, ICourseTermService courseTermService, IUnitActivityService unitActivityService, ITeacherService teacherService, ITeacherSectionService teacherSectionService, ICareerService careerService, IFacultyService facultyService) : base(_userManager, termService, careerService)
        {
            _courseTypeService = courseTypeService;
            _courseService = courseService;
            _sectionService = sectionService;
            _courseTermService = courseTermService;
            _unitActivityService = unitActivityService;
            _teacherService = teacherService;
            _teacherSectionService = teacherSectionService;
            _facultyService = facultyService;
        }

        #region Courses

        [HttpGet("course")]
        public IActionResult Course()
            => View();

        /// <summary>
        /// Obtener los tipos de curso 
        /// </summary>
        /// <returns>Devuelve un objeto con la información para el select</returns>
        [HttpGet("course/types")]
        public async Task<IActionResult> Types()
            => Ok(new
            {
                items = await _courseTypeService.GetAcademicYearsSelect2Template()
            });

        /// <summary>
        /// Obtener los cursos del periodo activo
        /// </summary>
        /// <param name="caid">Id de la carrera</param>
        /// <param name="type">Id del tipo de curso</param>
        /// <returns>Devuelve un objeto con la información ded los cursos para el select</returns>
        [HttpGet("courses/get")]
        public async Task<IActionResult> GetCourses(Guid? caid, Guid? type)
        {
            var term = await _termService.GetActiveTerm();

            if (term == null)
                return BadRequest();
            if (User.IsInRole(ConstantHelpers.ROLES.DEAN)||User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
            {
                return Ok(await _courseService.GetCoursesATemplate(term.Id, caid, type, User));
            }
            return Ok(await _courseService.GetCoursesATemplate(term.Id, caid, type));
        }

        /// <summary>
        /// Reporte detallado del avance académico para el periodo activo
        /// </summary>
        /// <param name="caid">Id de la carrera</param>
        /// <param name="type">Id del tipo de curso</param>
        /// <returns>Devuelve el reporte en formato EXCEL</returns>
        [HttpGet("courses/reporte")]
        public async Task<IActionResult> GetCoursesReport(Guid? caid, Guid? type)
        {
            var term = await _termService.GetActiveTerm();

            if (term == null)
                return BadRequest();
            var data = new List<CourseATemplate>();
            if (User.IsInRole(ConstantHelpers.ROLES.DEAN)||User.IsInRole(ConstantHelpers.ROLES.DEAN))
            {
                data = (await _courseService.GetCoursesATemplate(term.Id, caid, type, User)).ToList();
            }
            else
            {
                data = (await _courseService.GetCoursesATemplate(term.Id, caid, type)).ToList();
            }
            var dt = new DataTable();

            dt.TableName = "Reporte";

            dt.Columns.Add("Código");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Área o Escuela");
            dt.Columns.Add("Tipo");

            foreach (var item in data)
            {
                dt.Rows.Add(item.Code, item.Name, item.AreaCareer, item.Type);
            }

            dt.AcceptChanges();

            string fileName = "Avance academico - cursos.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Vista detalle del curso
        /// </summary>
        /// <param name="cid">Id del Curso</param>
        /// <returns>Devuelve la vista del curso</returns>
        [HttpGet("course/{cid}/sections")]
        public async Task<IActionResult> Sections(Guid cid)
        {
            var course = await _courseService.GetCourseBTemplate(cid);

            if (course != null)
                ViewBag.Course = course.FullName;

            return View();
        }

        /// <summary>
        /// Obtener las secciones de un curso 
        /// </summary>
        /// <param name="ctid">Id del curso-periodo</param>
        /// <returns>Devuelve un objeto con el listado de secciones</returns>
        [HttpGet("course/{ctid}/sections/get")]
        public async Task<IActionResult> ListSections(Guid ctid)
            => Ok(await _sectionService.GetSectionsByCourseTermId(ctid));


        /// <summary>
        /// Obtener el avance de actividades de la sección 
        /// </summary>
        /// <param name="ctid">Id del CourseTerm</param>
        /// <param name="sid">Id de la sección</param>
        /// <returns>Devuelve un objeto para su uso en una tabla.</returns>
        [HttpGet("course/{ctid}/sections/{sid}/topics/get")]
        public async Task<IActionResult> SectionDetail(Guid ctid, Guid sid)
        {
            if (!await _termService.ExistActiveTerm())
                return BadRequest();

            var courseTerm = await _courseTermService.GetCourseTermATemplateById(ctid);
            if (courseTerm == null)
                return BadRequest();

            return Ok(await _unitActivityService.GetUnitActivitiesByCourseTermIdAndSectionId(ctid, sid));
        }

        #endregion Courses


        #region Teachers

        /// Vista de avance academico por docente
        /// </summary>
        /// <returns></returns>
        [Route("teacher")]
        public IActionResult Teacher()
            => View();

        /// <summary>
        /// Listado de docentes
        /// </summary>
        /// <param name="fid">Identificador de la facultad</param>
        /// <returns>Devuelve un objeto para su uso en una tabla.</returns>
        [HttpGet("teachers/get")]
        public async Task<IActionResult> GetTeachers(Guid? fid)
        {
            var user = _userManager.GetUserId(User);
            if (User.IsInRole(ConstantHelpers.ROLES.DEAN)||User.IsInRole(ConstantHelpers.ROLES.DEAN))
            {
                var resultdean = await _teacherService.GetTeachersModelA(fid, user, null, User);
                return Ok(resultdean);
            }
            var result = await _teacherService.GetTeachersModelA(fid, user);
            return Ok(result);
        }

        /// <summary>
        /// Reporte consolidado de docentes
        /// </summary>
        /// <param name="fid">Identificador de la facultad</param>
        /// <returns>Devuevle un excel</returns>
        [HttpGet("teachers/reporte")]
        public async Task<IActionResult> GetTeachersReport(Guid? fid)
        {
            var user = _userManager.GetUserId(User);
            var data =new List<TeacherTemplateA>();
            if (User.IsInRole(ConstantHelpers.ROLES.DEAN)||User.IsInRole(ConstantHelpers.ROLES.DEAN))
            {
                data = (await _teacherService.GetTeachersModelA(fid, user, null, User)).ToList();
            }
            else
            {
                data = (await _teacherService.GetTeachersModelA(fid, user)).ToList();
            }

            var dt = new DataTable();

            dt.TableName = "Reporte";

            dt.Columns.Add("Usuario");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Facultad");

            foreach (var item in data)
            {
                dt.Rows.Add(item.Code, item.Name, item.Faculty);
            }

            dt.AcceptChanges();

            string fileName = "Acance academico - profesores.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Vista de seccioens asignadas al docente 
        /// </summary>
        /// <param name="tid">Id del periodo</param>
        /// <returns></returns>
        [Route("teacher/{tid}/sections")]
        public async Task<IActionResult> TeacherSections(string tid)
        {
            ViewBag.Name = await _teacherService.GetTeacherFullNameById(tid);

            return View();
        }

        /// <summary>
        /// Listado de avance académico  del docente
        /// </summary>
        /// <param name="tid">Id del docente</param>
        /// <returns>Devuelve un objeto con la informacion para mostrar en la tabla</returns>
        [Route("teacher/{tid}/sections/get")]
        public async Task<IActionResult> ListTeacherSections(string tid)
        {
            var currentTerm = await _termService.GetActiveTerm();
            var data = await _teacherSectionService.GetAllAsModelAByTeacherId(tid, currentTerm.Id);
            return Ok(data);
        }

        #endregion Teachers

        /// <summary>
        /// Listado de carreras para el uso del select en base al rol del usuario logueado
        /// </summary>
        /// <returns>Devuelve un objeto con la informacion para usar en el select</returns>
        [Route("careers/get")]
        public async Task<IActionResult> Careers()
        {
            var user = await GetCurrentUserAsync();
            if (User.IsInRole(ConstantHelpers.ROLES.DEAN)||User.IsInRole(ConstantHelpers.ROLES.DEAN))
            {
                var resultdean = await _careerService.GetCareerSelect2ClientSide(hasAll: false, user: User);

                return Ok(new
                {
                    items = resultdean
                });
            }
            var result = await _careerService.GetCareerSelect2ClientSide(hasAll: false, coordinatorId: user.Id);

            return Ok(new
            {
                items = result
            });
        }

        /// <summary>
        /// Listado de facultades para el uso del select
        /// </summary>
        /// <returns>Devuelve un objeto con la informacion para usar en el select</returns>
        [Route("faculties/get")]
        public async Task<IActionResult> Faculties()
        {
            var result = await _facultyService.GetFacultiesSelect2ClientSide();
            return Ok(new
            {
                items = result
            });
        }
    }
}
