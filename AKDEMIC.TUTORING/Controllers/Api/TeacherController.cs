using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Controllers.Api
{
    [Route("api/profesores")]
    [Authorize]
    public class TeacherController : Controller
    {
        private readonly ITeacherService _teacherService;
        private readonly ISelect2Service _select2Service;

        public TeacherController(ITeacherService teacherService,
            ISelect2Service select2Service)
        {
            _teacherService = teacherService;
            _select2Service = select2Service;
        }

        /// <summary>
        /// Obtiene la lista de docentes
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _teacherService.GetAllAsSelect2ClientSide();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene la lista de docentes según filtros
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="page">Pagina</param>
        /// <param name="type">Tipo de request</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("select2/get")]
        public async Task<IActionResult> GetSelect2(string search)
        {
            var parameter = _select2Service.GetRequestParameters();
            var result = await _teacherService.GetTutoringTeachersSelect2(parameter, search);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los docentes por filtro
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="page">Pagina</param>
        /// <param name="type">Tipo de request</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("carga-academica/select2/get")]
        public async Task<IActionResult> GetTeacherByCareer(string search, int page, string type)
        {

            var parameter = _select2Service.GetRequestParameters();
            var result = await _teacherService.GetTeachersByCareerSelect2(parameter, search, null);

            return Ok(result);
        }

        [HttpGet("departamento-academico/{id}/select2/get")]
        public async Task<IActionResult> GetTeacherByAcademicDepartment(string search, int page, string type, Guid? id = null)
        {
            var parameter = _select2Service.GetRequestParameters();
            var result = await _teacherService.GetTeachersByAcademicDepartmentSelect2(parameter, id, search, null);

            return Ok(result);
        }
    }
}
