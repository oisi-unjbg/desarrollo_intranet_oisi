using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Controllers
{
    [Authorize]
    [Route("carreras")]
    public class CareerController : BaseController
    {
        private readonly ICareerService _careerService;
        public CareerController(
            ICareerService careerService) : base()
        {
            _careerService = careerService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Route("2/get")]
        public async Task<IActionResult> GetCareers()
        {
            var result = await _careerService.GetCareers();

            return Ok(result);
        }
    }
}