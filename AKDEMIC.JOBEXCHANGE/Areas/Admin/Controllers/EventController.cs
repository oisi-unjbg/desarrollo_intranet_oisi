using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.EventViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR + "," + ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.DEAN_SECRETARY)]
    [Area("Admin")]
    [Route("admin/eventos")]
    public class EventController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IEventService _eventService;
        private readonly IEventTypeService _eventTypeService;
        private readonly IEventRoleService _eventRoleService;
        private readonly IEventCareerService _eventCareerService;
        private readonly IUserEventService _userEventService;
        private readonly IEventFileService _eventFileService;
        private readonly IEventCertificationService _eventCertificationService;

        public EventController(
            IUserService userService,
            ICloudStorageService cloudStorageService,
            IDataTablesService dataTablesService,
            IEventService eventService,
            IEventTypeService eventTypeService,
            IEventRoleService eventRoleService,
            IEventCareerService eventCareerService,
            IUserEventService userEventService,
            IEventFileService eventFileService,
            IEventCertificationService eventCertificationService,
            IRoleService roleService,
            UserManager<ApplicationUser> userManager
        ) : base(userManager, userService, roleService, cloudStorageService)
        {
            _eventService = eventService;
            _eventTypeService = eventTypeService;
            _eventRoleService = eventRoleService;
            _userEventService = userEventService;
            _eventCareerService = eventCareerService;
            _eventFileService = eventFileService;
            _dataTablesService = dataTablesService;
            _eventCertificationService = eventCertificationService;
        }


        /// <summary>
        /// Obtiene la vista inicial de los eventos
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            ViewBag.CurrentSystem = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";
            return View();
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
            var user = await _userManager.GetUserAsync(User);
            bool isAdmin = false;
            var isSuperAdmin = await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.SUPERADMIN);
            var isJobExchangeAdmin = await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN);

            if (isSuperAdmin || isJobExchangeAdmin) isAdmin = true;

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _eventService.GetEvents(sentParameters, ConstantHelpers.EVENT.JOBEXCHANGE, eventTypeId, searchValue, user.Id, isAdmin);
            return Ok(result);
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
            var result = model.Select(x => new StudentEnrolledViewModel
            {
                Dni = x.Dni,
                Email = x.Email,
                Name = x.Name,
                PhoneNumber = x.PhoneNumber
            })
                .ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene todos los roles
        /// </summary>
        /// <returns>Retorna los roles en el formato para select</returns>
        [HttpGet("roles/get")]
        public async Task<IActionResult> GetUserRoles()
        {
            var roles = await _roleService.GetAll();
            //Todos los roles menos los admins

            var result = roles
                .Where(x => !(x.Name == ConstantHelpers.ROLES.SUPERADMIN || x.Name == ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN))
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name,
                })
                .ToList();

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
            var user = await _userService.GetUserByClaim(User);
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
                    extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }

            var nEvent = new Event
            {
                Name = model.Name,
                Description = model.Description,
                Organizer = user,
                EventType = eventType,
                Place = model.Place,
                HasCertification = model.HasCertification,
                IsPublic = model.IsPublic,
                PathPicture = path,
                Cost = model.Cost,
                UrlVideo = model.UrlVideo,
                EventDate = Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EventDate),
                RegistrationStartDate = Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.RegistrationStartDate),
                RegistrationEndDate = Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.RegistrationEndDate),
                System = ConstantHelpers.EVENT.JOBEXCHANGE
            };

            if (model.HasCertification)
            {
                nEvent.EventCertification = new EventCertification
                {
                    Content = model.CertificationContent,
                    Title = model.CertificationTitle
                };
            }

            if (model.EventFiles != null && model.EventFiles.Any())
            {
                nEvent.EventFiles = new List<EventFile>();
                foreach (var item in model.EventFiles)
                {
                    nEvent.EventFiles.Add(new EventFile
                    {
                        Name = item.Name,
                        UrlFile = await _cloudStorageService.UploadFile(item.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.EVENT_FILES,
                            Path.GetExtension(item.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE)
                    });
                }
            }

            await _eventService.InsertEvent(nEvent);

            if (!model.IsPublic)
            {
                foreach (var role in model.SelectedRoles)
                {
                    var eventRole = new EventRole
                    {
                        EventId = nEvent.Id,
                        RoleId = role
                    };
                    await _eventRoleService.InsertEventRole(eventRole);
                }

                foreach (var career in model.SelectedCareers)
                {
                    var eventCareer = new EventCareer
                    {
                        EventId = nEvent.Id,
                        CareerId = career
                    };
                    await _eventCareerService.Insert(eventCareer);
                }
            }

            return Ok();
        }

        /// <summary>
        /// Obtener archivos
        /// </summary>
        /// <param name="eventId">Identificador de evento</param>
        /// <returns>Retorna una lista con los archivos para un respectivo evento</returns>
        [HttpGet("get-archivos")]
        public async Task<IActionResult> GetFiles(Guid eventId)
        {
            var data = await _eventFileService.GetAllByEvent(eventId);
            var result = data.OrderBy(x => x.CreatedAt).Select(x => new
            {
                x.Id,
                x.Name,
                x.UrlFile
            }).ToList();

            return Ok(result);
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
            var eventDb = await _eventService.GetEventWithIncludeById(id);

            if (eventDb == null)
                return BadRequest("Sucedio un error");

            var roles = await _eventRoleService.GetAllEventRolesByEventId(eventDb.Id);
            var careers = await _eventCareerService.GetAllByEventId(eventDb.Id);

            var careersList = careers.Select(x => x.CareerId).ToList();
            var roleslist = roles.Select(x => x.RoleId).ToList();

            var model = new EventViewModel
            {
                Cost = eventDb.Cost,
                Description = eventDb.Description,
                EventDate = eventDb.EventDate.ToLocalDateFormat(),
                EventTypes = await _eventTypeService.EventTypesDelete(),
                Id = eventDb.Id,
                Name = eventDb.Name,
                HasCertification = eventDb.HasCertification,
                IsPublic = eventDb.IsPublic,
                Place = eventDb.Place,
                RegistrationEndDate = eventDb.RegistrationEndDate.ToLocalDateFormat(),
                RegistrationStartDate = eventDb.RegistrationStartDate.ToLocalDateFormat(),
                Type = eventDb.EventTypeId,
                CertificationTitle = eventDb.EventCertification != null ? eventDb.EventCertification.Title : "",
                CertificationContent = eventDb.EventCertification != null ? eventDb.EventCertification.Content : "",
                SelectedRoles = roleslist,
                SelectedRoles2 = string.Join(',', roleslist),
                SelectedCareers = careersList,
                SelectedCareers2 = string.Join(',', careersList),
                Path = eventDb.PathPicture,
                UrlVideo = eventDb.UrlVideo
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
            var Event = await _eventService.GetEventWithIncludeById(model.Id);
            var user = await _userService.GetUserByClaim(User);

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
                    extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
                Event.PathPicture = path;
            }

            Event.Name = model.Name;
            Event.Description = model.Description;
            Event.EventTypeId = model.Type;
            Event.HasCertification = model.HasCertification;
            Event.IsPublic = model.IsPublic;
            Event.Place = model.Place;
            Event.Cost = model.Cost;
            Event.EventDate = Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EventDate);
            Event.RegistrationStartDate = Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.RegistrationStartDate);
            Event.RegistrationEndDate = Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.RegistrationEndDate);
            Event.UrlVideo = model.UrlVideo;

            if (model.HasCertification)
            {
                if (Event.EventCertificationId == null)
                {
                    Event.EventCertification = new EventCertification();
                }

                Event.EventCertification.Title = model.CertificationTitle;
                Event.EventCertification.Content = model.CertificationContent;
            }
            else
            {
                if (Event.EventCertificationId != null)
                {
                    var eventCertification = await _eventCertificationService.Get(Event.EventCertificationId.Value);
                    await _eventCertificationService.Delete(eventCertification);
                }
            }

            if (model.EventFiles != null)
            {
                foreach (var item in model.EventFiles)
                {
                    switch (item.ToDo)
                    {
                        case 1:
                            var fileToAdd = new EventFile
                            {
                                EventId = Event.Id,
                                Name = item.Name,
                                UrlFile = await _cloudStorageService.UploadFile(item.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.EVENT_FILES,
                                Path.GetExtension(item.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE)
                            };

                            await _eventFileService.Insert(fileToAdd);
                            break;

                        case 3:
                            var eventDelete = await _eventFileService.Get(item.Id.Value);
                            await _cloudStorageService.TryDeleteProductBinary(eventDelete.UrlFile);
                            await _eventFileService.Delete(eventDelete);
                            break;

                        default:
                            break;
                    }
                }
            }

            await _eventService.UpdateEvent(Event);

            //delete roles 
            var roles = await _eventRoleService.GetAllEventRolesByEventId(model.Id);
            await _eventRoleService.DeleteRange(roles);

            //delete careers 
            var careers = await _eventCareerService.GetAllByEventId(model.Id);
            await _eventCareerService.DeleteRange(careers);

            if (!model.IsPublic)
            {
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

                foreach (var career in model.SelectedCareers)
                {
                    var eventCareer = new EventCareer
                    {
                        EventId = model.Id,
                        CareerId = career
                    };
                    await _eventCareerService.Insert(eventCareer);
                }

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
            //Si alguien copia este código modificado, debe revisar el JS que tambien se cambio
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
