// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.EventTypeViewModels;
using AKDEMIC.CORE.Services;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR + "," + ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.DEAN_SECRETARY)]
    [Area("Admin")]
    [Route("admin/tipo-eventos")]
    public class EventTypeController : BaseController
    {
        private readonly IEventTypeService _eventTypeService;
        private readonly IDataTablesService _dataTablesService;
        public EventTypeController(
            UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IEventTypeService eventTypeService
        ) : base(userManager)
        {
            _eventTypeService = eventTypeService;
            _dataTablesService = dataTablesService;
        }


        /// <summary>
        /// Vista donde se gestiona los tipos de evento
        /// </summary>
        /// <returns>Vista principal del controlador</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene el listado de tipos de evento
        /// </summary>
        /// <returns>Objeto que contiene el listado de tipos de evento</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetEventTypesDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _eventTypeService.GetAllDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle del tipo de evento
        /// </summary>
        /// <param name="id">Identificador del tipo de evento</param>
        /// <returns>Objeto que contiene los datos del tipo de evento</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> GetEventType(Guid id)
        {
            var eventType = await _eventTypeService.GetEventTypeById(id);

            if (eventType == null)
                return BadRequest("Sucedio un error");

            var result = new
            {
                eventType.Id,
                eventType.Name,
                eventType.Color
            };


            return Ok(result);
        }

        /// <summary>
        /// Método para crear un tipo de evento
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del nuevo tipo de evento</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> AddType(EventTypeViewModel model)
        {
            var eventType = new EventType
            {
                Name = model.Name,
                Color = model.Color
            };

            await _eventTypeService.InsertEventType(eventType);
            return Ok();
        }

        /// <summary>
        /// Método para editar un tipo de evento
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados del tipo de evento</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> UpdateType(EventTypeEditViewModel model)
        {
            var eventType = await _eventTypeService.GetEventTypeById(model.Id);

            if (eventType == null)
                return BadRequest("Sucedio un error");

            eventType.Name = model.Name;
            eventType.Color = model.Color;

            await _eventTypeService.UpdateEventType(eventType);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar un tipo de evento
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del tipo de evento</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(EventType model)
        {
            var eventType = await _eventTypeService.GetEventTypeById(model.Id);

            if (eventType == null)
                return BadRequest("Sucedio un error");

            await _eventTypeService.DeleteEventType(eventType);

            return Ok(eventType);
        }
    }
}
