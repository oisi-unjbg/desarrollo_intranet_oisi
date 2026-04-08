using AKDEMIC.ENTITIES.Base;
using AKDEMIC.SERVICE.Services.VirtualDirectory.Interfaces;
using AKDEMIC.VIRTUALDIRECTORY.Controllers;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AKDEMIC.VIRTUALDIRECTORY.Areas.Portal.Controllers
{
    [Area("Portal")]
    [Route("directorio")]
    public class DirectoryController : BaseController
    {
        private readonly IDirectoryDependencyService _directoryDependencyService;

        public DirectoryController(IDirectoryDependencyService directoryDependencyService)
        {
            _directoryDependencyService = directoryDependencyService;
        }

        public IActionResult Index() => View();

        [HttpPost("get-people-in-charge")]
        public async Task<IActionResult> GetPeopleInChage(PaginationParameter paginationParameters, byte filterType, string searchValue)
        {
            var result = await _directoryDependencyService.GetPeopleInChargeToDirectory(paginationParameters,filterType,searchValue);
            return Ok(result);
        }
    }
}
