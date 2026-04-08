using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.DirectedCourseViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles = 
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.ADMINISTRATIVE_ASSISTANT + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.VICERRECTOR)]
    [Area("Report")]
    [Route("reporte/cruces-horario")]
    public class StudentsWithTimeCrossingController : BaseController
    {
        private readonly ISectionService _sectionService;

        public StudentsWithTimeCrossingController(
            IDataTablesService dataTablesService,
            ISectionService sectionService
            ) : base(dataTablesService)
        {
            _sectionService = sectionService;
        }
        /// <summary>
        /// Vista inicial del reporte de estudiantes matriculados en cursos con cruce de horario
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de estudiantes con cruce de horario y filtrados según los parámetros del usuario
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="courseId">Id del curso</param>
        /// <param name="search">Término a filtrar en estudiantes</param>
        /// <returns>Objeto con la lista de estudiantes</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetStudents(Guid? termId, Guid? careerId, Guid? facultyId, Guid? courseId, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _sectionService.GetStudentsWithTimeCrossingDataTable(sentParameters, termId, careerId, facultyId, courseId, search, User);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de cursos que presentan cruce de horario para el estudiante indicado
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns>Objeto con la lista de cursos</returns>
        [HttpGet("cursos")]
        public async Task<IActionResult> GetHistory(Guid id, Guid termId)
        {
            var result = await _sectionService.GetTimeCrossingCoursesByStudent(id, termId);
            return Ok(result);
        }
    }
}
