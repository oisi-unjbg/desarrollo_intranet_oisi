using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Controllers
{
    [Authorize]
    [Route("distritos")]
    public class DistrictController : BaseController
    {
        private readonly IDistrictService _districtService;
        public DistrictController(
            IDistrictService districtService) : base()
        {
            _districtService = districtService;
        }

        /// <summary>
        /// Retorna la lista de distritos
        /// </summary>
        /// <returns>Objeto con la lista de distritos</returns>
        [Route("get")]
        public async Task<IActionResult> GetDistricts()
        {
            var result = await _districtService.GetDistricts();

            return Ok(result);
        }
    }
}
