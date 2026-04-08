using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Areas.TutoringStudent.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TUTORING_STUDENT)]
    [Area("TutoringStudent")]
    [Route("tutorado/tutorias-finalizadas")]
    public class FinishedTutoringController : BaseController
    {
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly ITutoringSessionStudentService _tutoringSessionStudentService;

        public FinishedTutoringController(ITutoringStudentService tutoringStudentService,
            IUserService userService,
            IDataTablesService dataTablesService,
            ITutoringSessionStudentService tutoringSessionStudentService) : base(userService, dataTablesService)
        {
            _tutoringStudentService = tutoringStudentService;
            _tutoringSessionStudentService = tutoringSessionStudentService;
        }
        /// <summary>
        /// Obtiene la vista inicial de tutorias finalizadas
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();


        /// <summary>
        /// Obtiene una lista de las sesiones de tutoria finalizadas del estudiante logeado
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetFinishedTutoring(string search = null, Guid? termId = null)
        {
            var user = await GetCurrentUserAsync();
            var tutoringStudent = await _tutoringStudentService.GetByUserId(user.Id);

            var sentParameters = GetDatatableSentParameters();

            var result = await _tutoringSessionStudentService.GetTutoringSessionStudentsDatatableByStudent(sentParameters, tutoringStudent.StudentId, termId, search);

            return Ok(result);
        }
    }
}
