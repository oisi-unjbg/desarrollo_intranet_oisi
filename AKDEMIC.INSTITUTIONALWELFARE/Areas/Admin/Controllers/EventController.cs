using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.EventViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.StudentEventViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.INSTITUTIONALWELFARE.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{

    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.GENERAL_ACADEMIC_DIRECTORATE + "," + ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE)]
    [Area("Admin")]
    [Route("admin/eventos")]
    public class EventController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IEventService _eventService;
        private readonly IEventTypeService _eventTypeService;
        private readonly IEventRoleService _eventRoleService;
        private readonly IUserEventService _userEventService;
        private readonly IMapper _mapper;

        public EventController(
            IUserService userService,
             IDataTablesService dataTablesService,
            ICloudStorageService cloudStorageService,
            IEventService eventService,
            IEventTypeService eventTypeService,
            IEventRoleService eventRoleService,
            IUserEventService userEventService,
            IMapper mapper) : base(userService, cloudStorageService)
        {
            _eventService = eventService;
            _eventTypeService = eventTypeService;
            _eventRoleService = eventRoleService;
            _userEventService = userEventService;
            _mapper = mapper;
            _dataTablesService = dataTablesService;
        }

        /// <summary>
        /// Obtiene el detalle del evento registrado
        /// </summary>
        /// <param name="eid">Identificador del evento</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("registrados/detalle/{eid}")]
        public async Task<IActionResult> GetRegistered(Guid eid)
        {
            if (eid == Guid.Empty) { return Ok(); }
            var model = await _userEventService.GetRegisteredByEventId(eid);
            var result = _mapper.Map<List<StudentEnrolledViewModel>>(model);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene todos los roles
        /// </summary>
        /// <returns>Retorna los roles en el formato para select</returns>
        [HttpGet("roles/get")]
        public async Task<IActionResult> GetUserRoles()
        {
            var result = await _eventService.GetUserRoles();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el detalle de un evento
        /// </summary>
        /// <param name="id">Identificador del evento</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("detalle/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var Event = await _eventService.GetEventById(id);

            return Ok(Event);
        }

        /// <summary>
        /// Agrega un nuevo evento
        /// </summary>
        /// <param name="model">Modelo con el nuevo evento a agregar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("agregar/post")]
        public async Task<IActionResult> AddEvent(EventViewModel model)
        {
            var user = await GetCurrentUserAsync();
            var eventType = await _eventTypeService.GetEventTypeByType(model.Type);

            string path = "";

            if (model.File != null)
            {

                if (model.File.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.IMAGE.GENERIC)
                {
                    return BadRequest($"El tamaño del archivo '{model.File.FileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.IMAGE.GENERIC / 1024 / 1024}MB");
                }

                if (!model.File.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.IMAGE.GENERIC))
                {
                    return BadRequest($"El contenido del archivo '{model.File.FileName}' es inválido");
                }

                string extension = Path.GetExtension(model.File.FileName);
                path = await _cloudStorageService.UploadFile(model.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.EVENT_PICTURE,
                    extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.INSTITUTIONALWELFARE);
            }

            var nEvent = new Event
            {
                Name = model.Name,
                Description = model.Description,
                OrganizerId = user.Id,
                EventType = eventType,
                Place = model.Place,
                PathPicture = path,
                Cost = model.Cost,
                EventDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EventDate),
                RegistrationStartDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.RegistrationStartDate),
                RegistrationEndDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.RegistrationEndDate),
                System = ConstantHelpers.EVENT.INSTITUTIONALWELFARE
            };
            await _eventService.InsertEvent(nEvent);

            foreach (var role in model.SelectedRoles)
            {
                var eventRole = new EventRole
                {
                    EventId = nEvent.Id,
                    RoleId = role
                };
                await _eventRoleService.InsertEventRole(eventRole);
            }

            return Ok();
        }

        /// <summary>
        /// Obtiene una lista de events segun filtros
        /// </summary>
        /// <param name="eventTypeId">Identificador del tipo de evento</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetEvents(Guid eventTypeId, string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _eventService.GetEvents(sentParameters, ConstantHelpers.EVENT.INSTITUTIONALWELFARE, eventTypeId, searchValue);
            return Ok(result);
        }


        /// <summary>
        /// Obtiene la vista inicial de los eventos
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            EventViewModel eventViewModel = new EventViewModel
            {
                EventTypes = await _eventTypeService.EventTypesDelete()
            };
            return View(eventViewModel);
        }

        /// <summary>
        /// Obtiene la vista para agregar un nuevo evento
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("agregar")]
        public async Task<IActionResult> Add()
        {
            var model = new EventViewModel
            {
                EventTypes = await _eventTypeService.EventTypesDelete()
            };
            return View(model);
        }

        /// <summary>
        /// Obtiene los tipos de evento en formato select
        /// </summary>
        /// <param name="isAll">Identificador de si agregar el todos al select o no</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("tipo-eventos")]
        public async Task<IActionResult> EventTypesSelect(bool isAll = false)
        {
            var result = await _eventTypeService.GetAllEventTypesInscription(isAll);
            return Ok(result);
        }

        /// <summary>
        /// obtiene la vista para editar un evento
        /// </summary>
        /// <param name="id">Identificador del evento</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var Event = await _eventService.GetEventById(id);
            var roles = await _eventRoleService.GetAllEventRolesByEventId(Event.Id);
           
            var roleslist =roles.Select(x => x.RoleId).ToList();

            var model = new EventViewModel
            {
                Cost = Event.Cost,
                Description=Event.Description,
                EventDate=Event.EventDate.ToLocalDateFormat(),
                EventTypes = await _eventTypeService.EventTypesDelete(),
                Id=Event.Id,
                Name=Event.Name,
                Place=Event.Place,
                RegistrationEndDate=Event.RegistrationEndDate.ToLocalDateFormat(),
                RegistrationStartDate=Event.RegistrationStartDate.ToLocalDateFormat(),
                Type=Event.EventTypeId,
                SelectedRoles= roleslist,
                SelectedRoles2= string.Join(',',roleslist),
                Path = Event.PathPicture,
            };

            return View(model);
        }

        /// <summary>
        /// Edita el evento
        /// </summary>
        /// <param name="model">Modelo que contiene el evento y los parametros a editar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> EditEvent(EventViewModel model)
        {
            var Event = await _eventService.GetEventById(model.Id);
            var user = await GetCurrentUserAsync();

            string path = "";
            if (model.File != null)
            {
                if (model.File.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.IMAGE.GENERIC)
                {
                    return BadRequest($"El tamaño del archivo '{model.File.FileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.IMAGE.GENERIC / 1024 / 1024}MB");
                }

                if (!model.File.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.IMAGE.GENERIC))
                {
                    return BadRequest($"El contenido del archivo '{model.File.FileName}' es inválido");
                }


                string extension = Path.GetExtension(model.File.FileName);
                path = await _cloudStorageService.UploadFile(model.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.EVENT_PICTURE,
                    extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.INSTITUTIONALWELFARE);
            }

            Event.Name = model.Name;
            Event.Description = model.Description;
            Event.Organizer = user;
            Event.EventTypeId = model.Type;
            Event.Place = model.Place;
            Event.PathPicture = path;
            Event.Cost = model.Cost;
            Event.EventDate =CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EventDate);
            Event.RegistrationStartDate =CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.RegistrationStartDate);
            Event.RegistrationEndDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.RegistrationEndDate);

            await _eventService.UpdateEvent(Event);

            //delete roles 
            var roles = await _eventRoleService.GetAllEventRolesByEventId(model.Id);
            await _eventRoleService.DeleteRange(roles);

            //agregar nuevos
            foreach (var role in model.SelectedRoles)
            {
                var eventRole = new EventRole
                {
                    EventId = model.Id,
                    RoleId = role
                };
                await _eventRoleService.InsertEventRole(eventRole);
            }

            return Ok();
        }

        /// <summary>
        /// Obtiene una lista de los usuarios relacionados a un evento
        /// </summary>
        /// <param name="eid">Identificador de evento</param>
        /// <returns>Retorna una lista</returns>
        [HttpGet("asistencia/detalle/{eid}")]
        public async Task<IActionResult> AssistanceDetail(Guid eid)
        {
            var result = await _userEventService.GetAssistanceDetailByEventId(eid);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una vista de asistencia a un evento
        /// </summary>
        /// <param name="eid">Identificador de evento</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("asistencia/{eid}")]
        public ActionResult Assistance(Guid eid)
        {
            return View(eid);
        }

        /// <summary>
        /// Obtiene una vista de los registros a un evento
        /// </summary>
        /// <param name="eid">Identificador del evento</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("registrados/{eid}")]
        public ActionResult Registered(Guid eid)
        {
            return View(eid);
        }

        /// <summary>
        /// Marca inasistenacia a todos los enviados en la lista
        /// </summary>
        /// <param name="eventId">Identificador del evento</param>
        /// <param name="data">Modelo que contiene los eventos y usuarios que inasistieron</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("asistencia/detalle/{eventId}/post")]
        public async Task<IActionResult> AssistancePost(StudentEventViewModel data)
        {
            //Si alguien copia este codigo modificado, debe revisar el JS que tambien se cambio
            if (data == null)
            {
                return BadRequest("No se ha encontrado usuarios registrados");
            }

            bool updated = false;
            foreach (var item in data.List)
            {
                var studentEvent = await _userEventService.GetUserEventById(item.Id);

                if (studentEvent == null) continue;

                if (studentEvent.Absent != item.Absent)
                {
                    updated = true;
                    studentEvent.Absent = item.Absent;
                }

            }

            if (updated)
            {
                await _userEventService.Save();
            }

            return Ok();
        }
    }
}
