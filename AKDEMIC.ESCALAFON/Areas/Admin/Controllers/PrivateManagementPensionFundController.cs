using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Payroll;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.PrivateManagementPensionFund;
using AKDEMIC.ESCALAFON.Areas.SystemReport.ViewModels.ScaleReport;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Payroll.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spire.Xls;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/afiliadoras-sistema-de-pension-privado")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    public class PrivateManagementPensionFundController : BaseController
    {
        private readonly IPrivateManagementPensionFundService _privateManagementPensionFundService;

        public PrivateManagementPensionFundController(
            IDataTablesService dataTablesService,
            IPrivateManagementPensionFundService privateManagementPensionFundService
        ) : base(dataTablesService)
        {
            _privateManagementPensionFundService = privateManagementPensionFundService;
        }

        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene la tabla de las afiliadores de pension privadoo (AFP)
        /// </summary>
        /// <param name="searchValue">Texto para busqueda</param>
        /// <returns>Devuelve un objeto con la informacion para la tabla</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _privateManagementPensionFundService.GetPrivateManagementPensionDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Agrega una afiliadora de pension privado
        /// </summary>
        /// <param name="viewModel">Modelo de una afiliador de pension privado</param>
        /// <returns>Devuelve un ok o badrequest</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> Add(PrivateManagementPensionFundViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimName = viewModel.Name.Trim();

            if (await _privateManagementPensionFundService.AnyByName(trimName)) return BadRequest("El nombre de la AFP ya existe");

            var privateManagementPensionFund = new PrivateManagementPensionFund
            {
                Name = trimName,
                CommissionPercentage = viewModel.CommissionPercentage,
                AnnualCommissionPercentage = viewModel.AnnualCommissionPercentage,
                InsurancePercentage = viewModel.InsurancePercentage,
                ContributionPercentage = viewModel.ContributionPercentage,
                InsurableAmount = viewModel.InsurableAmount,
            };

            await _privateManagementPensionFundService.Insert(privateManagementPensionFund);

            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle de una afiliador de pension privado
        /// </summary>
        /// <param name="id">Identificador de la afiliadora de pension privado</param>
        /// <returns>Devuelve un ok o badrequest</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Get(Guid id)
        {
            var privateManagementPensionFund = await _privateManagementPensionFundService.Get(id);

            if (privateManagementPensionFund == null) return BadRequest("No se encontró la afiliadora de pensión privado");

            var result = new
            {
                privateManagementPensionFund.Id,
                privateManagementPensionFund.Name,
                privateManagementPensionFund.CommissionPercentage,
                privateManagementPensionFund.AnnualCommissionPercentage,
                privateManagementPensionFund.InsurancePercentage,
                privateManagementPensionFund.ContributionPercentage,
                privateManagementPensionFund.InsurableAmount,
            };

            return Ok(result);
        }

        /// <summary>
        /// Actualiza una afiliadora de pension privado
        /// </summary>
        /// <param name="viewModel">Modelo con los datos a actualizar de la AFP</param>
        /// <returns>devuelve un ok o badrequest</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(PrivateManagementPensionFundEditViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimName = viewModel.Name.Trim();

            if (await _privateManagementPensionFundService.AnyByName(trimName, viewModel.Id)) return BadRequest("El nombre de la AFP ya existe");

            var privateManagementPensionFund = await _privateManagementPensionFundService.Get(viewModel.Id);

            privateManagementPensionFund.Name = trimName;
            privateManagementPensionFund.CommissionPercentage = viewModel.CommissionPercentage;
            privateManagementPensionFund.AnnualCommissionPercentage = viewModel.AnnualCommissionPercentage;
            privateManagementPensionFund.InsurancePercentage = viewModel.InsurancePercentage;
            privateManagementPensionFund.ContributionPercentage = viewModel.ContributionPercentage;
            privateManagementPensionFund.InsurableAmount = viewModel.InsurableAmount;

            await _privateManagementPensionFundService.Update(privateManagementPensionFund);

            return Ok();
        }

        /// <summary>
        /// Elimina una afiliadora de pension privado
        /// </summary>
        /// <param name="id">Identificador de la afiliadora de pension privado</param>
        /// <returns>Devuelve un ok o badrequest</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var privateManagement = await _privateManagementPensionFundService.Get(id);
            if (privateManagement == null) return BadRequest("No se encontro la afiliador de pension privado");
            await _privateManagementPensionFundService.Delete(privateManagement);
            return Ok();
        }
    }
}
