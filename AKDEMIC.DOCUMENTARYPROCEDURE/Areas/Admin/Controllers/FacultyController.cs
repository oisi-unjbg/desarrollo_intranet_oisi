using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.CORE.Services;
using System;
using System.Linq;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    [Route("admin/facultades")]
    public class FacultyController : Controller
    {
        private readonly ISelect2Service _select2Service;
        private readonly IFacultyService _facultyService;

        public FacultyController(ISelect2Service select2Service, IFacultyService facultyService)
        {
            _select2Service = select2Service;
            _facultyService = facultyService;
        }

        /// <summary>
        /// Obtiene el listado de facultades
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [Route("get")]
        public async Task<IActionResult> GetFaculties()
        {
            var result = await _facultyService.GetAll();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de facultades para ser usado en select
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [Route("get2")]
        public async Task<IActionResult> GetFaculties2()
        {
            var data = await _facultyService.GetAll();

            var result = data.Select(x => new
            {
                id = x.Id,
                name = x.Name
            }).ToList();

            result.Insert(0, new { id = new Guid(), name = "---" });
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de facultades para ser usado en select2
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un Ok</returns>
        [Route("select2/get")]
        public async Task<IActionResult> GetFacultiesSelect2(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _facultyService.GetFacultiesSelect2(requestParameters, searchValue ?? requestParameters.SearchTerm);

            return Ok(result);
        }
    }
}
