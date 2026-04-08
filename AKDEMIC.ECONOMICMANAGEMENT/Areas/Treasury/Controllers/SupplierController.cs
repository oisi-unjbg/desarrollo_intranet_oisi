using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.SupplierViewModels;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.PROCUREMENTS_UNIT)]
    [Area("Treasury")]
    [Route("tesoreria/proveedores")]
    public class SupplierController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISelect2Service _select2Service;
        private readonly ISupplierService _supplierService;

        public SupplierController(
            IDataTablesService dataTablesService,
            ISelect2Service select2Service,
            ISupplierService supplierService)
        {
            _dataTablesService = dataTablesService;
            _select2Service = select2Service;
            _supplierService = supplierService;
        }
        /// <summary>
        /// Vista inicial de la gestión de proveedores
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de proveedores
        /// </summary>
        /// <param name="searchValue">Término a filtrar</param>
        /// <param name="userId">Id de usuario</param>
        /// <returns>Objeto con la lista de proveedores</returns>
        [Route("datatable/get")]
        public async Task<IActionResult> GetSuppliersDatatable(string searchValue, string userId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            DataTablesStructs.ReturnedData<Supplier> result;

            if (userId != null)
            {
                result = await _supplierService.GetSuppliersDatatableByUser(sentParameters, userId, searchValue);
            }
            else
            {
                result = await _supplierService.GetSuppliersDatatable(sentParameters, searchValue);
            }

            return Ok(result);
        }
        /// <summary>
        /// Retorna la información del proveedor seleccionado
        /// </summary>
        /// <param name="did">Id del proveedor</param>
        /// <returns>Objeto con la información del proveedor</returns>
        [Route("{did}/get")]
        public async Task<IActionResult> GetSupplier(Guid did)
        {
            var result = await _supplierService.Get(did);

            return Ok(result);
        }
        /// <summary>
        /// Método para crear un nuevo proveedor
        /// </summary>
        /// <param name="model">Modelo del nuevo proveedor</param>
        /// <returns>Código de estado HTTP</returns>
        [Route("crear/post")]
        [HttpPost]
        public async Task<IActionResult> CreateSupplier(SupplierViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var supplierAny = await _supplierService.AnySupplierByName(model.Name, model.RUC);

            if (supplierAny)
            {
                return BadRequest("El nombre del proveedor ya existe");
            }

            var supplier = new Supplier
            {
                UserId = model.UserId,
                Name = model.Name,
                RUC = model.RUC,
                Address = model.Address,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                State = model.State,
                SupplierCategoryId = model.SupplierCategoryId
            };

            await _supplierService.Insert(supplier);

            return Ok();
        }
        /// <summary>
        /// Método para actualizar la información de un proveedor
        /// </summary>
        /// <param name="model">Modelo con datos actualizados del proveedor</param>
        /// <returns>Código de estado HTTP</returns>
        [Route("editar/post")]
        [HttpPost]
        public async Task<IActionResult> UpdateSupplier(SupplierViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var supplier = await _supplierService.Get(model.Id);
            var supplierAny = await _supplierService.AnySupplierByNameDistint(model.Name, model.RUC, model.Id);

            if (supplierAny)
            {
                return BadRequest("El proveedor ya existe");
            }

            supplier.UserId = model.UserId;
            supplier.Name = model.Name;
            supplier.RUC = model.RUC;
            supplier.Address = model.Address;
            supplier.PhoneNumber = model.PhoneNumber;
            supplier.Email = model.Email;
            supplier.State = model.State;
            supplier.SupplierCategoryId = model.SupplierCategoryId;

            await _supplierService.Update(supplier);

            return Ok();
        }
        /// <summary>
        /// Método para eliminar un proveedor de la base de datos
        /// </summary>
        /// <param name="model">Modelo con datos del proveedor</param>
        /// <returns>Código de estado HTTP</returns>
        [Route("eliminar/post")]
        [HttpPost]
        public async Task<IActionResult> DeleteSupplier(SupplierViewModel model)
        {
            var supplier = await _supplierService.Get(model.Id);

            await _supplierService.Delete(supplier);

            return Ok();
        }
    }
}
