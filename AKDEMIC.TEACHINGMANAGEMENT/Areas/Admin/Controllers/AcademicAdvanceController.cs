using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Model;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.TEACHERS + "," +
        ConstantHelpers.ROLES.DEAN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_COORDINATOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.MANAGEMENT_SUPPORT + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY)]
    [Area("Admin")]
    [Route("admin/avance-academico")]
    public class AcademicAdvanceController : BaseController
    {
        private readonly ICourseTypeService _courseTypeService;
        private readonly ICourseService _courseService;
        private readonly ISectionService _sectionService;
        private readonly ICourseTermService _courseTermService;
        private readonly IUnitActivityService _unitActivityService;
        private readonly ITeacherService _teacherService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly ICareerService _careerService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IFacultyService _facultyService;
        protected ReportSettings _reportSettings;

        public AcademicAdvanceController(
            UserManager<ApplicationUser> _userManager,
            ICourseTypeService courseTypeService,
            ICourseService courseService,
            ITermService termService,
            ISectionService sectionService,
            ICourseTermService courseTermService,
            IUnitActivityService unitActivityService,
            ITeacherService teacherService,
            ITeacherSectionService teacherSectionService,
            ICareerService careerService,
            IDataTablesService dataTablesService,
            IFacultyService facultyService,
            IOptionsSnapshot<ReportSettings> reportSettings
        ) : base(_userManager, termService)
        {
            _courseTypeService = courseTypeService;
            _courseService = courseService;
            _sectionService = sectionService;
            _courseTermService = courseTermService;
            _unitActivityService = unitActivityService;
            _teacherService = teacherService;
            _teacherSectionService = teacherSectionService;
            _careerService = careerService;
            _dataTablesService = dataTablesService;
            _facultyService = facultyService;
            _reportSettings = reportSettings.Value;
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

            return Ok(await _courseService.GetCoursesATemplate(term.Id, caid, type));
        }

        /// <summary>
        /// Obtener los cursos para ser usado en tablas
        /// </summary>
        /// <param name="careerId">Id de la carrera</param>
        /// <param name="search">palabra clave para su busqueda</param>
        /// <returns>Devuelve un objeto con la informacion para su uso en la tabla</returns>
        [HttpGet("courses/get/datatable")]
        public async Task<IActionResult> GetCoursesDatatable(Guid? careerId, Guid? termId ,string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _courseService.GetCoursesDatatable(parameters, careerId, null, null, null, search, User, termId);
            return Ok(result);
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

            var data = await _courseService.GetCoursesATemplate(term.Id, caid, type);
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
        /// <param name="courseId">Id del Curso</param>
        /// <returns>Devuelve la vista del curso</returns>
        [HttpGet("course/{courseId}/sections")]
        public async Task<IActionResult> Sections(Guid courseId)
        {
            var course = await _courseService.GetAsync(courseId);
            ViewBag.Course = course.FullName;
            return View();
        }

        /// <summary>
        /// Obtener las secciones de un curso 
        /// </summary>
        /// <param name="courseId">Id del curso</param>
        /// <param name="termId">Id del periodo</param>
        /// <returns>Devuelve un objeto con el listado de secciones</returns>
        [HttpGet("course/{courseId}/sections/get")]
        public async Task<IActionResult> ListSections(Guid courseId, Guid? termId)
        {
            if (!termId.HasValue)
            {
                var activeTerm = await _termService.GetActiveTerm();
                if(activeTerm != null)
                    termId = activeTerm.Id;
            }

            var courseTerm = await _courseTermService.GetByFilters(courseId, termId);
            if (courseTerm is null)
                return Ok(new List<object>());
            var result = await _sectionService.GetSectionsByCourseTermId(courseTerm.Id);
            return Ok(result);
        }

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

        /// <summary>
        /// Vista de avance académico por docente
        /// </summary>
        /// <returns></returns>
        [Route("teacher")]
        public IActionResult Teacher()
            => View();

        /// <summary>
        /// Listado de docentes
        /// </summary>
        /// <param name="academicDepartmentId">Id del departamento académico</param>
        /// <param name="searchvalue">palabra clave para busqueda</param>
        /// <returns>Devuelve un objeto para su uso en una tabla.</returns>
        [HttpGet("teachers/get")]
        public async Task<IActionResult> GetTeachers(Guid? academicDepartmentId, Guid? termId, string searchvalue)
        {
            if (academicDepartmentId == Guid.Empty)
                academicDepartmentId = null;

            if(!termId.HasValue || termId == Guid.Empty)
            {
                var termActive = await _termService.GetActiveTerm();
                if(termActive != null)
                {
                    termId = termActive.Id;
                }
            }

            var parameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetIntranetTeachersDatatable(parameters, academicDepartmentId, searchvalue, User, termId);
            return Ok(result);
        }

        /// <summary>
        /// Reporte consolidado de docentes
        /// </summary>
        /// <param name="academicDepartmentId">Id del departamento académico</param>
        /// <returns>Devuevle un excel</returns>
        [HttpGet("teachers/reporte")]
        public async Task<IActionResult> GetTeachersReport(Guid? academicDepartmentId)
        {
            var data = await _teacherService.GetTeachersModelA(null, null, academicDepartmentId,User);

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

            string fileName = "Avance academico - profesores.xlsx";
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
        /// <param name="termId">Id del periodo académico</param>
        /// <returns>Devuelve un objeto con la informacion para mostrar en la tabla</returns>
        [Route("teacher/{tid}/sections/get")]
        public async Task<IActionResult> ListTeacherSections(string tid,Guid? termId)
        {
            if (!termId.HasValue || termId == Guid.Empty)
            {
                var currentTerm = await _termService.GetActiveTerm();
                termId = currentTerm.Id;
            }
            var data = await _teacherSectionService.GetAllAsModelAByTeacherId(tid, termId);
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
            var result = await _careerService.GetCareerSelect2ClientSide(null, null, false, null, User);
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
