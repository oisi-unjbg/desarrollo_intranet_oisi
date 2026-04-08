// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.EventViewModels;
using AKDEMIC.JOBEXCHANGE.ViewModels.EventViewModels;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.JOBEXCHANGE.Controllers
{
    [AllowAnonymous]
    [Route("inscripcion_eventos")]
    public class EventController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IEventRoleService _eventRoleService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IEventFileService _eventFileService;
        private readonly IEventService _eventService;
        private readonly IUserEventService _userEventService;
        private readonly IExternalUserService _externalUserService;
        private readonly IPortalNewService _portalNewService;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public EventController(
            IDataTablesService dataTablesService,
            IEventRoleService eventRoleService,
            IViewRenderService viewRenderService,
            IEventFileService eventFileService,
            IUserEventService userEventService,
            IExternalUserService externalUserService,
            IPortalNewService portalNewService,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IEventService eventService,
            IUserService userService
        ) : base(userManager, userService)
        {
            _dataTablesService = dataTablesService;
            _eventRoleService = eventRoleService;
            _viewRenderService = viewRenderService;
            _eventFileService = eventFileService;
            _userEventService = userEventService;
            _externalUserService = externalUserService;
            _portalNewService = portalNewService;
            _signInManager = signInManager;
            _eventService = eventService;
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpGet("obtener-eventos-publicos")]
        public async Task<IActionResult> GetPublicEvents()
        {
            string userId = null;
            if (User.Identity.IsAuthenticated)
            {
                userId = _userManager.GetUserId(User);
            }
            var result = await _eventRoleService.GetPublicEvents(userId, CORE.Helpers.ConstantHelpers.EVENT.JOBEXCHANGE);
            var events = result.Select(x => new ViewModels.EventViewModels.EventViewModel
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

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Event/_Events.cshtml", events);
            return Ok(viewToString);
        }

        [HttpGet("evento/{id}")]
        public async Task<IActionResult> GetEvent(Guid id)
        {
            var model = await _eventService.GetEventInscriptionById(id);
            if (model == null)
            {
                return NotFound();
            }

            bool userSignedUp = false;
            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);

                if (user != null)
                {
                    userSignedUp = await _userEventService.IsUserSignedToEvent(user.Id, id);
                    model.UserSigned = $"{user.UserName}-{user.FullName}";
                }
            }

            model.CurrentEventUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}{HttpContext.Request.Path}";
            model.SignedUp = userSignedUp;

            return View(model);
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
        [HttpGet("obtener-evento/{id}")]
        public async Task<IActionResult> GetEventInformation(Guid id)
        {
            var model = await _eventService.GetEventInscriptionById(id);

            if (model == null)
                return BadRequest("Sucedio un error");

            var result = new ViewModels.EventViewModels.EventViewModel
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

        [HttpPost("invitado/registrarse-evento")]
        public async Task<IActionResult> RegisterAsGuest(RegisterToEventViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Verifique los datos ingresados");

            if (string.IsNullOrEmpty(model.DocumentNumber))
                return BadRequest("Debe especificar un número de documento");

            string trimDocumentNumber = model.DocumentNumber.ToUpper().Trim();

            var eventData = await _eventService.GetEventById(model.EventId);

            if (eventData == null)
                return BadRequest("Ha sucedido un error");

            if (!eventData.IsPublic)
                return BadRequest("El evento es privado");

            var today = DateTime.UtcNow;

            if (!(today >= eventData.RegistrationStartDate && today <= eventData.RegistrationEndDate))
            {
                return BadRequest("Se encuentra fuera del rango de inscripción");
            }


            var externalUser = await _externalUserService.GetByDocument(model.DocumentType, trimDocumentNumber);

            if (externalUser == null)
            {
                var newExternalUser = new ExternalUser
                {
                    Name = model.Name,
                    PaternalSurname = model.PaternalSurname,
                    MaternalSurname = model.MaternalSurname,
                    DocumentType = model.DocumentType,
                    PhoneNumber = model.PhoneNumber,
                    DocumentNumber = trimDocumentNumber
                };

                await _externalUserService.Add(newExternalUser);

                var externalUserEvent = new UserEvent
                {
                    EventId = eventData.Id,
                    ExternalUserId = newExternalUser.Id,
                };

                await _userEventService.InsertUserEvent(externalUserEvent);
            }
            else
            {
                var userEvent = await _userEventService.GetByExternalUserAndEventId(eventData.Id, externalUser.Id);

                if (userEvent == null)
                {
                    var externalUserEvent = new UserEvent
                    {
                        EventId = eventData.Id,
                        ExternalUserId = externalUser.Id,
                    };

                    await _userEventService.InsertUserEvent(externalUserEvent);
                }
            }

            return Ok();
        }

        [HttpPost("usuario/registrarse-evento")]
        public async Task<IActionResult> RegisterAsUser(RegisterToEventAsUserViewModel model)
        {
            var eventData = await _eventService.GetEventById(model.EventId);

            if (eventData == null)
                return BadRequest("Ha sucedido un error");

            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);

                if (!eventData.IsPublic)
                {
                    var isRoleValid = await _userEventService.ValidateRole(user.Id, eventData.Id);

                    var isCareerValid = await _userEventService.ValidateCareer(user.Id, eventData.Id);
                    //verificar el rol, o carreras permitidas

                    if (!isRoleValid)
                        return BadRequest("El usuario no tiene el rol permitido para este evento");

                    if (!isCareerValid)
                        return BadRequest("El usuario no tiene la escuela profesional permitida para este evento");
                }

                var userEvent = new UserEvent
                {
                    EventId = eventData.Id,
                    UserId = user.Id
                };

                await _userEventService.InsertUserEvent(userEvent);
            }
            else
            {
                if (!ModelState.IsValid)
                    return BadRequest("Verifique los datos ingresados");

                var user = await _userService.GetByUserWeb(model.UserName);

                if (user != null)
                {
                    model.UserName = user.UserName;
                }

                if (user == null)
                {
                    user = await _userManager.FindByNameAsync(model.UserName);
                }

                if (user != null)
                {
                    var mysqlPassword = ConvertHelpers.StringToMySQLPasswordHash(model.Password);
                    var mysqlOldPassword = ConvertHelpers.StringToMySQLOldPasswordHash(model.Password);
                    if (!string.IsNullOrEmpty(user.MysqlPasswordHash) && (user.MysqlPasswordHash == mysqlOldPassword || user.MysqlPasswordHash == mysqlPassword))
                    {
                        var passwordHashed = _userManager.PasswordHasher.HashPassword(user, model.Password);
                        user.PasswordHash = passwordHashed;
                        await _userManager.UpdateAsync(user);
                    }
                }

                if (user == null)
                {
                    return BadRequest("ERROR: Contraseña incorrecta");
                }

                if (!eventData.IsPublic)
                {
                    var isRoleValid = await _userEventService.ValidateRole(user.Id, eventData.Id);

                    var isCareerValid = await _userEventService.ValidateCareer(user.Id, eventData.Id);
                    //verificar el rol, o carreras permitidas

                    if (!isRoleValid)
                        return BadRequest("El usuario no tiene el rol permitido para este evento");

                    if (!isCareerValid)
                        return BadRequest("El usuario no tiene la escuela profesional permitida para este evento");
                }

                var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, false, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    var today = DateTime.UtcNow;

                    if (!(today >= eventData.RegistrationStartDate && today <= eventData.RegistrationEndDate))
                    {
                        return BadRequest("Se encuentra fuera del rango de inscripción");
                    }

                    var userEvent = new UserEvent
                    {
                        EventId = eventData.Id,
                        UserId = user.Id,
                    };

                    await _userEventService.InsertUserEvent(userEvent);
                }
                else
                {
                    return BadRequest("ERROR: Contraseña incorrecta");
                }
            }

            return Ok();
        }

        /// <summary>
        /// Obtiene la vista parcial de los eventos para el workplace
        /// </summary>
        /// <returns></returns>
        [HttpGet("/workplace-eventos")]
        [AllowAnonymous]
        public async Task<IActionResult> _WorkPlaceEvents()
        {
            var model = await _eventService.GetTwoNextUpcomingEvents();
            return PartialView(model);
        }

        /// <summary>
        /// Obtiene la vista parcial de los eventos para el workplace
        /// </summary>
        /// <returns></returns>
        [HttpGet("/workplace-noticias")]
        [AllowAnonymous]
        public async Task<IActionResult> _WorkPlaceNews()
        {
            int newsCount = 3;
            var model = await _portalNewService.GeNextUpcomingNews(newsCount);
            return PartialView(model);
        }
    }
}
