using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Admin.ViewModels.SupportOfficeViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TUTORING_ADMIN)]
    [Area("Admin")]
    [Route("admin/oficinas-de-apoyo")]
    public class SupportOfficeController : BaseController
    {
        private readonly ISupportOfficeService _supportOfficeService;
        private readonly IDataTablesService _dataTablesService;
        public SupportOfficeController(ISupportOfficeService supportOfficeService, IDataTablesService dataTablesService)
        {
            _supportOfficeService = supportOfficeService;
            _dataTablesService = dataTablesService;
        }

        /// <summary>
        /// Obtiene la vista inicial de las oficinas de apoyo
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene una lista de las oficinas de apoyo
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll(string search = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _supportOfficeService.GetSupportOfficeDatatable(sentParameters, search);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle de la oficina de apoyo
        /// </summary>
        /// <param name="id">Identificador de la oficina de apoyo</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _supportOfficeService.Get(id);
            return Ok(result);
        }

        /// <summary>
        /// Crea una nueva oficina de apoyo
        /// </summary>
        /// <param name="model">Modelo que contiene los datos de la oficina de apoyo</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> Create([Bind(Prefix = "Add")]SupportOfficeViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var supportOffice = new SupportOffice
            {
                Name = model.Name
            };
            await _supportOfficeService.Insert(supportOffice);
            return Ok();
        }

        /// <summary>
        /// Edita una  oficina de apoyo
        /// </summary>
        /// <param name="model">Modelo que contiene los datos de la oficina de apoyo</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> Update([Bind(Prefix = "Edit")]SupportOfficeViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var supportOffice = await _supportOfficeService.Get(model.Id.Value);
            supportOffice.Name = model.Name;
            await _supportOfficeService.Update(supportOffice);
            return Ok();
        }

        /// <summary>
        /// Elimina una oficina de apoyo
        /// </summary>
        /// <param name="id">Identificador de la oficina de apoyo</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (id == Guid.Empty)
                return BadRequest($"No se encontró una oficina de apoyo con el Id '{id}'");
            await _supportOfficeService.DeleteById(id);
            return Ok();
        }
    }
}
