using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.EventTypesViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.GENERAL_ACADEMIC_DIRECTORATE + "," + ConstantHelpers.ROLES.INTRANET_ADMIN + "," + ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE)]
    [Area("Admin")]
    [Route("admin/tipo-eventos")]
    public class EventTypeController : BaseController
    {
        private readonly IEventTypeService _eventTypeService;
        public EventTypeController(UserManager<ApplicationUser> userManager,
            IEventTypeService eventTypeService) : base(userManager)
        {
            _eventTypeService = eventTypeService;
        }

        /// <summary>
        /// Obtiene los tipos de eventos
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [Route("get")]
        public async Task<IActionResult> GetEventTypes()
        {
            var result = await _eventTypeService.GetEventTypes();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene un tipo de evento en especifico
        /// </summary>
        /// <param name="id">Identificador de Tipo de Evento</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [Route("get/{id}")]
        public async Task<IActionResult> GetEventType(Guid id)
        {
            var result = await _eventTypeService.GetEventTypeById(id);
            return Ok(result);
        }

        /// <summary>
        /// Retorna la vista inicial para los tipos de eventos
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            EventTypeViewModel eventTypeViewModel = new EventTypeViewModel();
            return View(eventTypeViewModel);
        }

        /// <summary>
        /// Agrega un nuevo tipo de evento
        /// </summary>
        /// <param name="model">Modelo que contiene los tipos de eventos</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> AddType(EventTypeViewModel model)
        {
            EventType eventType = new EventType
            {
                Name = model.Name,
                Color = model.Color
            };

            await _eventTypeService.InsertEventType(eventType);
            return Ok();
        }

        /// <summary>
        /// Actualiza un tipo devento
        /// </summary>
        /// <param name="model">Modelo que contiene los tipos de eventos</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> UpdateType(EventTypeViewModel model)
        {
            var eventTypeAny = true;
            if (model.Id != null)
            {
                eventTypeAny = await _eventTypeService.FindAnyEventType(model.Id);
            }
            if (eventTypeAny)
            {
                var eventType = await _eventTypeService.GetEventTypeById(model.Id);

                eventType.Name = model.Name;
                eventType.Color = model.Color;
                await _eventTypeService.UpdateEventType(eventType);

                return Ok(eventType);
            }
            else
            {
                return BadRequest();
            }
        }

        /// <summary>
        /// Elimina el tipo de evento
        /// </summary>
        /// <param name="model">Modelo que contiene los tipos de eventos</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> DeleteProcedure(EventType model)
        {
            var eventType = await _eventTypeService.GetEventTypeById(model.Id);

            await _eventTypeService.DeleteEventType(eventType);

            return Ok(eventType);
        }
    }
}
