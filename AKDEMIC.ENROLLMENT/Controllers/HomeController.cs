using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.ChatViewModels;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENROLLMENT.ViewModels.HomeViewModels;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Implementations;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Laurassia.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Controllers
{
    [Authorize]
    public class HomeController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly IChatService _chatService;
        private readonly IMessageService _messageService;
        private readonly ISectionService _sectionService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ITmpEnrollmentService _tmpEnrollmentService;
        private readonly IDataTablesService _dataTablesService;
        private readonly ICareerService _careerService;
        private readonly IConfigurationService _configurationService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IPostulantService _postulantService;
        private readonly IUserService _userService;
        private readonly IStudentService _studentService;
        private readonly IStudentInformationService _studentInformationService;
        private readonly IEnrollmentTurnService _enrollmentTurnService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IApplicationTermService _applicationTermService;
        private readonly IBeginningAnnouncementService _beginningAnnouncementService;
        private readonly IUserAnnouncementService _userAnnouncementService;

        public HomeController(
            //IHubContext<AkdemicHub> hubContext,
            AkdemicContext context,
            IOptions<CloudStorageCredentials> storageCredentials,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IDataTablesService dataTablesService,
            ITmpEnrollmentService tmpEnrollmentService,
            ICareerService careerService,
            IConfigurationService configurationService,
            IWebHostEnvironment hostingEnvironment,
            IPostulantService postulantService,
            IUserService userService,
            IStudentService studentService,
            IStudentInformationService studentInformationService,
            IEnrollmentTurnService enrollmentTurnService,
            IStudentSectionService studentSectionService,
            IApplicationTermService applicationTermService,
            ITermService termService,
            IChatService chatService,
            IMessageService messageService,
            ISectionService sectionService,
            IBeginningAnnouncementService beginningAnnouncementService,
            IUserAnnouncementService userAnnouncementService
            ) : base(userManager, roleManager, termService)
        {
            //_hubContext=hubContext;
            _context = context;
            _chatService = chatService;
            _messageService = messageService;
            _sectionService = sectionService;
            _storageCredentials = storageCredentials;
            _dataTablesService = dataTablesService;
            _tmpEnrollmentService = tmpEnrollmentService;
            _careerService = careerService;
            _configurationService = configurationService;
            _hostingEnvironment = hostingEnvironment;
            _postulantService = postulantService;
            _userService = userService;
            _studentService = studentService;
            _studentInformationService = studentInformationService;
            _enrollmentTurnService = enrollmentTurnService;
            _studentSectionService = studentSectionService;
            _applicationTermService = applicationTermService;
            _beginningAnnouncementService = beginningAnnouncementService;
            _userAnnouncementService = userAnnouncementService;
        }
        /// <summary>
        /// Vista inicial del sistema donde se muestran anuncios. En caso de estudiante redirige a la matrícula en linea
        /// </summary>
        /// <returns>Vista inicial o redirecciona si es estudiante</returns>
        public async Task<IActionResult> Index()
        {
            var today = DateTime.UtcNow;
            var userId = _userManager.GetUserId(User);
            if (User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.STUDENTS))
            {
                var term = await GetActiveTerm();
                var student = await _studentService.GetStudentByUser(userId);

                var config1 = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.InstitutionalWelfareManagement.STUDENT_INFORMATION_VISIBILITY));
                var config2 = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.InstitutionalWelfareManagement.INSTITUTIONAL_WELFARE_SURVEY_VISIBILITY));

                var hasStudentInformation = await _context.StudentInformations.AnyAsync(x => x.StudentId == student.Id && x.TermId != null);

                if (config1 || config2)
                {
                    var boolConfigStudentInformationReiterative = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.InstitutionalWelfareManagement.STUDENT_INFORMATION_REITERATIVE));
                    var boolconfigStudentInformationAllStudent = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.InstitutionalWelfareManagement.STUDENT_INFORMATION_ALLSTUDENT));

                    var enrollmentTurn = await _enrollmentTurnService.GetByStudentIdAndTerm(student.Id, term.Id);

                    //Si la ficha es para todos los estudiantes
                    if (boolconfigStudentInformationAllStudent)
                    {
                        //Tiene tuno y esta dentro del turno
                        if (enrollmentTurn != null && today >= enrollmentTurn.Time)
                        {
                            var studentInformationTerm = await _studentInformationService.GetByStudentAndTerm(student.Id, term.Id);
                            //Tiene ficha socioeconomica
                            if (studentInformationTerm != null)
                            {
                                //El periodo de la ficha es el actual, pero en el turno no esta como actualizado
                                if (!enrollmentTurn.WasStudentInformationUpdated)
                                {
                                    enrollmentTurn.WasStudentInformationUpdated = true;
                                    await _enrollmentTurnService.Update(enrollmentTurn);
                                }
                            }
                            else
                            {
                                //Si la ficha es reiterativa
                                if (boolConfigStudentInformationReiterative)
                                {
                                    //No Tiene ficha este periodo
                                    if (!hasStudentInformation)
                                    {
                                        return RedirectToAction(nameof(Areas.Student.Controllers.StudentInformationController.Index), "StudentInformation", new { area = "Student" });
                                    }
                                }
                                else
                                {
                                    if (hasStudentInformation)
                                    {
                                        return RedirectToAction(nameof(Areas.Student.Controllers.StudentInformationController.Index), "StudentInformation", new { area = "Student" });
                                    }
                                }
                            }
                        }

                    }
                    else
                    {
                        //Solo para ingresantes
                        if (student.Status == ConstantHelpers.Student.States.ENTRANT)
                        {
                            //Tiene tuno y esta dentro del turno
                            if (enrollmentTurn != null && today >= enrollmentTurn.Time)
                            {
                                var studentInformationTerm = await _studentInformationService.GetByStudentAndTerm(student.Id, term.Id);
                                //Tiene ficha socioeconomica
                                if (studentInformationTerm != null)
                                {
                                    //El periodo de la ficha es el actual, pero en el turno no esta como actualizado
                                    if (!enrollmentTurn.WasStudentInformationUpdated)
                                    {
                                        enrollmentTurn.WasStudentInformationUpdated = true;
                                        await _enrollmentTurnService.Update(enrollmentTurn);
                                    }
                                }
                                else
                                {
                                    //Si la ficha es reiterativa
                                    if (boolConfigStudentInformationReiterative)
                                    {
                                        //No Tiene ficha este periodo
                                        if (!hasStudentInformation)
                                        {
                                            return RedirectToAction(nameof(Areas.Student.Controllers.StudentInformationController.Index), "StudentInformation", new { area = "Student" });
                                        }
                                    }
                                    else
                                    {
                                        if (hasStudentInformation)
                                        {
                                            return RedirectToAction(nameof(Areas.Student.Controllers.StudentInformationController.Index), "StudentInformation", new { area = "Student" });
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                if (term != null && term.PreEnrollmentStartDate < DateTime.UtcNow && DateTime.UtcNow < term.PreEnrollmentEndDate)
                {
                    return RedirectToAction(nameof(Areas.Student.Controllers.PreEnrollmentController.Index), "PreEnrollment", new { area = "Student" });
                }

                return RedirectToAction(nameof(Areas.Student.Controllers.EnrollmentController.Index), "Enrollment", new { area = "Student" });
            }

            var beginnings = await _beginningAnnouncementService.GetBeginningAnnouncements(ConstantHelpers.ANNOUNCEMENT.SYSTEM.ENROLLMENT, User);

            var userannouncement = await _userAnnouncementService.GetActive(userId);
            var model = new HomeViewModel
            {
                BeginningAnnouncements = beginnings,
                UserAnnouncement = userannouncement
            };

            return View(model);
        }
        /// <summary>
        /// Vista general de errores del sistema
        /// </summary>
        /// <param name="code">Código de error</param>
        /// <returns>Vista de errores</returns>
        [AllowAnonymous]
        [Route("error/{code}")]
        public IActionResult Error(int code)
        {
            // Get the details of the exception that occurred
            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

            if (exceptionFeature != null)
            {
                // Get which route the exception occurred at
                var routeWhereExceptionOccurred = exceptionFeature.Path;

                // Get the exception that occurred
                var exceptionThatOccurred = exceptionFeature.Error;

                // TODO: Do something with the exception
                // Log it with Serilog?
                // Send an e-mail, text, fax, or carrier pidgeon?  Maybe all of the above?
                // Whatever you do, be careful to catch any exceptions, otherwise you'll end up with a blank page and throwing a 500
            }

            // Valida si el request fue Ajax
            if (HttpContext.Request.Headers["x-requested-with"] == "XMLHttpRequest") return new ObjectResult(ConvertHelpers.ErrorCodeToText(code));

            return View();
        }
        /// <summary>
        /// Retorna la lista de postulanciones por proceso
        /// </summary>
        /// <returns>Lista de procesos</returns>
        [Route("tendencias/postulaciones")]
        public async Task<IActionResult> GetPostulantsTrends()
        {
            var postulantsPerTerm = (await _postulantService.GetAllByFacultyAndCareerAndTerm())
                .GroupBy(p => p.ApplicationTerm.Term.Name)
                .Select(p => new
                {
                    term = p.Key,
                    postulantsCount = p.Count(),
                }).ToList();
            return Ok(postulantsPerTerm);
        }
        /// <summary>
        /// Retorna lista de facultades y sus postulantes
        /// </summary>
        /// <param name="id">Id del periodo académico</param>
        /// <returns>Lista de facultades</returns>
        [Route("tendencias/{id}/facultadespostulantes")]
        public async Task<IActionResult> GetTopFacultiesPostulants(Guid id)
        {
            var topFaculties = await _postulantService.GetTopFacultiesPostulants(id);

            return Ok(topFaculties);
        }
        /// <summary>
        /// Retorna el total de matriculados por periodo académico
        /// </summary>
        /// <returns>Lista de periodos y sus matriculados</returns>
        [Route("tendencias/matriculados")]
        public async Task<IActionResult> GetEnrolledTrends()
        {
            var enrolledPerTerm = await _studentSectionService.GetEnrolledTrends();

            return Ok(enrolledPerTerm);
        }
        /// <summary>
        /// Retorna la lista de facultades y sus estudiantes matriculados
        /// </summary>
        /// <param name="id">Id del periodo académico</param>
        /// <returns>Lista de facultades</returns>
        [Route("tendencias/{id}/facultadesmatriculados")]
        public async Task<IActionResult> GetTopFacultiesEnrolled(Guid id)
        {
            var topFaculties = await _studentService.GetTopFacultiesEnrollled(id);

            return Ok(topFaculties);
        }
        /// <summary>
        /// Retorna el total de postulantes en los últimos dias
        /// </summary>
        /// <returns>Lista de dias y sus postulantes</returns>
        [Route("postulacionesdiarias")]
        public async Task<IActionResult> GetDailyPostlants()
        {
            var labels = new List<string>();
            var data = new List<int>();

            for (int i = 0; i < 10; ++i)
            {
                var date = DateTime.UtcNow.AddDays(-10 + i);
                var dateText = date.ToLocalDateFormat();
                labels.Add(dateText);
                var count = (await _postulantService.GetAllPostulants()).Count(x => x.RegisterDate.ToLocalDateFormat().Equals(dateText));
                data.Add(count);
            }
            return Ok(new { labels, data });
        }
        /// <summary>
        /// Retorna el reporte de escuelas profesionales con el mayor número de postulantes
        /// </summary>
        /// <returns>Lista de escuelas</returns>
        [Route("topcarreras")]
        public async Task<IActionResult> TopCareers()
        {
            var currentApplicationTerm = await _applicationTermService.GetActiveTerm();
            if (currentApplicationTerm == null)
            {
                currentApplicationTerm = await _applicationTermService.GetLastTerm();
                if (currentApplicationTerm == null)
                {
                    currentApplicationTerm = new ApplicationTerm()
                    {
                        StartDate = DateTime.UtcNow
                    };
                }
            }

            var postulants = (await _postulantService.GetAllPostulantsWithDataInclude(Guid.Empty, Guid.Empty))
                .Where(x => x.RegisterDate > currentApplicationTerm.StartDate)
                .GroupBy(x => x.Career.Name)
                .Select(x => new TopCareersViewModel
                {
                    Name = x.Key,
                    Number = x.Count(),
                }).OrderByDescending(x => x.Number)
                .Take(3)
                .ToList();

            return Ok(postulants);
        }
        /// <summary>
        /// Retorna el total de postulantes por medio popular
        /// </summary>
        /// <returns>Lista de medios y sus postulantes</returns>
        [Route("mediospopulares")]
        public async Task<IActionResult> PopularBroadcastMedium()
        {
            var currentApplicationTerm = await _applicationTermService.GetActiveTerm();
            if (currentApplicationTerm == null)
            {
                currentApplicationTerm = await _applicationTermService.GetLastTerm();
                if (currentApplicationTerm == null)
                {
                    currentApplicationTerm = new ApplicationTerm()
                    {
                        StartDate = DateTime.UtcNow
                    };
                }
            }

            var labels = new string[] { "Internet", "Redes Sociales", "Familia/amigos" };
            var data = new List<int>
            {
                await _postulantService.CountByDateAndBroadcastMedium(currentApplicationTerm.StartDate,ConstantHelpers.BROADCAST_MEDIUM.INTERNET),
                await _postulantService.CountByDateAndBroadcastMedium(currentApplicationTerm.StartDate,ConstantHelpers.BROADCAST_MEDIUM.SOCIAL_NETWORKS),
                await _postulantService.CountByDateAndBroadcastMedium(currentApplicationTerm.StartDate,ConstantHelpers.BROADCAST_MEDIUM.FAMILY_AND_FRIENDS),
                //await _context.Postulants.Where(x => x.RegisterDate > currentApplicationTerm.StartDate).CountAsync(x => x.BroadcastMedium.Equals(ConstantHelpers.BROADCAST_MEDIUM.INTERNET)),
                //await _context.Postulants.Where(x => x.RegisterDate > currentApplicationTerm.StartDate).CountAsync(x => x.BroadcastMedium.Equals(ConstantHelpers.BROADCAST_MEDIUM.SOCIAL_NETWORKS)),
                //await _context.Postulants.Where(x => x.RegisterDate > currentApplicationTerm.StartDate).CountAsync(x => x.BroadcastMedium.Equals(ConstantHelpers.BROADCAST_MEDIUM.FAMILY_AND_FRIENDS))
            };

            return Ok(new { labels, data });
        }
        /// <summary>
        /// Retorna la lista de rectificaciones pendientes
        /// </summary>
        /// <returns>Lista de rectificaciones</returns>
        [HttpGet("rectificaciones-pendientes")]
        public async Task<IActionResult> GetPendingRectifications()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tmpEnrollmentService.GetPendingRectificactionsDatatable(sentParameters, User);
            return Ok(result);
        }
        /// <summary>
        /// Método general para la descarga de imágenes en el sistema
        /// </summary>
        /// <param name="path"></param>
        /// <returns>Imagen</returns>
        [AllowAnonymous]
        [HttpGet("imagenes/{*path}")]
        public async Task DownloadImage(string path)
        {
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                await storage.TryDownload(mem, "", path);

                // Download file
                var fileName = Path.GetFileName(path);
                var text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";

                if (Path.GetExtension(fileName) == ".svg")
                    HttpContext.Response.ContentType = "image/svg+xml";

                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }
        /// <summary>
        /// Método general para la descarga de documentos adjuntos
        /// </summary>
        /// <param name="path">Ruta del archivo</param>
        /// <returns>Archivo adjunto</returns>
        [HttpGet("descargar/{*path}")]
        public async Task DownloadFile(string path)
        {
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.INTRANET_FILES, path);

                // Download file
                string fileName = Path.GetFileName(path);
                string text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }
        /// <summary>
        /// Retorna las conexiones disponibles del estudiante
        /// </summary>
        /// <returns></returns>
        [HttpGet("getUserConection")]
        public async Task<IActionResult> GetUserOnConnected()
        {

            //var connectedUser = await _userManager.GetUserAsync(User);
            //if (!UserHandler.ConnectedIds.Any(x => x == connectedUser.Id))
            //{
            //    UserHandler.ConnectedIds.Add(connectedUser.Id);
            //}
            //var resultuser = new ConnectedUsersViewModels
            //{
            //    Id = connectedUser.Id,
            //    User = connectedUser.FullName
            //};
            //foreach (var item in UserHandler.ConnectedIds)
            //{
            //    if (item != connectedUser.Id)
            //    {
            //        await _hubContext.Clients.Users(item).SendAsync("UserHasBeenConnected", resultuser);
            //    }

            //}

            return Ok();
        }
        /// <summary>
        /// Método para enviar un nuevo mensaje a través del chat en tiempo real
        /// </summary>
        /// <param name="model">Modelo con información del mensaje</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("chat/send")]
        public async Task<IActionResult> SendMessage(SendingMessage model)
        {
            //Si ya existe un chat, agregar el mensaje a ese chat
            //Si no , crear el chat con el nuevo mensaje
            var userId = _userManager.GetUserId(User);
            var admin = await _userService.GetByUserName(ConstantHelpers.ROLES.SUPERADMIN);

            var query = _context.SupportChats.AsQueryable();

            if (userId != null)
                query = query.Where(x => x.EmisorId == userId);

            if (admin.Id != null)
                query = query.Where(x => x.ReceptorId == admin.Id);

            var oldChat = await query.FirstOrDefaultAsync();

            var message = new SupportMessage
            {
                Description = model.message,
                Fecha = DateTime.UtcNow,
                UserId = userId,
            };

            if (oldChat != null) //Existe el chat, agregamos solo el mensaje
            {
                message.SupportChatId = oldChat.Id;
                await _context.SupportMessages.AddAsync(message);
                await _context.SaveChangesAsync();

                return Ok();
            }
            else //No existe el chat, creamos el chat y agregamos el mensaje
            {
                var chat = new SupportChat
                {
                    EmisorId = userId,
                    ReceptorId = admin.Id,
                    Mensaje = new List<SupportMessage>(),
                };
                chat.Mensaje.Add(message);
                await _context.SupportChats.AddAsync(chat);
                await _context.SaveChangesAsync();

                //await _hubContext.Clients.User(userId).SendAsync("ReceiveMessageSupport", userId, "En unos momentos estaremos respondiendo a tu consulta.");
                return Ok(true);
            }
        }
        /// <summary>
        /// Retorna la lista de mensajes del usuario
        /// </summary>
        /// <returns>Lista de mensajes-</returns>
        [HttpGet("chat/get")]
        public async Task<IActionResult> GetMessages()
        {
            var admin = await _userService.GetByUserName(ConstantHelpers.ROLES.SUPERADMIN);
            var userId = _userManager.GetUserId(User);

            //Para teneder los enviados o recibidos , solo deberiamos cambiar el orden del receptor o emisor
            var sendedChats = await _context.SupportChats
                   .Include(x => x.Mensaje)
                   .FirstOrDefaultAsync(x => x.ReceptorId == admin.Id && x.EmisorId == userId);

            var sendedModel = new List<ObtainMessagesViewModel>();

            if (sendedChats != null)
            {
                sendedModel = sendedChats.Mensaje
                    .Where(x => x.Description != null)
                    .OrderByDescending(x => x.Fecha)
                    .Select(y => new ObtainMessagesViewModel
                    {
                        MessageDate = y.Fecha,
                        isSend = true,
                        message = y.Description
                    }).Take(10).ToList();
            }

            var recievedChats = await _context.SupportChats
                 .Include(x => x.Mensaje)
                 .FirstOrDefaultAsync(x => x.ReceptorId == userId && x.EmisorId == admin.Id);

            var recievedModel = new List<ObtainMessagesViewModel>();
            if (recievedChats != null)
            {
                recievedModel = recievedChats.Mensaje
                    .Where(x => x.Description != null)
                    .OrderByDescending(x => x.Fecha)
                    .Select(y => new ObtainMessagesViewModel
                    {
                        MessageDate = y.Fecha,
                        isSend = false,
                        message = y.Description
                    }).Take(10).ToList();
            }

            var allMessages = new List<ObtainMessagesViewModel>();

            if (sendedModel != null && recievedModel != null)
            {
                allMessages = sendedModel.Union(recievedModel).OrderBy(x => x.MessageDate).ToList();
            }
            else
            {
                if (sendedModel == null && recievedModel == null)
                {
                    allMessages = null;
                }
                else if (sendedModel == null)
                {
                    allMessages = (recievedModel).OrderBy(x => x.MessageDate).ToList();
                }
                else if (recievedModel == null)
                {
                    allMessages = (sendedModel).OrderBy(x => x.MessageDate).ToList();
                }
            }

            return Ok(allMessages);
        }
        /// <summary>
        /// Muestra la ayuda que indico el usuario para la recuperación de su clave
        /// </summary>
        /// <param name="UserWeb">Código de usuario web</param>
        /// <param name="UserName">Código de usuario</param>
        /// <returns>Texto</returns>
        [AllowAnonymous]
        [HttpPost("pista-contrasena")]
        public async Task<IActionResult> ShowPasswordHint(string UserWeb, string UserName)
        {
            var passwordHint = await _userService.ShowPasswordHint(UserName, UserWeb);

            if (passwordHint == null) return BadRequest();

            return Ok(passwordHint);
        }

        [AllowAnonymous]
        [HttpGet("img-login-sistema")]
        public async Task LoginBackgroundImage()
        {
            var path = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.LOGIN_BACKGROUND_IMAGE);

            using (var mem = new MemoryStream())
            {
                if (string.IsNullOrEmpty(path))
                {
                    path = Path.Combine(_hostingEnvironment.WebRootPath, @"images/login/login.jpg");

                    using (var file = new FileStream(path, FileMode.Open))
                    {
                        await file.CopyToAsync(mem);
                    }
                }
                else
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    await storage.TryDownload(mem, "", path);
                }

                // Download file
                var fileName = Path.GetFileName(path);
                var text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }
    }
}
