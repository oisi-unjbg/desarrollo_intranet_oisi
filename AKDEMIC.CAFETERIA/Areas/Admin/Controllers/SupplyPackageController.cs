using System;
using System.Threading.Tasks;
using AKDEMIC.CAFETERIA.Areas.Admin.Models.SupplyPackage;
using AKDEMIC.CAFETERIA.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.CAFETERIA_ADMIN)]
    [Area("Admin")]
    [Route("admin/gestion-de-paquetes")]
    public class SupplyPackageController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISupplyPackageService _supplyPackageService;

        public SupplyPackageController(
            IDataTablesService dataTablesService,
            ISupplyPackageService supplyPackageService
        ) : base()
        {
            _dataTablesService = dataTablesService;
            _supplyPackageService = supplyPackageService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("obtener-paquetes")]
        public async Task<IActionResult> GetSupplyPackages(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _supplyPackageService.GetSupplyPackages(sentParameters, searchValue);

            return Ok(result);
        }

        [HttpPost("guardar-paquete")]
        public async Task<IActionResult> SaveSupplyPackage(SupplyPackageViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest("Hubo un problema al momento de agregar el paquete");
            }
            var newSupplyPackage = new SupplyPackage
            {
                Name = model.Name
            };
            await _supplyPackageService.Insert(newSupplyPackage);
            return Ok();
        }

        [HttpPost("eliminar-paquete/{id}")]
        public async Task<IActionResult> DeleteSupplyPackage(Guid id)
        {
            if (id == null)
            {
                return BadRequest("El paquete seleccionada no existe");
            }
            var ability = await _supplyPackageService.Get(id);
            await _supplyPackageService.Delete(ability);
            return Ok();
        }

        [HttpGet("obtener-paquete/{id}")]
        public async Task<IActionResult> GetSupplyPackage(Guid id)
        {
            if (id == null)
            {
                return BadRequest("El paquete seleccionado no existe");
            }
            var ability = await _supplyPackageService.Get(id);
            return Ok(ability);
        }

        [HttpPost("editar-paquete")]
        public async Task<IActionResult> EditSupplyPackage(SupplyPackageViewModel model)
        {
            var supplyPackageEntity = await _supplyPackageService.Get(model.Id);
            supplyPackageEntity.Name = model.Name;
            await _supplyPackageService.Update(supplyPackageEntity);
            return Ok();
        }

    }
}