using System;
using System.Threading.Tasks;
using AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.Equipment;
using AKDEMIC.COMPUTERSMANAGEMENT.Controllers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.ComputersManagement;
using AKDEMIC.SERVICE.Services.ComputerManagement.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.COMPUTER_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/otros-equipos")]
    public class EquipmentController : BaseController
    {
        private readonly IEquipmentService _equipmentService;
        private readonly IDependencyService _dependencyService;

        public EquipmentController(
            IDataTablesService dataTablesService,
            IEquipmentService equipmentService,
            IDependencyService dependencyService
        ) : base(dataTablesService)
        {
            _equipmentService = equipmentService;
            _dependencyService = dependencyService;
        }

        public IActionResult Index() => View();

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetEquipments(string searchValue,Guid? dependencyId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _equipmentService.GetEquipmentDatatable(sentParameters, searchValue, dependencyId);
            return Ok(result);
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> GetEquipmentDetail(Guid id)
        {
            var equipment = await _equipmentService.Get(id);
            var result = new
            {
                equipment.Id,
                equipment.Model,
                equipment.Brand,
                equipment.Name,
                PurchaseDate = equipment.PurchaseDate.ToLocalDateFormat(),
                equipment.YearModel,
                equipment.EquipmentTypeId,
                equipment.StateId,
                equipment.PersonalId,
                equipment.DependencyId,
            };

            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> AddEquipment(EquipmentViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Ocurrio un error");

            var purchaseDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.PurchaseDate);

            var equipment = new Equipment
            {
                YearModel = viewModel.YearModel,
                Model = viewModel.Model,             
                Name = viewModel.Name,
                Brand = viewModel.Brand,
                StateId = viewModel.StateId,
                PersonalId = viewModel.PersonalId,
                PurchaseDate = purchaseDate,
                RegistDate = DateTime.UtcNow,
                DependencyId = viewModel.DependencyId,
                EquipmentTypeId = viewModel.EquipmentTypeId
            };

            await _equipmentService.Insert(equipment);

            return Ok();
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateEquipment(EquipmentViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Ocurrio un error");

            var equipment = await _equipmentService.Get(viewModel.Id);

            var purchaseDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.PurchaseDate);

            equipment.YearModel = viewModel.YearModel;
            equipment.Name = viewModel.Name;
            equipment.Model = viewModel.Model;
            equipment.Brand = viewModel.Brand;
            equipment.StateId = viewModel.StateId;
            equipment.PersonalId = viewModel.PersonalId;
            equipment.PurchaseDate = purchaseDate;
            equipment.DependencyId = viewModel.DependencyId;
            equipment.EquipmentTypeId = viewModel.EquipmentTypeId;

            await _equipmentService.Update(equipment);

            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteEquipment(Guid id)
        {
            var equipment = await _equipmentService.Get(id);
            await _equipmentService.Delete(equipment);
            return Ok();
        }
    }
}