using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.COMPUTERSMANAGEMENT.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.ComputerManagement.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Controllers
{
    [Authorize]
    public class JsonController : BaseController
    {
        private readonly IDependencyService _dependencyService;
        private readonly ISelect2Service _select2Service;
        private readonly IEquipmentTypeService _equipmentTypeService;
        private readonly IComputerStateService _computerStateService;
        private readonly IComputerTypeService _computerTypeService;
        private readonly IHardwareTypeService _hardwareTypeService;
        private readonly ISoftwareTypeService _softwareTypeService;
        private readonly ISoftwareSubTypeService _softwareSubTypeService;
        private readonly IUserService _userService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IComputerSupplierService _computerSupplierService;
        private readonly IComputerConditionFileService _computerConditionFileService;
        private readonly AkdemicContext _context;

        public JsonController(
            IDependencyService dependencyService,
            IEquipmentTypeService equipmentTypeService,
            ISelect2Service select2Service,
            IHardwareTypeService hardwareTypeService,
            IUserService userService,
            IComputerSupplierService computerSupplierService,
            IComputerStateService computerStateService,
            IComputerTypeService computerTypeService,
            ISoftwareTypeService softwareTypeService,
            ISoftwareSubTypeService softwareSubTypeService,
            IComputerConditionFileService computerConditionFileService,
            IOptions<CloudStorageCredentials> storageCredentials,
            AkdemicContext context
        ) : base()
        {
            _dependencyService = dependencyService;
            _equipmentTypeService = equipmentTypeService;
            _select2Service = select2Service;
            _userService = userService;
            _computerSupplierService = computerSupplierService;
            _computerStateService = computerStateService;
            _computerTypeService = computerTypeService;
            _softwareTypeService = softwareTypeService;
            _softwareSubTypeService = softwareSubTypeService;
            _computerConditionFileService = computerConditionFileService;
            _hardwareTypeService = hardwareTypeService;
            _storageCredentials = storageCredentials;
            _context = context;
        }

        [HttpGet("equipos/estados/get")]
        public async Task<IActionResult> GetEquipmentStates()
        {
            var result = await _context.ComputerState
                .Select(x => new
                {
                    x.Id,
                    Text = x.Name
                })
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("hardwares/tipos/get")]
        public async Task<IActionResult> GetHardwareTypes()
        {
            var query = await _hardwareTypeService.GetAll();

            var result = query
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();

            return Ok(result);
        }

        [HttpGet("dependencias/get")]
        public async Task<IActionResult> GetDependencies()
        {
            var query = await _dependencyService.GetAll();

            var result = query
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Acronym + " - " + x.Name
                }).ToList();

            return Ok(result);
        }

        [HttpGet("proveedores-computadoras/get")]
        public async Task<IActionResult> GetComputerSuppliers()
        {
            var query = await _computerSupplierService.GetAll();

            var result = query
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();

            return Ok(result);
        }

        [HttpGet("estados-computadoras/get")]
        public async Task<IActionResult> GetComputerStates()
        {
            var query = await _computerStateService.GetAll();

            var result = query
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();

            return Ok(result);
        }

        [HttpGet("tipos-computadoras/get")]
        public async Task<IActionResult> GetComputerTypesGet()
        {
            var query = await _computerTypeService.GetAll();

            var result = query
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();

            return Ok(result);
        }

        [HttpGet("tipos-software/get")]
        public async Task<IActionResult> GetSoftwareTypes()
        {
            var query = await _softwareTypeService.GetAll();

            var result = query
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();

            return Ok(result);
        }

        [HttpGet("subtipos-software/{id}/get")]
        public async Task<IActionResult> GetSoftwareSubTypes(Guid id)
        {
            var query = await _softwareSubTypeService.GetAll();

            var result = query
                .Where(x => x.TypeId == id)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();

            return Ok(result);
        }

        [HttpGet("personal-worker/get")]
        public async Task<IActionResult> GetPersonalComputer(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _userService.GetUsersByRoleNameSelect2(requestParameters, ConstantHelpers.ROLES.ESCALAFON_ADMIN, searchValue);
            return Ok(result.Results);
        }

        [HttpGet("equipos/tipos/get")]
        public async Task<IActionResult> GetEquipmentTypes()
        {
            var query = await _equipmentTypeService.GetAll();

            var result = query
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();

            return Ok(result);
        }

        [HttpGet("computadoras/tipos/get")]
        public async Task<IActionResult> GetComputerTypes()
        {
            var data = await _computerTypeService.GetAll();
            var result = data
                .Select(x => new
                {
                    Id = x.Id,
                    Text = x.Name
                })
                .ToList();

            //var result = ConstantHelpers.CURRENT_COMPUTERS_TYPES
            //        .VALUES.Select(x => new
            //        {
            //            id = x.Key,
            //            text = x.Value
            //        }).ToList();

            return Ok(result);
        }

        [HttpGet("usuarios-por-rol/get")]
        public async Task<IActionResult> GetStudentsv2(Guid? selectedId, string searchValue)
        {
            string roleName = null; //En caso de usar rols
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _userService.GetUsersByRoleNameSelect2(requestParameters, roleName, searchValue);
            return Ok(result);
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

        #region -- DOWNLOAD --

        [HttpGet("descargar/computadoras/condiciones/archivos/{id}")]
        public async Task DonwloadComputerConditionFile(Guid id)
        {
            var conditionFile = await _computerConditionFileService.Get(id);
            var file = conditionFile.FileUrl;
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileName = file;
                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.SCHOLARSHIPS_FILES, fileName);

                // Download file
                var text = $"attachment;filename=\"{fileName}\"";
                Response.Cookies.Append("fileDownload", "true", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddSeconds(5) });
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                mem.CopyTo(HttpContext.Response.Body);
            }
        }


        #endregion


    }
}
