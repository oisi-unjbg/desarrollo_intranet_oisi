using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.JOBEXCHANGE.ViewModels.EventViewModels;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Implementations;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.WindowsAzure.Storage.Auth;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;

namespace AKDEMIC.JOBEXCHANGE.Controllers
{
    [Authorize]
    [Route("eventos")]
    public class UserEventController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IUserEventService _userEventService;
        private readonly IEventRoleService _eventRoleService;
        private readonly IEventFileService _eventFileService;
        private readonly IEventService _eventService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IConverter _dinkConverter;
        private readonly IConfigurationService _configurationService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public UserEventController(
            UserManager<ApplicationUser> userManager,
            IUserService userService,
            IDataTablesService dataTablesService,
            IUserEventService userEventService,
            IEventRoleService eventRoleService,
            IEventFileService eventFileService,
            IEventService eventService,
            IViewRenderService viewRenderService,
            IConverter dinkConverter,
            IConfigurationService configurationService,
            IOptions<CloudStorageCredentials> storageCredentials
        ) : base(userManager, userService)
        {
            _dataTablesService = dataTablesService;
            _userEventService = userEventService;
            _eventRoleService = eventRoleService;
            _eventFileService = eventFileService;
            _eventService = eventService;
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _configurationService = configurationService;
            _storageCredentials = storageCredentials;
        }

        [HttpGet("mis-participaciones")]
        public IActionResult Inscriptions()
        {
            return View();
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("mis-participaciones/get-datatable")]
        public async Task<IActionResult> GetUserEventDatatable(string searchValue = null)
        {
            var userId = _userManager.GetUserId(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _userEventService.GetUserEventDatatable(sentParameters, searchValue, userId);
            return Ok(result);
        }

        [HttpGet("mis-participaciones/{userEventId}/certificado")]
        public async Task<IActionResult> UserEventCertificatePDF(Guid userEventId)
        {
            var model = await _userEventService.GetCertificateTemplate(userEventId);
            var todayPeru = DateTime.UtcNow.AddHours(-5);

            var location = ConstantHelpers.Institution.Locations[ConstantHelpers.GENERAL.Institution.Value];
            var currentDateString = todayPeru.ToString("dd 'de' MMMM 'del' yyyy", CultureInfo.CurrentUICulture);

            var unitLogoConfiguration = await _configurationService.GetByKey(ConstantHelpers.Configuration.JobExchangeManagement.UNIT_LOGO);
            if (unitLogoConfiguration != null)
            {
                if (!string.IsNullOrEmpty(unitLogoConfiguration.Value))
                {

                    var storage = new CloudStorageService(_storageCredentials);

                    using (var mem = new MemoryStream())
                    {
                        await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION, unitLogoConfiguration.Value);
                        model.Image = $"data:image/png;base64, {Convert.ToBase64String(mem.ToArray())}";
                    }
                }

            }
            model.ReportDate = $"{location}, {currentDateString}";

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/UserEvent/PDF/CertificatePDF.cshtml", model);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 25, Right = 25 }
            };

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = {
                    FontName = "Arial",
                    FontSize = 9,
                    Line = false,
                    Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                    Center = "",
                    Right = "Pág: [page]/[toPage]"
                }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename= certificado-evento.pdf";
            return File(fileByte, "application/octet-stream");
        }

        [HttpGet("obtener-eventos")]
        public async Task<IActionResult> GetEvents(Guid eventTypeId)
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userService.GetUserById(userId);
            var roles = await _userManager.GetRolesAsync(user);

            var result = await _eventRoleService.GetEventsInscription(roles, userId, false, CORE.Helpers.ConstantHelpers.EVENT.JOBEXCHANGE);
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

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/UserEvent/_Events.cshtml", events);
            return Ok(viewToString);
        }

        [HttpGet("{id}/informacion")]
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

        [HttpGet("{id}/detalle")]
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

        [HttpGet("{id}/archivos-datatable")]
        public async Task<IActionResult> GetFiles(Guid id)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _eventFileService.GetDatatable(parameters, id);
            return Ok(result);
        }

        [HttpPost("registrarse-a-evento")]
        public async Task<IActionResult> RegisterToEvent(Guid id)
        {
            var currentEvent = await _eventService.GetEventData(id);

            if (currentEvent == null)
                return BadRequest("Sucedio un error");

            var userId = _userManager.GetUserId(User);
            var user = await _userService.GetUserById(userId);
            var roles = await _userManager.GetRolesAsync(user);

            if (!currentEvent.EventRoles.Any(x => roles.Any(y => y == x.RoleName)))
            {
                return BadRequest("No tiene permitido inscribirse a este evento");
            }

            var isUserSigntedToEvent = await _userEventService.IsUserSignedToEvent(userId, currentEvent.Id);

            if (isUserSigntedToEvent)
                return BadRequest("Usted ya se encuentra inscrito en este evento");

            var studentEvent = new UserEvent
            {
                UserId = userId,
                EventId = currentEvent.Id
            };
            await _userEventService.InsertUserEvent(studentEvent);
            return Ok();
        }
    }
}
