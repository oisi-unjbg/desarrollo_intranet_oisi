using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.ConceptDistributionViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/distribucion-conceptos")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.INCOMES)]
    public class ConceptDistributionController : BaseController
    {
        private readonly IConceptDistributionService _conceptDistributionService;
        private readonly IConceptDistributionDetailService _conceptDistributionDetailService;

        public ConceptDistributionController(
            IDataTablesService dataTablesService,
            IConceptDistributionService conceptDistributionService,
            IConceptDistributionDetailService conceptDistributionDetailService
        ) : base(dataTablesService)
        {
            _conceptDistributionService = conceptDistributionService;
            _conceptDistributionDetailService = conceptDistributionDetailService;
        }
        /// <summary>
        /// Vista inicial de la gestion de distribucion de ingresos de conceptos
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de distribuciones de ingresos
        /// </summary>
        /// <returns>Objeto con la lista de distribuciones</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetConceptDistributionDatatable()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _conceptDistributionService.GetConceptDistributionDatatable(sentParameters);
            return Ok(result);
        }
        /// <summary>
        /// Método para crear una nueva distribución de ingresos
        /// </summary>
        /// <param name="viewModel">Modelo con los datos de la nueva distribución</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> AddConceptDistribution(ConceptDistributionViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest();

            var conceptDistribution = new ConceptDistribution
            {
                Name = viewModel.Name,
                ConceptDistributionDetails = new List<ConceptDistributionDetail>()
            };

            if (viewModel.Distributions == null || viewModel.Distributions.Count < 1)
                return BadRequest("Debe existir más de una dependencia para realizar una distribución");

            var TotalWeight = viewModel.Distributions.DefaultIfEmpty().Sum(x => x.Weight) + viewModel.FirstWeight;

            var allValue = viewModel.Distributions.Count();
            var uniqueValue = viewModel.Distributions.Select(x => x.DependencyId).Distinct().Count();

            if (allValue != uniqueValue)
                return BadRequest("Las dependencias no se deben repetir");

            if (TotalWeight != 100)
                return BadRequest("La suma de los pesos de las distribuciones debe ser 100");



            //El primer DistributionDetail
            conceptDistribution.ConceptDistributionDetails.Add(new ConceptDistributionDetail
            {
                DependencyId = null,
                IsUnit = true,
                Weight = viewModel.FirstWeight
            });

            foreach(var distribution in viewModel.Distributions)
            {
                conceptDistribution.ConceptDistributionDetails.Add(new ConceptDistributionDetail
                {
                    DependencyId = distribution.DependencyId,
                    Weight = distribution.Weight,
                    IsUnit = false
                });
            }

            await _conceptDistributionService.Insert(conceptDistribution);
            return Ok();
        }
        /// <summary>
        /// Método para editar una distribución de ingresos
        /// </summary>
        /// <param name="viewModel">Modelo con los nuevos datos de la distribución</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> EditConceptDistribution(EditConceptDistributionViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest();

            if (viewModel.Distributions == null || viewModel.Distributions.Count < 1)
                return BadRequest("Debe existir mas de una dependencia para realizar una distribucion");

            var allValue = viewModel.Distributions.Count();
            var uniqueValue = viewModel.Distributions.Select(x => x.DependencyId).Distinct().Count();

            if (allValue != uniqueValue)
                return BadRequest("Las dependencias no se deben repetir");

            var TotalWeight = viewModel.Distributions.DefaultIfEmpty().Sum(x => x.Weight) + viewModel.FirstWeight;

            if (TotalWeight != 100)
                return BadRequest("La suma de los pesos de las distribuciones debe ser 100");

            var conceptDistribution = await _conceptDistributionService.GetWithIncludes(viewModel.Id);

            var originalDistributionDetail = conceptDistribution.ConceptDistributionDetails
                .Where(x => !x.IsUnit)
                .Select(x => new ConceptDistributionDependencyViewModel
                {
                    DependencyId = x.DependencyId.Value,
                    Weight = x.Weight
                }).ToList();

            var detailNotChanged = originalDistributionDetail.All(x => viewModel.Distributions.Any(y => y.DependencyId == x.DependencyId && y.Weight == x.Weight));

            //Si el detalle NO cambia , seria true
            if (!detailNotChanged) //En caso de que sea FALSE
            {
                //Validar que no existan pagos con esta distribucion
                var hasPayment = await _conceptDistributionService.HasPayments(viewModel.Id);
                if (hasPayment) return BadRequest("No se puede cambiar la distribución por existe o existieron pagos relacionados");
            }

            conceptDistribution.Name = viewModel.Name;
            (conceptDistribution.ConceptDistributionDetails.Where(x => x.IsUnit).FirstOrDefault()).Weight = viewModel.FirstWeight;

            var conceptDistributionDetailNotUnit = conceptDistribution.ConceptDistributionDetails.Where(x => !x.IsUnit).ToList();

            _conceptDistributionDetailService.RemoveRange(conceptDistributionDetailNotUnit);

            foreach (var distribution in viewModel.Distributions)
            {
                conceptDistribution.ConceptDistributionDetails.Add(new ConceptDistributionDetail
                {
                    DependencyId = distribution.DependencyId,
                    Weight = distribution.Weight
                });
            }

            await _conceptDistributionService.Update(conceptDistribution);
            return Ok();
        }
        /// <summary>
        /// Retorna la información de la distribución de ingresos seleccionada
        /// </summary>
        /// <param name="id">Id de la distribución de ingresos</param>
        /// <returns>Objeto con los datos de la distribución de ingresos</returns>
        [HttpGet("{id}/detail")]
        public async Task<IActionResult> DetailConceptDistribution(Guid id)
        {
            //ConceptDistribution id
            var conceptDistribution = await _conceptDistributionService.GetWithIncludes(id);

            var viewModel = new EditConceptDistributionViewModel
            {
                Id = conceptDistribution.Id,
                Name = conceptDistribution.Name,
                FirstWeight = conceptDistribution.ConceptDistributionDetails.Where(x => x.IsUnit).Select(x => x.Weight).FirstOrDefault(),
                Distributions = conceptDistribution.ConceptDistributionDetails
                        .Where(x => !x.IsUnit)
                        .Select(x => new ConceptDistributionDependencyViewModel
                        {
                            DependencyId = x.DependencyId.Value,
                            Weight = x.Weight
                        })
                        .ToList()
            };

            return Ok(viewModel);
        }
        /// <summary>
        /// Método para eliminar una distribución de ingresos. Se valida´rá que no existan pagos realizados bajo esta distribución.
        /// </summary>
        /// <param name="id">Id de la distribución de ingresos</param>
        /// <returns></returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            //Validar que no existan pagos con esta distribucion
            var hasPayment = await _conceptDistributionService.HasPayments(id);
            if (hasPayment) return BadRequest("No se puede cambiar la distribución por existe o existieron pagos relacionados");
            await _conceptDistributionService.DeleteById(id);
            return Ok();
        }
    }
}
