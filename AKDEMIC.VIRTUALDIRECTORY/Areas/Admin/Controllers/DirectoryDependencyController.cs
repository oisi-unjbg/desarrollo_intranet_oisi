using System;
using System.Threading.Tasks;
using AKDEMIC.VIRTUALDIRECTORY.Helpers;
using AKDEMIC.ENTITIES.Models.VirtualDirectory;
using AKDEMIC.VIRTUALDIRECTORY.Areas.Admin.Models.DirectoryDependencyViewModels;
using AKDEMIC.VIRTUALDIRECTORY.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.VirtualDirectory.Interfaces;

namespace AKDEMIC.VIRTUALDIRECTORY.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN+","+ ConstantHelpers.ROLES.VIRTUAL_DIRECTORY_ADMIN)]
    [Area("Admin")]
    [Route("admin/directorio-area")]
    public class DirectoryDependencyController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IDependencyService _dependencyService;
        private readonly IDirectoryDependencyService _directoryDependencyService;

        public DirectoryDependencyController(IDataTablesService dataTablesService, 
            IDependencyService dependencyService, IDirectoryDependencyService directoryDependencyService) : base()
        {
            _dataTablesService = dataTablesService;
            _dependencyService = dependencyService;
            _directoryDependencyService = directoryDependencyService;
        }

        public IActionResult Index() => View();

        /// <summary>
        /// Retorna la lista completa de areas registradas
        /// </summary>
        /// <returns>Lista mostrada en el datatable</returns>
        [Route("get")]
        public async Task<IActionResult> GetAreas(string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _dependencyService.GetDependenciesDatatable(parameters, search);
            return Ok(result);
        }

        /// <summary>
        /// Retorna una lista con todas las personas registradas en el Area, con el cargo que llevan
        /// </summary>
        /// <param name="id">Id del Area</param>
        /// <returns>una lista que sera mostrada en el datatable</returns>
        [HttpGet("{id}/trabajadores/get")]
        public async Task<IActionResult> GetPeopleInCharge(Guid id , string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _directoryDependencyService.GetPeopleInChargeDatatable(parameters, id, search);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la información de la dependencia
        /// </summary>
        /// <param name="id">Id de la dependencia</param>
        /// <returns>retorna una vista con los datos cargados para editar </returns>
        [HttpGet("detalle/{id}")]
        public async Task<IActionResult> DetailDependency(Guid id)
        {
            var model = await _dependencyService.Get(id);
            var result = new DirectoryDependencyViewModel
            {
                Id = id,
                Name = model.Name,
                PhoneNumber = model.PhoneNumber,
                Annex = model.Annex,
                Email = model.Email
            };
            return View(result);
        }

        /// <summary>
        /// Obtiene la información de la dependencia
        /// </summary>
        /// <param name="id">Id de la dependencia</param>
        /// <returns>retorna una vista con los datos cargados para editar </returns>
        [HttpGet("editar/{id}")]
        public async Task<IActionResult> EditDependency(Guid id)
        {
            var model = await _dependencyService.Get(id);
            var result = new DirectoryDependencyViewModel
            {
                Id = id,
                Name = model.Name,
                PhoneNumber = model.PhoneNumber,
                Annex = model.Annex,
                Email = model.Email
            };
            return View(result);
        }

        /// <summary>
        /// Guarda los cambios realizados en la dependencia
        /// </summary>
        /// <param name="model">Objeto dependencia</param>
        /// <returns></returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> EditDependency(DirectoryDependencyViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var dependency = await _dependencyService.Get(model.Id);

            dependency.Name = model.Name;
            dependency.PhoneNumber = model.PhoneNumber;
            dependency.Email = model.Email;
            dependency.Annex = model.Annex;

            await _dependencyService.Update(dependency);
            return Ok();
        }

        /// <summary>
        /// Método para registrar una persona acargo de una area especifica
        /// </summary>
        /// <param name="model">Objeto con los datos del trabajador y el area al que sera asignado</param>
        /// <returns></returns>
        [HttpPost("trabajador/registrar/post")]
        public async Task<IActionResult> AddPersonInCharge(DirectoryDependencyViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if(await _directoryDependencyService.HasPersonInCharge(model.Id,model.Fields.ChargeId))
                return BadRequest("Ya existe una persona asignada a ese cargo");

            var NewPersonInCharge = new DirectoryDependency
            {
                DependencyId = model.Id,
                Name = model.Fields.Name,
                Email = model.Fields.Email,
                PhoneNumber = model.Fields.PhoneNumber,
                Annex = model.Fields.Annex,
                Charge = model.Fields.ChargeId,
            };

            await _directoryDependencyService.Insert(NewPersonInCharge);
            return Ok();
        }

        /// <summary>
        /// Obtiene la informacion de un trabajador, para luego o ser editada o vista en el modal
        /// </summary>
        /// <param name="id">Id del Directorio</param>
        /// <returns></returns>
        [HttpGet("trabajador/{id}/get")]
        public async Task<IActionResult> GetPerson(Guid id)
        {
            var model = await _directoryDependencyService.Get(id);

            var result = new
            {
                id = model.Id,
                name = model.Name,
                phoneNumber = model.PhoneNumber,
                email = model.Email,
                annex = model.Annex,
                chargeId = model.Charge
            };

            return Ok(result);
        }

        /// <summary>
        /// Edita la informacion de un trabajador dentro del directorio, asignado a un area
        /// </summary>
        /// <param name="model">Objeto del trabajador</param>
        /// <returns></returns>
        [HttpPost("trabajador/editar/post")]
        public async Task<IActionResult> EditPersonInCharge(UserInChargeFieldsViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var directoryDependency = await _directoryDependencyService.Get(model.Id.Value);

            if(await _directoryDependencyService.HasPersonInCharge(directoryDependency.DependencyId,model.ChargeId,model.Id))
                return BadRequest("Ya existe una persona asignada a ese cargo");

            directoryDependency.Email = model.Email;
            directoryDependency.Name = model.Name;
            directoryDependency.Annex = model.Annex;
            directoryDependency.Charge = model.ChargeId;
            directoryDependency.PhoneNumber = model.PhoneNumber;

            await _directoryDependencyService.Update(directoryDependency);
            return Ok();
        }

        /// <summary>
        /// Borra registro del directorio de una persona a cargo de una dependencia 
        /// </summary>
        /// <param name="id">Id Del registro del directorio</param>
        /// <returns></returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var directoryDependency = await _directoryDependencyService.Get(id);
            await _directoryDependencyService.Delete(directoryDependency);
            return Ok();
        }
    }
}