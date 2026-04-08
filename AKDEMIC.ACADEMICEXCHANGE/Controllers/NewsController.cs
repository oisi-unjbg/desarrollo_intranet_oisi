using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AKDEMIC.ACADEMICEXCHANGE.Controllers
{
    [AllowAnonymous]
    [Route("noticias")]
    public class NewsController : BaseController
    {
        private readonly IAcademicExchangeNewsService _academicExchangeNewsService;

        public NewsController(IAcademicExchangeNewsService academicExchangeNewsService)
        {
            _academicExchangeNewsService = academicExchangeNewsService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get")]
        public async Task<IActionResult> News(int? page)
        {
            if (page == null)
                page = 0;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("es-ES");
            ViewBag.Page = page;

            var list = await _academicExchangeNewsService.GetAllServerSide(5,page.Value);
            var result = list.ToList();
            ViewBag.Total = await _academicExchangeNewsService.Count();
            return PartialView(result);
        }
    }
}
