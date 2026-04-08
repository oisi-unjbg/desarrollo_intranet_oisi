using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Controllers
{
    [Authorize]
    [Route("provincias")]
    public class ProvinceController : BaseController
    {
        private readonly IProvinceService _provinceService;
        public ProvinceController(
            IProvinceService provinceService) : base()
        {
            _provinceService = provinceService;
        }

        /// <summary>
        /// Retorna la lista de provincias
        /// </summary>
        /// <returns>Objeto con la lista de provincias</returns>
        [Route("get")]
        public async Task<IActionResult> GetProvinces()
        {
            var result = await _provinceService.GetProvinces();

            return Ok(result);
        }
    }
}
