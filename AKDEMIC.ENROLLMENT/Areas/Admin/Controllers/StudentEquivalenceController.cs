using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.ENROLLMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.CORE.Services;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    [Route("admin/equivalencia-alumnos")]
    public class StudentEquivalenceController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly IAcademicHistoryService _academicHistoryService;
        private readonly ICurriculumService _curriculumService;
        private readonly IDataTablesService _dataTablesService;
        private readonly ICourseEquivalenceService _courseEquivalenceService;

        public StudentEquivalenceController(
            IStudentService studentService,
            IAcademicHistoryService academicHistoryService,
            ICurriculumService curriculumService,
            IDataTablesService dataTablesService,
            ICourseEquivalenceService courseEquivalenceService
            ) : base()
        {
            _studentService = studentService;
            _academicHistoryService = academicHistoryService;
            _curriculumService = curriculumService;
            _dataTablesService = dataTablesService;
            _courseEquivalenceService = courseEquivalenceService;
        }
        /// <summary>
        /// Retorna la vista inicial de la página de equivalencia de estudiantes
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista completa de estudiantes a mostrar en la tabla
        /// </summary>
        /// <param name="searchValue">Término a buscar en códigos y nombres</param>
        /// <returns>Objeto con la lista de estudiantes</returns>
        [HttpGet("alumnos")]
        public async Task<IActionResult> GetStudents(string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentsDatatable(parameters, searchValue);
            return Ok(result);
        }
        /// <summary>
        /// Método para convalidar los cursos del plan del estudiante y pasarlo al siguiente plan de estudios
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("alumnos/post")]
        public async Task<IActionResult> UpdateStudentCurriculum(Guid id)
        {
            var termId = await GetActiveTermId();
            if (!termId.HasValue) return BadRequest();

            var student = await _studentService.Get(id);

            var activeCurriculumId = await _curriculumService.GetActiveByCareer(student.CareerId);

            while (student.CurriculumId != activeCurriculumId.Id)
            {
                var academicHistories = await _academicHistoryService.GetApprovedByStudentId(student.Id);

                var courseEquivalences = await _courseEquivalenceService.GetByCurriculumId(student.CurriculumId);

                if (courseEquivalences.Any())
                {
                    var coursesToConvalidate = courseEquivalences.Where(x => academicHistories.Any(y => y.CourseId == x.OldAcademicYearCourse.CourseId)).ToList();

                    var newAcademicHistories = new List<AcademicHistory>();

                    foreach (var item in coursesToConvalidate)
                    {
                        var academicHistory = new AcademicHistory
                        {
                            CourseId = item.NewAcademicYearCourse.CourseId,
                            Approved = true,
                            Validated = true,
                            TermId = termId.Value,
                            //Observations = $"Convalidado por llevar el curso {history.Course.Code}",
                            Observations = $"Convalidado por llevar los cursos correspondientes de la malla anterior",
                            StudentId = student.Id,
                            Try = 1,
                            Type = CORE.Helpers.ConstantHelpers.AcademicHistory.Types.REGULAR,
                            Grade = 0,
                            CurriculumId = student.CurriculumId
                        };

                        newAcademicHistories.Add(academicHistory);
                    }
                    await _academicHistoryService.AddRange(newAcademicHistories);
                }
                var newCurriculumId = await _courseEquivalenceService.GetNewCurriculumId(courseEquivalences.First().Id);

                student.CurriculumId = newCurriculumId;

                await _studentService.Update(student);
            }

            return Ok();
        }
    }
}
