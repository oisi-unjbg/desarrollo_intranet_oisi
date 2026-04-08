using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ADMISSION.Areas.Admin.ViewModels.ChannelViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ADMISSION.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/canales")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    public class ChannelController : BaseController
    {
        private readonly IChannelService _channelService;
        private readonly IChannelCareerService _channelCareerService;

        public ChannelController(IDataTablesService dataTablesService,
            IChannelService channelService, IChannelCareerService channelCareerService) : base(dataTablesService)
        {
            _channelService = channelService;
            _channelCareerService = channelCareerService;
        }
        /// <summary>
        /// Obtiene la vista inicial de los canales de admisión
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de todos los canales de admisión
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _channelService.GetDataDatatable(sentParameters, null);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene las Escuelas profesionales por canales de admisión
        /// </summary>
        /// <param name="id">Identificador de canal</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("carreras/get")]
        public async Task<IActionResult> GetCareers(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _channelCareerService.GetChannelCareersDatatable(sentParameters, id);
            return Ok(result);
        }

        /// <summary>
        /// Crea un nuevo Canal de admisión
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros del canal</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("registrar")]
        public async Task<IActionResult> Create(ChannelViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Debe completar todos los campos");

            var channel = new Channel
            {
                Name = model.Name
            };

            await _channelService.Insert(channel);
            return Ok();
        }

        /// <summary>
        /// Edita el canal
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros del canal</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(ChannelViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Debe completar todos los campos");

            var channel = await _channelService.Get(model.Id);

            channel.Name = model.Name;

            await _channelService.Update(channel);
            return Ok();
        }

        /// <summary>
        /// Elimina el canal
        /// </summary>
        /// <param name="id">Identificador del canal</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _channelService.DeleteById(id);
            return Ok();
        }

        /// <summary>
        /// Asocia un Escuela profesional a un canal
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros del canal y la escuela profesional</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("carrera/agregar")]
        public async Task<IActionResult> AddCareer(ChannelCareerViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Debe completar todos los campos");

            var exist = await _channelCareerService.Get(model.ChannelId, model.CareerId);
            if (exist != null) return BadRequest("La escuela profesional seleccionada ya está asignada");

            var channel = new ChannelCareer
            {
                CareerId = model.CareerId,
                ChannelId = model.ChannelId
            };

            await _channelCareerService.Insert(channel);
            return Ok();
        }

        /// <summary>
        /// Elimina el vinculo entre un canal y una escuela profesional
        /// </summary>
        /// <param name="channelId">Identificador de canal</param>
        /// <param name="careerId">Identificador de escuela profesional</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("carrera/remover")]
        public async Task<IActionResult> RemoveCareer(Guid channelId, Guid careerId)
        {
            var channel = await _channelCareerService.Get(channelId, careerId);
            await _channelCareerService.Delete(channel);
            return Ok();
        }
    }
}
