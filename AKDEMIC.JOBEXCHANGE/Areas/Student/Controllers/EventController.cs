using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.EventViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.Controllers
{
    [Area("Student")]
    [Authorize(Roles = ConstantHelpers.ROLES.STUDENTS)]
    [Route("estudiante/inscripcion_eventos")]
    public class EventController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IUserEventService _userEventService;
        private readonly IEventRoleService _eventRoleService;
        private readonly IEventFileService _eventFileService;
        private readonly IEventService _eventService;
        private readonly IViewRenderService _viewRenderService;

        public EventController(
            UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IUserEventService userEventService,
            IEventRoleService eventRoleService,
            IEventFileService eventFileService,
            IEventService eventService,
            IViewRenderService viewRenderService,
            IUserService userService
        ) : base(userManager, userService)
        {
            _dataTablesService = dataTablesService;
            _userEventService = userEventService;
            _eventRoleService = eventRoleService;
            _eventFileService = eventFileService;
            _eventService = eventService;
            _viewRenderService = viewRenderService;
        }

        /// <summary>
        /// Obtiene la vista inicial de inscripcion de eventos
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene los eventos segundo el tipo de envento, de una vista parcial en un string
        /// </summary>
        /// <param name="eventTypeId">Identificador del tipo de evento</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("getEvents/{eventTypeId}")]
        public async Task<IActionResult> GetEvents(Guid eventTypeId)
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userService.GetUserById(userId);
            var roles = await _userManager.GetRolesAsync(user);

            var result = await _eventRoleService.GetEventsInscription(roles, userId);
            var events = result.Select(x => new EventViewModel
            {
                Creator = x.Creator,
                Description = x.Description,
                EventDate = x.EventDate,
                EventName = x.EventName,
                EventTypeColor = x.EventTypeColor,
                EventTypeId = x.EventTypeId,
                EventTypeName = x.EventTypeName,
                Id = x.Id,
                PathPicture = x.PathPicture,
                RegistrationEndDate = x.RegistrationEndDate,
                RegistrationStartDate = x.RegistrationStartDate,
                SignedUp = x.SignedUp,
                UrlVideo = x.UrlVideo
            })
                .ToList();

            if (eventTypeId != Guid.Empty)
            {
                events = events.Where(x => x.EventTypeId == eventTypeId).ToList();
            }

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Student/Views/Event/_Events.cshtml", events);
            return Ok(viewToString);
        }

        /// <summary>
        /// Obtiene los archivos de un evento
        /// </summary>
        /// <param name="eventId">Identificador de evento</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get-archivos")]
        public async Task<IActionResult> GetFiles(Guid eventId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _eventFileService.GetDatatable(parameters, eventId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el evento
        /// </summary>
        /// <param name="id">Identificador del evento</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("getEvent")]
        public async Task<IActionResult> GetEvent(Guid id)
        {
            var model = await _eventService.GetEventInscriptionById(id);
            var result = new EventViewModel
            {
                Creator = model.Creator,
                Description = model.Description,
                EventDate = model.EventDate,
                EventName = model.EventName,
                EventTypeColor = model.EventTypeColor,
                EventTypeId = model.EventTypeId,
                EventTypeName = model.EventTypeName,
                Id = model.Id,
                PathPicture = model.PathPicture,
                RegistrationEndDate = model.RegistrationEndDate,
                RegistrationStartDate = model.RegistrationStartDate,
                SignedUp = model.SignedUp,
                UrlVideo = model.UrlVideo
            };

            return Ok(result);
        }

        [HttpGet("evento/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var currentEvent = await _eventService.GetEventData(id);

            if (currentEvent == null)
                return RedirectToAction("Index");

            var userId = _userManager.GetUserId(User);
            var user = await _userService.GetUserById(userId);
            var roles = await _userManager.GetRolesAsync(user);

            if (!currentEvent.EventRoles.Any(x => roles.Any(y => y == x.RoleName)))
            {
                return RedirectToAction("Index");
            }

            var model = await _eventService.GetEventInscriptionById(id);

            if (model == null)
            {
                return NotFound();
            }

            model.UserSigned = $"{user.UserName}-{user.FullName}";
            model.CurrentEventUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}{HttpContext.Request.Path}";
            model.SignedUp = await _userEventService.IsUserSignedToEvent(user.Id, id);

            return View(model);
        }

        /// <summary>
        /// Agrega un evento
        /// </summary>
        /// <param name="id">Identificador del vento</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> AddInscription(Guid id)
        {
            var userId = _userManager.GetUserId(User);
            var studentEvent = new UserEvent
            {
                UserId = userId,
                EventId = id
            };
            await _userEventService.InsertUserEvent(studentEvent);
            return Ok();
        }
    }
}
