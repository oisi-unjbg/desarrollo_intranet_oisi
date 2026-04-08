using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Controllers
{
    [Authorize]
    [Route("departamentos")]
    public class DepartmentController : BaseController
    {
        private readonly IDepartmentService _departmentService;
        public DepartmentController(
            IDepartmentService departmentService) : base()
        {
            _departmentService = departmentService;
        }

        /// <summary>
        /// Retorna la lista de departamentos
        /// </summary>
        /// <returns>Objeto con la lista de departamentos</returns>
        [Route("2/get")]
        public async Task<IActionResult> GetDepartments()
        {
            var result = await _departmentService.GetDepartments();

            return Ok(result);
        }
    }
}
