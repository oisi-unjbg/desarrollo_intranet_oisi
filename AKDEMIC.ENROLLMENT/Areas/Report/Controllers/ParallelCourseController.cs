using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles = 
        ConstantHelpers.ROLES.SUPERADMIN + "," + 
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.ADMINISTRATIVE_ASSISTANT + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.VICERRECTOR)]
    [Area("Report")]
    [Route("reporte/alumnos-cursos-paralelos")]
    public class ParallelCourseController : BaseController
    {
        private readonly IStudentSectionService _studentSectionService;

        public ParallelCourseController(IDataTablesService dataTablesService, ITermService termService, IStudentSectionService studentSectionService) : base(dataTablesService)
        {
            _studentSectionService = studentSectionService;
            _termService = termService;
        }
        /// <summary>
        /// Retorna la vista inicial del reporte de alumnos matriculados en cursos paralelos
        /// </summary>
        /// <returns>Vista inicial del reporte de matriculados en cursos paralelos</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de alumnos matriculados en cursos paralelos en el periodo indicado
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="facultyId">Id de facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Objeto con la lista de alumnos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid termId, Guid facultyId, Guid careerId)
        {
            if (termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null) await _termService.GetLastTerm();
                termId = term.Id;
            }

            var result = await _studentSectionService.GetStudentsWithParallelCoursesDatatable(termId, facultyId, careerId, User);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de cursos paralelos matriculados de un estudiante
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="studentId">Id del estudiante</param>
        /// <returns>Lista de cursos paralelos del estudiante</returns>
        [HttpGet("cursos/get")]
        public async Task<IActionResult> GetCourses(Guid termId, Guid studentId)
        {
            if (termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null) await _termService.GetLastTerm();
                termId = term.Id;
            }

            var result = await _studentSectionService.GetStudentParallelCoursesDatatable(termId, studentId);
            return Ok(result);
        }
    }
}
