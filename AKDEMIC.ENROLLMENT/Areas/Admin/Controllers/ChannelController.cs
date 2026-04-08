using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.ChannelViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/canales")]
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
        /// Vista inicial de la gestión de canales
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista completa de canales
        /// </summary>
        /// <returns>Lista de canales</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _channelService.GetDataDatatable(sentParameters, null);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de escuelas relacionadas a un canal específico
        /// </summary>
        /// <param name="id">Id del canal</param>
        /// <returns>Lista de escuelas relacionadas</returns>
        [HttpGet("carreras/get")]
        public async Task<IActionResult> GetCareers(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _channelCareerService.GetChannelCareersDatatable(sentParameters, id);
            return Ok(result);
        }
        /// <summary>
        /// Método para insertar un nuevo canal según los parámetros del usuario
        /// </summary>
        /// <param name="model">Parámetros del nuevo canal</param>
        /// <returns>Código de estado HTTP</returns>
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
        /// Método para editar un canal
        /// </summary>
        /// <param name="model">Parámetros actualizados del canal</param>
        /// <returns>Código de estado HTTP</returns>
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
        /// Elimina el canal seleccionado por el usuario
        /// </summary>
        /// <param name="id">Id del canal</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _channelService.DeleteById(id);
            return Ok();
        }
        /// <summary>
        /// Método para agregar una nueva escuela al canal
        /// </summary>
        /// <param name="model">Parámetros de la escuela a relacionar</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("carrera/agregar")]
        public async Task<IActionResult> AddCareer(ChannelCareerViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Debe completar todos los campos");

            var exist = await _channelCareerService.Get(model.ChannelId, model.CareerId);
            if (exist != null) return BadRequest("La carrera seleccionada ya está asignada");

            var channel = new ChannelCareer
            {
                CareerId = model.CareerId,
                ChannelId = model.ChannelId
            };

            await _channelCareerService.Insert(channel);
            return Ok();
        }
        /// <summary>
        /// Método para eliminar la relación de una escuela con el canal
        /// </summary>
        /// <param name="channelId">Id del canal</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("carrera/remover")]
        public async Task<IActionResult> RemoveCareer(Guid channelId, Guid careerId)
        {
            var channel = await _channelCareerService.Get(channelId, careerId);
            await _channelCareerService.Delete(channel);
            return Ok();
        }
    }
}
