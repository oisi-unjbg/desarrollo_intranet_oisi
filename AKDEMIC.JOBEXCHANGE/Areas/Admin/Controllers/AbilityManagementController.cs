using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.AbilityManagementViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/gestion-de-habilidades")]
    public class AbilityManagementController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IAbilityService _abilityService;
        private readonly IStudentAbilityService _studentAbilityService;
        private readonly IJobOfferAbilityService _jobOfferAbilityService;

        public AbilityManagementController(
            IDataTablesService dataTablesService,
            IAbilityService abilityService,
            IStudentAbilityService studentAbilityService,
            IJobOfferAbilityService jobOfferAbilityService
        ) : base()
        {
            _dataTablesService = dataTablesService;
            _abilityService = abilityService;
            _studentAbilityService = studentAbilityService;
            _jobOfferAbilityService = jobOfferAbilityService;
        }

        /// <summary>
        /// Obtiene la vista inicial de gestion de habilidades
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la vista inicial de las solicitudes para las nuevas habiliades
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("solicitudes")]
        public IActionResult Requests()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la lista de habilidades
        /// </summary>
        /// <param name="searchValue">Texto de bsuqueda</param>
        /// <param name="status">Estado de la habilidad</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-habilidades")]
        public async Task<IActionResult> GetAbilites(string searchValue, int status)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _abilityService.GetAbilityDatatable(sentParameters, status, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Guarda una nueva habilidad
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros de la nueva habilidad</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpPost("guardar-habilidades")]
        public async Task<IActionResult> SaveAbilities(AbilityViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest("Hubo un problema al momento de agregar la habilidad");
            }
            var newAbility = new Ability
            {
                Description = model.Description
            };
            await _abilityService.Insert(newAbility);
            return Ok();
        }

        /// <summary>
        /// Elimina la habilidad especificada
        /// </summary>
        /// <param name="id">Identificador de la habilidad</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpPost("eliminar-habilidad/{id}")]
        public async Task<IActionResult> DeleteAbility(Guid id)
        {
            if (id == null)
            {
                return BadRequest("La habilidad seleccionada no existe");
            }
            var ability = await _abilityService.Get(id);
            if (!await _jobOfferAbilityService.ExistByAbility(id) && !await _studentAbilityService.ExistByAbility(id))
            {
                await _abilityService.Delete(ability);
                return Ok();
            }
            else
            {
                return BadRequest("Existe data relacionada");
            }
        }

        /// <summary>
        /// Obtiene la habilidad especificada
        /// </summary>
        /// <param name="id">Identificador de la habilidad</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpGet("obtener-habilidad/{id}")]
        public async Task<IActionResult> GetAbility(Guid id)
        {
            if (id == null)
            {
                return BadRequest("La habilidad seleccionada no existe");
            }
            var ability = await _abilityService.Get(id);
            return Ok(ability);
        }

        /// <summary>
        /// Edita una habilidad
        /// </summary>
        /// <param name="model">Modelo de la habilidad con los parametros a editar</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpPost("editar-habilidad")]
        public async Task<IActionResult> EditAbility(AbilityViewModel model)
        {
            var ability = await _abilityService.Get(model.Id);
            ability.Description = model.Description;
            await _abilityService.Update(ability);
            return Ok();
        }

        /// <summary>
        /// Activa la habilidad 
        /// </summary>
        /// <param name="model">Modelo de la habilidad a editar</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpPost("cambiar-estado")]
        public async Task<IActionResult> ChangeStatusAbility(AbilityViewModel model)
        {
            var ability = await _abilityService.Get(model.Id);
            ability.Status = CORE.Helpers.ConstantHelpers.ABILITY_REQUESTS.ACTIVE;
            await _abilityService.Update(ability);
            return Ok();
        }

    }
}
