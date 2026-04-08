using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.InstitutionalWelfare;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.ScholarshipTypeViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE
        )]
    [Area("Admin")]
    [Route("admin/tipos-beca")]
    public class ScholarshipTypeController : BaseController
    {
        private readonly IInstitutionalWelfareScholarshipTypeService _institutionalWelfareScholarshipTypeService;
        private readonly IDataTablesService _dataTablesService;

        public ScholarshipTypeController(
            IInstitutionalWelfareScholarshipTypeService institutionalWelfareScholarshipTypeService,
            IDataTablesService dataTablesService
            )
        {
            _institutionalWelfareScholarshipTypeService = institutionalWelfareScholarshipTypeService;
            _dataTablesService = dataTablesService;
        }

        /// <summary>
        /// Vista donde se gestionan los tipos de becas
        /// </summary>
        /// <returns>Vista principal del controlador</returns>
        public IActionResult Index()
            => View();

        /// <summary>
        /// Obtiene el listado de tipos de beca para ser usado en tablas
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Objeto que contiene el listado de los tipos de beca</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetDatatable(string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _institutionalWelfareScholarshipTypeService.GetScholarshipTypesDatatable(parameters,searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la información del tipo de beca
        /// </summary>
        /// <param name="id">Identificador del tipo de beca</param>
        /// <returns>Objeto que contiene la información del tipo de beca</returns>
        [HttpGet("get/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var entity = await _institutionalWelfareScholarshipTypeService.Get(id);
            return Ok(entity);
        }

        /// <summary>
        /// Método para agregar un tipo de beca
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del tipo de beca</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> Add(ScholarshipTypeViewModel model)
        {
            if (await _institutionalWelfareScholarshipTypeService.AnyByName(model.Name))
                return BadRequest($"Ya existe un tipo de beca con el nomber {model.Name}");

            var entity = new InstitutionalWelfareScholarshipType
            {
                Name = model.Name,
            };

            await _institutionalWelfareScholarshipTypeService.Insert(entity);
            return Ok();
        }

        /// <summary>
        /// Método para editar un tipo de beca
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados del tipo de beca</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(ScholarshipTypeViewModel model)
        {
            var entity = await _institutionalWelfareScholarshipTypeService.Get(model.Id.Value);

            if (await _institutionalWelfareScholarshipTypeService.AnyByName(model.Name, model.Id.Value))
                return BadRequest($"Ya existe un tipo de beca con el nomber {model.Name}");

            entity.Name = model.Name;
            await _institutionalWelfareScholarshipTypeService.Update(entity);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar un tipo de beca
        /// </summary>
        /// <param name="id">Identificador del tipo de beca</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (await _institutionalWelfareScholarshipTypeService.AnyScholarship(id))
                return BadRequest("Existen becas asociadas al tipo de beca seleccionado.");

            var entity = await _institutionalWelfareScholarshipTypeService.Get(id);

            await _institutionalWelfareScholarshipTypeService.Delete(entity);
            return Ok();
        }
    }
}
