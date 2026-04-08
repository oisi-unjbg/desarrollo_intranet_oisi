using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Degree.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using System.IO;
using AKDEMIC.CORE.Options;
using Microsoft.Extensions.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using System.Collections.Generic;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.CORE.Structs;

namespace AKDEMIC.SERVER.Controllers
{
    [AllowAnonymous]
    public class JsonController : Controller
    {
        private readonly ICompanyTypeService _companyTypeService;
        private readonly ICompanySizeService _companySizeService;
        private readonly IEconomicActivityService _economicActivityService;
        private readonly ISectorService _sectorService;
        private readonly ISelect2Service _select2Service;
        private readonly IRoleService _roleService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public JsonController(
            UserManager<ApplicationUser> userManager,
            IOptions<CloudStorageCredentials> storageCredentials,
            ICompanyTypeService companyTypeService,
            ICompanySizeService companySizeService,
            IEconomicActivityService economicActivityService,
            ISectorService sectorService,
            ISelect2Service select2Service,
            IRoleService roleService
            )
        {

            _companyTypeService = companyTypeService;
            _storageCredentials = storageCredentials;
            _companySizeService = companySizeService;
            _economicActivityService = economicActivityService;
            _sectorService = sectorService;
            _select2Service = select2Service;
            _roleService = roleService;
        }

        [HttpGet("listar-tipos-empresas")]
        public async Task<IActionResult> GetEnterpriseTypes()
        {
            var result = await _companyTypeService.GetCompanyTypeSelect2();
            return Ok(result);
        }

        [HttpGet("listar-tamano-empresas")]
        public async Task<IActionResult> GetEnterprisesSizesAsync()
        {
            var result = await _companySizeService.GetCompanySizeSelect2();
            return Ok(result);
        }

        [HttpGet("listar-actividades-economicas")]
        public async Task<IActionResult> GetEconomicActivities()
        {
            var result = await _economicActivityService.GetClientSideSelect2();
            return Ok(result);
        }

        [HttpGet("listar-sectores")]
        public async Task<IActionResult> GetSectors()
        {
            var result = await _sectorService.GetSectorsSelect2V2();
            return Ok(result);
        }

        [HttpGet("get-roles")]
        public async Task<IActionResult> GetRolesSelect2()
        {
            var parameters = _select2Service.GetRequestParameters();
            var result = await _roleService.GetRolesSelect2(parameters, parameters.SearchTerm);
            return Ok(result);
        }

        /// <summary>
        /// Descarga imagenes del path donde se encuentren
        /// </summary>
        /// <param name="path">Path donde esta guardado la imagen</param>
        /// <returns>Retorna una imagen</returns>
        [AllowAnonymous]
        [HttpGet("documentos/{*path}")]
        public async Task DownloadDocument(string path)
        {
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                await storage.TryDownload(mem, "", path);

                // Download file
                var fileName = Path.GetFileName(path);
                var text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";

                if(Path.GetExtension(fileName) == ".svg")
                    HttpContext.Response.ContentType = "image/svg+xml";

                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

        /// <summary>
        /// Descarga imagenes del path donde se encuentren
        /// </summary>
        /// <param name="path">Path donde esta guardado la imagen</param>
        /// <returns>Retorna una imagen</returns>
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

                if (Path.GetExtension(fileName) == ".svg")
                    HttpContext.Response.ContentType = "image/svg+xml";

                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

    }
}
