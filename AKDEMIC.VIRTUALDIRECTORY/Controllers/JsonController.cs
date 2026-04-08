using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using static AKDEMIC.CORE.Helpers.ConstantHelpers.VirtualDirectory;

namespace AKDEMIC.VIRTUALDIRECTORY.Controllers
{
    [Authorize]
    public class JsonController : BaseController
    {
        private readonly IDependencyService _dependencyService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public JsonController(IDependencyService dependencyService, IOptions<CloudStorageCredentials> storageCredentials) 
        {
            _dependencyService = dependencyService;
            _storageCredentials = storageCredentials;
        }

        [HttpGet("dependencies/get")]
        public async Task<IActionResult> GetDependencies()
        {
            var result = await _dependencyService.GetAllAsSelect2ClientSide();
            return Ok(new { items = result });
        }

        [HttpGet("directorycharges/get")]
        public IActionResult GetCharges()
        {
            var result = DirectoryDependency.Charge
                                .VALUES.Select(x => new
                                {
                                    id = x.Key,
                                    text = x.Value
                                }).ToList();


            return Ok(new { items = result });
        }

        [HttpGet("informationtype/get")]
        public IActionResult GetInformationTypes()
        {
            var result = InstitutionalInformation.Type
                    .VALUES.Select(x => new
                    {
                        id = x.Key,
                        text = x.Value
                    }).ToList();

            return Ok(new { items = result });
        }

        [AllowAnonymous]
        [HttpGet("imagenes/{*path}")]
        public async Task DownloadImage(string path)
        {
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                await storage.TryDownload(mem, "", path);

                // Download file
                var fileName = Path.GetFileName(path);
                var text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                mem.CopyTo(HttpContext.Response.Body);
            }
        }

    }
}