using AKDEMIC.ADMISSION.Areas.Admin.ViewModels.AdmissionExamViewModels;
using AKDEMIC.ADMISSION.Areas.Admission.ViewModels.PostulantViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Admin")]
    [Route("admin/examen-admision")]
    public class AdmissionExamController : BaseController
    {
        private readonly IConverter _dinkConverter;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;
        private readonly IAdmissionExamService _admissionExamService;
        private readonly IAdmissionExamClassroomService _admissionExamClassroomService;
        private readonly IAdmissionExamClassroomTeacherService _admissionExamClassroomTeacherService;
        private readonly IAdmissionExamClassroomCareerService _admissionExamClassroomCareerService;
        private readonly IAdmissionExamClassroomPostulantService _admissionExamClassroomPostulantService;
        private readonly IAdmissionExamApplicationTermService _admissionExamApplicationTermService;
        private readonly IAdmissionExamPostulantGradeService _admissionExamPostulantGradeService;
        private readonly IPostulantService _postulantService;
        private readonly IClassroomService _classroomService;
        private readonly ITeacherService _teacherService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IUserService _userService;
        private readonly AkdemicContext _context;
        private readonly IAdmissionExamChannelService _admissionExamChannelService;
        public AdmissionExamController(
            IConverter dinkConverter,
            IWebHostEnvironment environment,
            IViewRenderService viewRenderService,
            IDataTablesService dataTablesService,
            IAdmissionExamService admissionExamService,
            IAdmissionExamClassroomService admissionExamClassroomService,
            IAdmissionExamClassroomPostulantService admissionExamClassroomPostulantService,
            IAdmissionExamClassroomTeacherService admissionExamClassroomTeacherService,
            IAdmissionExamClassroomCareerService admissionExamClassroomCareerService,
            IPostulantService postulantService,
            IClassroomService classroomService,
             IOptions<CloudStorageCredentials> storageCredentials,
            IAdmissionExamApplicationTermService admissionExamApplicationTermService,
            IAdmissionExamPostulantGradeService admissionExamPostulantGradeService,
            IConfigurationService configurationService,
            ITeacherService teacherService,
            IUserService userService,
            AkdemicContext context,
            IAdmissionExamChannelService admissionExamChannelService
            ) : base(configurationService, dataTablesService)
        {
            _storageCredentials = storageCredentials;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _admissionExamApplicationTermService = admissionExamApplicationTermService;
            _admissionExamPostulantGradeService = admissionExamPostulantGradeService;
            _admissionExamService = admissionExamService;
            _admissionExamClassroomService = admissionExamClassroomService;
            _admissionExamClassroomPostulantService = admissionExamClassroomPostulantService;
            _admissionExamClassroomTeacherService = admissionExamClassroomTeacherService;
            _admissionExamClassroomCareerService = admissionExamClassroomCareerService;
            _postulantService = postulantService;
            _classroomService = classroomService;
            _teacherService = teacherService;
            _userService = userService;
            _context = context;
            _admissionExamChannelService = admissionExamChannelService;
        }

        /// <summary>
        /// Retorna la vista inicial de la gestión de exámenes
        /// </summary>
        /// <returns>La vista inicial de la gestión</returns>
        public async Task<IActionResult> Index()
        {
            var showChannelSelect = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.ADMISSION_EXAM_ALLOW_CHANNEL_SELECTION));
            var model = new AdmissionExamViewModel
            {
                AllowChannelSelection = showChannelSelect
            };
            return View(model);
        }
        /// <summary>
        /// Recibe los filtros del usuario y retorna la lista de exámenes creados segun estos
        /// </summary>
        /// <param name="termId">Id del proceso de admisión</param>
        /// <param name="search">Término a buscar en el nombre de los exámenes</param>
        /// <returns>Lista de exámenes</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid? termId, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _admissionExamService.GetAdmissionExamDatatable(sentParameters, termId, search);
            return Ok(result);
        }
        /// <summary>
        /// Recibe los datos del nuevo examen y lo crea
        /// </summary>
        /// <param name="model">Objeto con los parámetros del nuevo examen</param>
        /// <returns>Retorna el Id del nuevo examen</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreateAdmissionExam(AdmissionExamViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();

            //validar aqui si es principal
            if (model.IsPrincipal)
            {
                foreach (var item in model.ApplicationTerms)
                {
                    var hasprincipal = await _admissionExamApplicationTermService.HasPrincipal(item);
                    if (hasprincipal)
                        return BadRequest("Uno de los procesos ya cuenta con un exámen principal.");
                }
            }

            var admissionExam = new AdmissionExam
            {
                Code = model.Code,
                Name = model.Name,
                Weight = model.Weight,
                IsPrincipal = model.IsPrincipal,
                MinimumScore = model.MinimumScore,
                DateEvaluation = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.Date)
            };

            if (model.Channels.Any())
            {
                admissionExam.AdmissionExamChannels = model.Channels
                    .Select(x => new AdmissionExamChannel
                    {
                        AdmissionExam = admissionExam,
                        ChannelId = x
                    }).ToList();
            }

            await _admissionExamService.Insert(admissionExam);


            var admissionExamTerms = new List<AdmissionExamApplicationTerm>();

            foreach (var item in model.ApplicationTerms)
            {
                var examTerm = new AdmissionExamApplicationTerm
                {
                    AdmissionExamId = admissionExam.Id,
                    ApplicationTermId = item
                };

                admissionExamTerms.Add(examTerm);
            }

            await _admissionExamApplicationTermService.InsertRange(admissionExamTerms);

            return Ok(new
            {
                id = admissionExam.Id
            });
        }
        /// <summary>
        /// Retorna la información básica del examen para su edición
        /// </summary>
        /// <param name="id">Id del examen a mostrar</param>
        /// <returns>Vista de edición del examen</returns>
        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var admissionExam = await _admissionExamService.GetWithData(id);
            var showChannelSelect = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.ADMISSION_EXAM_ALLOW_CHANNEL_SELECTION));

            var admissionExamViewModel = new AdmissionExamViewModel
            {
                Id = admissionExam.Id,
                Code = admissionExam.Code,
                Name = admissionExam.Name,
                Date = $"{admissionExam.DateEvaluation:dd/MM/yyyy}",
                Weight = admissionExam.Weight,
                MinimumScore = admissionExam.MinimumScore,
                IsPrincipal = admissionExam.IsPrincipal,
                ApplicationTerms = admissionExam.AdmissionExamApplicationTerms.Select(x => x.ApplicationTermId).ToList(),
                AllowChannelSelection = showChannelSelect,
                Channels = admissionExam.AdmissionExamChannels.Select(x => x.ChannelId).ToList(),
            };

            return View(admissionExamViewModel);
        }
        /// <summary>
        /// Edita un examen de admisión según los parámetros enviados
        /// </summary>
        /// <param name="model">Parámetros actualizados del examen</param>
        /// <returns>Retorna un código de estado 200</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> UpdateAdmissionExam(AdmissionExamViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var admissionExam = await _admissionExamService.GetWithData(model.Id);
            admissionExam.Code = model.Code;
            admissionExam.Name = model.Name;
            admissionExam.Weight = model.Weight;
            admissionExam.IsPrincipal = model.IsPrincipal;
            admissionExam.MinimumScore = model.MinimumScore;
            admissionExam.DateEvaluation = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.Date);
            //validar aqui si es principal

            if (model.IsPrincipal)
            {
                foreach (var item in model.ApplicationTerms)
                {
                    var hasprincipal = await _admissionExamApplicationTermService.HasPrincipal(item, model.Id);
                    if (hasprincipal)
                        return BadRequest("Uno de los procesos ya cuenta con un exámen principal.");
                }
            }

            var currentChannels = await _context.AdmissionExamChannels.Where(x => x.AdmissionExamId == model.Id).ToListAsync();
            _context.AdmissionExamChannels.RemoveRange(currentChannels);
            var admissionExamChannels = model.Channels
                    .Select(x => new AdmissionExamChannel
                    {
                        AdmissionExamId = admissionExam.Id,
                        ChannelId = x
                    }).ToList();
            await _context.AdmissionExamChannels.AddRangeAsync(admissionExamChannels);
            await _context.SaveChangesAsync();

            await _admissionExamApplicationTermService.DeleteApplicationTermsByAdmissionExamId(model.Id);

            var list = model.ApplicationTerms
                    .Select(x => new AdmissionExamApplicationTerm
                    {
                        AdmissionExamId = model.Id,
                        ApplicationTermId = x
                    }).ToList();
            var newList = new List<AdmissionExamApplicationTerm>();
            foreach (var item in list)
            {
                var exist = await _admissionExamApplicationTermService.AnyByExamIdAndAppTermId(model.Id, item.ApplicationTermId);
                if (!exist)
                {
                    newList.Add(new AdmissionExamApplicationTerm
                    {
                        AdmissionExamId = model.Id,
                        ApplicationTermId = item.ApplicationTermId
                    });
                }
            }
            await _admissionExamApplicationTermService.InsertRange(newList);
            return Ok();
        }
        /// <summary>
        /// Elimina un examen de admisión según el Id enviado
        /// </summary>
        /// <param name="model">Objeto con el Id del examen a borrar</param>
        /// <returns>Código de estado 200</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> DeleteAdmissionExam(Guid id)
        {
            await _admissionExamService.DeleteExamById(id);
            return Ok();
        }


        #region Gestion Aulas
        /// <summary>
        /// Recibe un Id del examen y retorna la vista de asignación de aulas
        /// </summary>
        /// <param name="id">Id del examen seleccionado</param>
        /// <returns>Vista de asignación de aulas</returns>
        [HttpGet("asignacion/{id}")]
        public async Task<IActionResult> ClassroomManagement(Guid id)
        {
            var enableRandomTeacher = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.ENABLE_RANDOM_TEACHER_ASSIGNMENT));
            var type = byte.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.EXAMN_POSTULANT_ASSIGNMENT_TYPE));

            var query = await _admissionExamService.GetClassroomManagement(id);
            var model = query
                .Select(x => new ClassroomManagementViewModel
                {
                    Id = x.Id,
                    Exam = $"{x.Code} - {x.Name}",
                    Date = x.DateEvaluation.ToLocalDateFormat(),
                    Time = x.DateEvaluation.ToLocalTimeFormat(),
                    HasStudentsAsigned = x.AdmissionExamClassrooms.Any(y => y.Postulants.Any()),
                    EnableRandomTeacher = enableRandomTeacher,
                    EnablePostulantUpload = type == 3
                }).FirstOrDefault();

            return View(model);
        }
        /// <summary>
        /// Obtiene la lista completa de aulas asignadas al examen
        /// </summary>
        /// <param name="id">Id del examen de admisión</param>
        /// <returns>Data de aulas asignadas</returns>
        [HttpGet("asignacion/{id}/aulas/get")]
        public async Task<IActionResult> GetClassrooms(Guid id)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _admissionExamClassroomService.GetClassroomsDatatable(parameters, id);
            return Ok(result);
        }
        /// <summary>
        /// Obtiene la lista de postulantes relacionados al proceso de admisión del examen
        /// </summary>
        /// <param name="id">Id del examen de admisión</param>
        /// <returns>Data de postulantes</returns>
        [HttpGet("asignacion/{id}/postulantes/get")]
        public async Task<IActionResult> GetPostulants(Guid id)
        {
            var data = await GetPostulantList(id);
            var filterRecords = data.Count;

            var result = GetDataTablePaginationObject(filterRecords, data);
            return Ok(result);
        }
        /// <summary>
        /// Obtiene la lista de docentes asignados al examen
        /// </summary>
        /// <param name="id">Id del examen de admisión</param>
        /// <returns>Lista de docentes</returns>
        [HttpGet("asignacion/{id}/docentes/get")]
        public async Task<IActionResult> GetTeachers(Guid id)
        {
            var admissionExam = await _admissionExamService.GetWithData(id);
            var showClassroom = admissionExam.DateEvaluation <= DateTime.UtcNow;

            var teachers = await _admissionExamClassroomTeacherService.GetByAdmissionExamId(id);
            var classrooms = (await _admissionExamClassroomService.GetAllByExam(id))
                .Select(x => new
                {
                    x.Id,
                    Classroom = $"{x.Classroom.Building.Name} - {x.Classroom.Description} - {x.Classroom.Code}",
                    Campus = x.Classroom.Building.Campus.Name
                }).ToList();

            var data = teachers
                .OrderBy(x => x.User.FullName)
                .Select(x => new
                {
                    id = x.Id,
                    user = x.User.UserName,
                    name = x.User.FullName,
                    Classroom = x.AdmissionExamClassroomId.HasValue ?
                        showClassroom ? classrooms.FirstOrDefault(y => y.Id == x.AdmissionExamClassroomId).Classroom
                        : "???" : "---",
                    Campus = x.AdmissionExamClassroomId.HasValue ?
                        showClassroom ? classrooms.FirstOrDefault(y => y.Id == x.AdmissionExamClassroomId).Campus
                        : "???" : "---"
                })
                .ToList();

            var filterRecords = data.Count;
            var result = GetDataTablePaginationObject(filterRecords, data);

            return Ok(result);
        }
        /// <summary>
        /// Recibe el Id del examen y retorna la lista de docentes disponibles para asignar
        /// </summary>
        /// <param name="id">Id del examen de admisión</param>
        /// <param name="term">Texto a filtrar en la búsqueda de docentes</param>
        /// <returns>Data de docentes disponibles</returns>
        [HttpGet("asignacion/{id}/docentes-disponibles/get")]
        public async Task<IActionResult> GetAvailableTeachers(Guid id, string term)
        {
            var users = await _admissionExamClassroomTeacherService.GetByAdmissionExamId(id);
            //var result = await _teacherService.SearchTeacherByTerm(term, users.Select(x => x.UserId).ToList());
            var result = await _userService.GetNonStudentUsersSelect2(term, users.Select(x => x.UserId).ToList());

            return Ok(new
            {
                items = result,
            });
        }
        /// <summary>
        /// Asigna a los docentes seleccionados al examen de admisión
        /// </summary>
        /// <param name="id">Id del examen de admisión</param>
        /// <param name="teachers">Ids de los docentes a asignar</param>
        /// <returns>Código de estado 200</returns>
        [HttpPost("asignacion/{id}/docentes/crear")]
        public async Task<IActionResult> AddExamClassroomTeachers(Guid id, List<string> teachers)
        {
            var admissionExam = await _admissionExamService.GetWithData(id);

            if (!teachers.Any()) return BadRequest("Debe seleccionar por lo menos un docente");

            var currentUsers = await _admissionExamClassroomTeacherService.GetByAdmissionExamId(id);

            var newUsers = teachers
                .Where(x => !currentUsers.Any(y => y.UserId == x))
                .Select(x => new AdmissionExamClassroomTeacher
                {
                    UserId = x,
                    AdmissionExamId = id
                }).ToList();

            await _admissionExamClassroomTeacherService.InsertRange(newUsers);

            return Ok();
        }
        /// <summary>
        /// Método para eliminar la asignación de un docente
        /// </summary>
        /// <param name="id">Id de la relación entre docente y aula</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("asignacion/docentes/eliminar")]
        public async Task<IActionResult> DeleteExamClassroomTeacher(Guid id)
        {
            await _admissionExamClassroomTeacherService.DeleteById(id);
            return Ok();
        }
        /// <summary>
        /// Método para asignar los docentes a las aulas de manera aleatoria
        /// </summary>
        /// <param name="id">Id del examen de admisión</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("asignacion/docentes/asignar")]
        public async Task<IActionResult> AssignTeachers(Guid id)
        {
            var classrooms = await _admissionExamClassroomService.GetClassroomsListById(id);
            if (!classrooms.Any()) return BadRequest("Debe asignar aulas al examen primero.");
            classrooms = classrooms.OrderBy(x => Guid.NewGuid()).ToList();

            var classroomTeachers = await _admissionExamClassroomTeacherService.GetByAdmissionExamId(id);
            var index = 0;

            foreach (var teacher in classroomTeachers)
            {
                teacher.AdmissionExamClassroomId = classrooms[index].Id;
                index++;
                if (index >= classrooms.Count) index = 0;
            }

            await _admissionExamClassroomTeacherService.UpdateRange(classroomTeachers);
            return Ok();
        }

        [HttpGet("asignacion/{id}/docentes/generar-carne")]
        public async Task<IActionResult> DownloadTeacherCards(Guid id)
        {
            var img = Path.Combine(_hostingEnvironment.WebRootPath, @"images\demo\user.png");
            var classroomTeachers = await _admissionExamClassroomTeacherService.GetByAdmissionExamId(id);

            var model = classroomTeachers
                .Select(x => new EntryCardViewModel
                {
                    Name = x.User.Name,
                    LastName = $"{x.User.PaternalSurname} {x.User.MaternalSurname}",
                    Code = x.User.UserName,
                    //Career = x.Career.Name,
                    //Faculty = x.Career.Faculty.Name,
                    Dni = x.User.Document ?? x.User.Dni,
                    Photo = x.User.Picture != null ? GeneralHelpers.GetImageForStringPartialView(_storageCredentials, x.User.Picture).Result : img
                })
                .ToList();


            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 0, Bottom = 0, Left = 0, Right = 0 },
                DocumentTitle = $"Carne de Supervisores - {DateTime.UtcNow.ToLocalDateTimeFormat()}"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/AdmissionExam/TeacherCardReport.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            var filename = $"{globalSettings.DocumentTitle}.pdf";

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"{filename}\"";

            return File(fileByte, "application/pdf");
        }
        /// <summary>
        /// Recibe los parámetros de la nueva aula y la asigna al examen de admisión
        /// </summary>
        /// <param name="id">Id del examen de admisión</param>
        /// <param name="model">Parámetros del aula</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("asignacion/{id}/aulas/crear")]
        public async Task<IActionResult> AddExamClassroom(Guid id, AddExamClassroomViewModel model)
        {
            var exist = await _admissionExamClassroomService.Any(id, model.ClassroomId);

            if (exist) return BadRequest("El aula seleccionada ya esta asignada");

            var admissionExamClassroom = new AdmissionExamClassroom
            {
                AdmissionExamId = id,
                ClassroomId = model.ClassroomId,
                Vacancies = model.Vacancies,
                Teachers = model.Teachers != null ? model.Teachers
                .Select(x => new AdmissionExamClassroomTeacher
                {
                    UserId = x
                }).ToList() : null,
                Careers = model.Careers != null ? model.Careers
                .Select(x => new AdmissionExamClassroomCareer
                {
                    CareerId = x
                }).ToList() : null
            };

            await _admissionExamClassroomService.Insert(admissionExamClassroom);

            return Ok();
        }
        /// <summary>
        /// Método para cargar la lista completa de aulas de un pabellón al examen
        /// </summary>
        /// <param name="id">Id del examen de admisión</param>
        /// <param name="model">Parámetros del pabellón y vacantes por aula</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("asignacion/{id}/pabellon/cargar")]
        public async Task<IActionResult> AddBuilding(Guid id, AddBuildingViewModel model)
        {
            var classrooms = await _classroomService.GetAllByBuildingId(model.BuildingId);

            var examClassrooms = new List<AdmissionExamClassroom>();

            foreach (var item in classrooms)
            {
                var exist = await _admissionExamClassroomService.Any(id, item.Id);

                if (!exist)
                {
                    var admissionExamClassroom = new AdmissionExamClassroom
                    {
                        AdmissionExamId = id,
                        ClassroomId = item.Id,
                        Vacancies = model.Vacancies,
                        Careers = model.Careers != null ?
                        model.Careers
                        .Select(x => new AdmissionExamClassroomCareer
                        {
                            CareerId = x
                        }).ToList() : null
                    };

                    examClassrooms.Add(admissionExamClassroom);
                };
            }
            await _admissionExamClassroomService.InsertRange(examClassrooms);

            return Ok();
        }
        /// <summary>
        /// Recibe los nuevos datos del aula y los edita
        /// </summary>
        /// <param name="id">Id del examen de admisión</param>
        /// <param name="model">Parámetros del aula</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("asignacion/{id}/aulas/editar")]
        public async Task<IActionResult> EditExamClassroom(Guid id, EditExamClassroomViewModel model)
        {
            var admissionExamClassroom = await _admissionExamClassroomService.Get(model.Id);

            admissionExamClassroom.ClassroomId = model.ClassroomId;

            admissionExamClassroom.Vacancies = model.Vacancies;

            await _admissionExamClassroomTeacherService.DeleteByAdmissionExamClassroomId(model.Id);
            await _admissionExamClassroomCareerService.DeleteByAdmissionExamClassroomId(model.Id);

            if (model.Teachers != null && model.Teachers.Any())
            {
                var newTeachers = model.Teachers
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Select(x => new AdmissionExamClassroomTeacher
                    {
                        AdmissionExamClassroomId = model.Id,
                        UserId = x
                    }).ToList();
                await _admissionExamClassroomTeacherService.InsertRange(newTeachers);
            }

            var newCareers = model.Careers
                .Select(x => new AdmissionExamClassroomCareer
                {
                    AdmissionExamClassroomId = model.Id,
                    CareerId = x
                }).ToList();
            await _admissionExamClassroomCareerService.InsertRange(newCareers);

            return Ok();
        }
        /// <summary>
        /// Método para eliminar el aula seleccionada del examen
        /// </summary>
        /// <param name="id">Id de la relación entre el examen y el aula</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("asignacion/aulas/eliminar")]
        public async Task<IActionResult> DeleteExamClassroom(Guid id)
        {
            var admissionExamClassroom = await _admissionExamClassroomService.Get(id);

            await _admissionExamClassroomTeacherService.DeleteByAdmissionExamClassroomId(admissionExamClassroom.Id);
            await _admissionExamClassroomCareerService.DeleteByAdmissionExamClassroomId(admissionExamClassroom.Id);

            await _admissionExamClassroomService.Delete(admissionExamClassroom);

            return Ok();
        }
        /// <summary>
        /// Método para asignar a los postulantes de forma aleatoria a las aulas
        /// </summary>
        /// <param name="id">Id del examen de admisión</param>
        /// <returnsCódigo de estado HTTP></returns>
        [HttpPost("asignacion/postulantes/asignar")]
        public async Task<IActionResult> AssignPostulants(Guid id)
        {
            var admissionExam = await _admissionExamService.GetWithData(id);
            var currentClassroomPostulants = await _admissionExamClassroomPostulantService.GetStudentClassroom(id);
            if (currentClassroomPostulants.Any())
                _admissionExamClassroomPostulantService.RemoveRange(currentClassroomPostulants);

            var classrooms = await _admissionExamClassroomService.GetClassroomsListById(id);
            if (!classrooms.Any()) return BadRequest("Debe asignar aulas al examen primero.");

            var postulants = await _postulantService.GetPostulantAdmission(admissionExam);
            var postulantCareers = postulants
                .GroupBy(x => x.CareerId)
                .Select(x => new
                {
                    Id = x.Key,
                    Count = x.Count(),
                }).ToList();

            var usedClassrooms = new Dictionary<Guid, int>();
            foreach (var item in postulantCareers)
            {
                var pendingPostulants = item.Count;

                var availableClassrooms = classrooms
                    .Where(x => x.Careers.Any(y => y.CareerId == item.Id))
                    .OrderBy(x => x.Careers.Count)
                    .ThenByDescending(x => x.Vacancies)
                    .ToList();

                foreach (var classroom in availableClassrooms)
                {
                    if (pendingPostulants == 0) continue;

                    if (usedClassrooms.ContainsKey(classroom.Id))
                    {
                        if (classroom.Vacancies == usedClassrooms[classroom.Id])
                            continue;

                        if (pendingPostulants <= classroom.Vacancies - usedClassrooms[classroom.Id])
                        {
                            usedClassrooms[classroom.Id] += pendingPostulants;
                            pendingPostulants = 0;
                        }
                        else
                        {
                            usedClassrooms[classroom.Id] = classroom.Vacancies;
                            pendingPostulants -= (classroom.Vacancies - usedClassrooms[classroom.Id]);
                        }
                    }
                    else
                    {
                        if (pendingPostulants <= classroom.Vacancies)
                        {
                            usedClassrooms.Add(classroom.Id, pendingPostulants);
                            pendingPostulants = 0;
                        }
                        else
                        {
                            usedClassrooms.Add(classroom.Id, classroom.Vacancies);
                            pendingPostulants -= classroom.Vacancies;
                        }
                    }
                }

                availableClassrooms = classrooms
                    .Where(x => x.Careers.Count == 0)
                    .OrderByDescending(x => x.Vacancies)
                    .ToList();

                foreach (var classroom in availableClassrooms)
                {
                    if (pendingPostulants == 0) continue;

                    if (usedClassrooms.ContainsKey(classroom.Id))
                    {
                        if (classroom.Vacancies == usedClassrooms[classroom.Id])
                            continue;

                        if (pendingPostulants <= classroom.Vacancies - usedClassrooms[classroom.Id])
                        {
                            usedClassrooms[classroom.Id] += pendingPostulants;
                            pendingPostulants = 0;
                        }
                        else
                        {
                            usedClassrooms[classroom.Id] = classroom.Vacancies;
                            pendingPostulants -= (classroom.Vacancies - usedClassrooms[classroom.Id]);
                        }
                    }
                    else
                    {
                        if (pendingPostulants <= classroom.Vacancies)
                        {
                            usedClassrooms.Add(classroom.Id, pendingPostulants);
                            pendingPostulants = 0;
                        }
                        else
                        {
                            usedClassrooms.Add(classroom.Id, classroom.Vacancies);
                            pendingPostulants -= classroom.Vacancies;
                        }
                    }
                }

                if (pendingPostulants > 0)
                    return BadRequest("No cuenta con la capacidad suficiente para todos los postulantes.");
            }

            //if (classrooms.Sum(x => x.Vacancies) < postulants.Count) return BadRequest("No cuenta con la capacidad suficiente para todos los postulantes.");

            var type = byte.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.EXAMN_POSTULANT_ASSIGNMENT_TYPE));
            var classroomPostulants = new List<AdmissionExamClassroomPostulant>();

            usedClassrooms = new Dictionary<Guid, int>();

            //La asignación de postulantes será de forma aleatoria
            if (type == 1)
            {
                foreach (var career in postulantCareers)
                {
                    var availableClassrooms = classrooms
                       .Where(x => x.Careers.Any(y => y.CareerId == career.Id))
                       .OrderBy(x => x.Careers.Count)
                       .ThenByDescending(x => x.Vacancies)
                       .ToList();

                    availableClassrooms.AddRange(classrooms
                        .Where(x => x.Careers.Count == 0)
                        .OrderByDescending(x => x.Vacancies)
                        .ToList());

                    if (availableClassrooms.Count == 0)
                        continue;

                    var index = 0;
                    var careerPostulants = postulants.Where(x => x.CareerId == career.Id).ToList();

                    foreach (var postulant in careerPostulants)
                    {
                        var assigned = false;
                        var classRoomWeights = new List<ClassRoomWeight>();

                        while (!assigned)
                        {
                            var postulantsCount = classroomPostulants.Where(x => x.AdmissionExamClassroomId == availableClassrooms[index].Id).Count();

                            if (availableClassrooms[index].Vacancies > postulantsCount)
                            {
                                //buscar parentescos
                                var weight = AveragWeightForRelationship(classroomPostulants, availableClassrooms[index].Id, postulant.Id, postulant.PaternalSurname, postulant.MaternalSurname);
                                if (weight > 0)
                                {
                                    ////buscar si lo salte anteriormente
                                    var classRoomWeightsCount = classRoomWeights.Where(x => x.PostulantId == postulant.Id).Count();

                                    if (classRoomWeightsCount == availableClassrooms.Count)
                                    {
                                        //selecciono el indice que tiene menos peso
                                        var orderedClassRoomWeight = classRoomWeights
                                            .Where(x => x.PostulantId == postulant.Id)
                                            .Select(x => new
                                            {
                                                x.Index,
                                                x.Weight,
                                                AvailableVacancies = availableClassrooms[x.Index].Vacancies
                                                - classroomPostulants.Where(y => y.AdmissionExamClassroomId == availableClassrooms[x.Index].Id).Count()
                                            })
                                            .ToList();

                                        var classroom = orderedClassRoomWeight.Where(x => x.AvailableVacancies > 0).OrderBy(x => x.Weight).FirstOrDefault();

                                        if (classroom == null)
                                            return BadRequest("No cuenta con la capacidad suficiente para todos los postulantes.");

                                        var classroomPostulant = new AdmissionExamClassroomPostulant
                                        {
                                            AdmissionExamClassroomId = availableClassrooms[classroom.Index].Id,
                                            Postulant = postulant,
                                            Seat = postulantsCount + 1

                                        };
                                        classroomPostulants.Add(classroomPostulant);
                                        assigned = true;
                                    }
                                    else
                                    {
                                        //agrego a los que estoy saltando para otras aulas
                                        classRoomWeights.Add(new ClassRoomWeight
                                        {
                                            PostulantId = postulant.Id,
                                            Index = index,
                                            Weight = weight
                                        });
                                    }
                                }
                                else
                                {
                                    var classroomPostulant = new AdmissionExamClassroomPostulant
                                    {
                                        AdmissionExamClassroomId = availableClassrooms[index].Id,
                                        //PostulantId = postulant.Id,
                                        Postulant = postulant,
                                        Seat = postulantsCount + 1
                                    };

                                    classroomPostulants.Add(classroomPostulant);
                                    assigned = true;
                                }
                            }

                            index++;
                            if (index >= availableClassrooms.Count) index = 0;
                        }
                    }
                }
            }
            else if (type == 2)//La asignación sera en orden alfabético
            {
                postulants = postulants.OrderBy(x => x.FullName).ToList();

                foreach (var career in postulantCareers)
                {
                    var availableClassrooms = classrooms
                       .Where(x => x.Careers.Any(y => y.CareerId == career.Id))
                       .Select(x => new
                       {
                           x.Id,
                           Careers = x.Careers.Count,
                           x.Vacancies,
                           Available = x.Vacancies - classroomPostulants.Where(y => y.AdmissionExamClassroomId == x.Id).Count()
                       })
                       .OrderBy(x => x.Careers)
                       .ThenByDescending(x => x.Available)
                       .ToList();

                    availableClassrooms.AddRange(classrooms
                        .Where(x => x.Careers.Count == 0)
                        .Select(x => new
                        {
                            x.Id,
                            Careers = x.Careers.Count,
                            x.Vacancies,
                            Available = x.Vacancies - classroomPostulants.Where(y => y.AdmissionExamClassroomId == x.Id).Count()
                        })
                       .OrderByDescending(x => x.Available)
                       .ToList());

                    if (availableClassrooms.Count == 0)
                        continue;

                    var index = 0;
                    var careerPostulants = postulants.Where(x => x.CareerId == career.Id).OrderBy(x => x.FullName).ToList();

                    foreach (var postulant in careerPostulants)
                    {
                        var assigned = false;
                        while (!assigned)
                        {
                            var postulantsCount = classroomPostulants.Where(x => x.AdmissionExamClassroomId == availableClassrooms[index].Id).Count();
                            if (availableClassrooms[index].Vacancies > postulantsCount)
                            {
                                var classroomPostulant = new AdmissionExamClassroomPostulant
                                {
                                    AdmissionExamClassroomId = availableClassrooms[index].Id,
                                    //PostulantId = postulant.Id,
                                    Postulant = postulant,
                                    Seat = postulantsCount + 1
                                };

                                classroomPostulants.Add(classroomPostulant);
                                assigned = true;
                            }
                            else
                                index++;

                            if (index >= availableClassrooms.Count)
                                index = 0;
                        }
                    }
                }
            }

            await _admissionExamClassroomPostulantService.InsertRange(classroomPostulants);

            return Ok();
        }
        /// <summary>
        /// Clase privada para calcular el peso del postulante en un aula segun validaciones de familiares, entre otros.
        /// </summary>
        private class ClassRoomWeight
        {
            public int Weight { get; set; }
            public int Index { get; set; }
            public Guid PostulantId { get; set; }
        }
        /// <summary>
        /// Calcula el peso de las relaciones familiares del postulante en un aula
        /// </summary>
        /// <param name="classroomPostulants">Lista de postulantes asignados a las aulas</param>
        /// <param name="classRoomId">Id del aula a donde se asignara el postulante</param>
        /// <param name="postulantId">Id del postulante</param>
        /// <param name="postulantPaternalSurname">Apellido paterno</param>
        /// <param name="postulantMaternalSurname">Apellido Materno</param>
        /// <returns>Peso promedio de sus relaciones</returns>
        private int AveragWeightForRelationship(List<AdmissionExamClassroomPostulant> classroomPostulants, Guid classRoomId, Guid postulantId, string postulantPaternalSurname, string postulantMaternalSurname)
        {
            const int Brothers = 100000;
            const int Fathers = 10000;
            const int Mothers = 1000;
            const int Cousins = 100;

            var brothers = HasBrothers(classroomPostulants, classRoomId, postulantId, postulantPaternalSurname, postulantMaternalSurname);
            var fathers = PossiblyHasFather(classroomPostulants, classRoomId, postulantId, postulantPaternalSurname, postulantMaternalSurname);
            var mothers = PossiblyHasMother(classroomPostulants, classRoomId, postulantId, postulantPaternalSurname, postulantMaternalSurname);
            var paternalcousins = PossiblyHasPaternalCousins(classroomPostulants, classRoomId, postulantId, postulantPaternalSurname, postulantMaternalSurname);
            var maternalcousins = PossiblyHasMaternalCousins(classroomPostulants, classRoomId, postulantId, postulantPaternalSurname, postulantMaternalSurname);

            return (Brothers * brothers) + (Fathers * fathers) + (Mothers * mothers) + (Cousins * (paternalcousins + maternalcousins));
        }

        /// <summary>
        /// Verifica si tiene hermanos en el aula (coinciden ambos apellidos)
        /// </summary>
        /// <param name="classroomPostulants">Lista de postulantes asignados a las aulas</param>
        /// <param name="classRoomId">Id del aula a donde se asignara el postulante</param>
        /// <param name="postulantId">Id del postulante</param>
        /// <param name="postulantPaternalSurname">Apellido paterno</param>
        /// <param name="postulantMaternalSurname">Apellido Materno</param>
        /// <returns>Cantidad de hermanos en el aula</returns>
        private int HasBrothers(List<AdmissionExamClassroomPostulant> classroomPostulants, Guid classRoomId, Guid postulantId, string postulantPaternalSurname, string postulantMaternalSurname)
        {
            return classroomPostulants.Count(x =>
                    x.PostulantId != postulantId &&
                    x.AdmissionExamClassroomId == classRoomId &&
                    x.Postulant.PaternalSurname.ToUpper().RemoveDiacritics() == postulantPaternalSurname.ToUpper().RemoveDiacritics() &&
                    x.Postulant.MaternalSurname.ToUpper().RemoveDiacritics() == postulantMaternalSurname.ToUpper().RemoveDiacritics());
        }
        /// <summary>
        /// Verifica si hay coincidencia por el apellido paterno
        /// </summary>
        /// <param name="classroomPostulants">Lista de postulantes asignados a las aulas</param>
        /// <param name="classRoomId">Id del aula a donde se asignara el postulante</param>
        /// <param name="postulantId">Id del postulante</param>
        /// <param name="postulantPaternalSurname">Apellido paterno</param>
        /// <param name="postulantMaternalSurname">Apellido Materno</param>
        /// <returns>Cantidad de coincidencias</returns>
        private int PossiblyHasFather(List<AdmissionExamClassroomPostulant> classroomPostulants, Guid classRoomId, Guid postulantId, string postulantPaternalSurname, string postulantMaternalSurname)
        {
            return classroomPostulants.Count(x =>
                    x.PostulantId != postulantId &&
                    x.AdmissionExamClassroomId == classRoomId &&
                    x.Postulant.PaternalSurname.ToUpper().RemoveDiacritics() == postulantPaternalSurname.ToUpper().RemoveDiacritics() &&
                    x.Postulant.MaternalSurname.ToUpper().RemoveDiacritics() != postulantMaternalSurname.ToUpper().RemoveDiacritics());
        }
        /// <summary>
        /// Verifica si hay coincidencia por el apellido materno
        /// </summary>
        /// <param name="classroomPostulants">Lista de postulantes asignados a las aulas</param>
        /// <param name="classRoomId">Id del aula a donde se asignara el postulante</param>
        /// <param name="postulantId">Id del postulante</param>
        /// <param name="postulantPaternalSurname">Apellido paterno</param>
        /// <param name="postulantMaternalSurname">Apellido Materno</param>
        /// <returns>Cantidad de coincidencias</returns>
        private int PossiblyHasMother(List<AdmissionExamClassroomPostulant> classroomPostulants, Guid classRoomId, Guid postulantId, string postulantPaternalSurname, string postulantMaternalSurname)
        {
            return classroomPostulants.Count(x =>
                    x.PostulantId != postulantId &&
                    x.AdmissionExamClassroomId == classRoomId &&
                    x.Postulant.MaternalSurname.ToUpper().RemoveDiacritics() == postulantMaternalSurname.ToUpper().RemoveDiacritics() &&
                    x.Postulant.PaternalSurname.ToUpper().RemoveDiacritics() != postulantPaternalSurname.ToUpper().RemoveDiacritics());
        }
        /// <summary>
        /// Busca la coincidencia del apellido paterno del postulante con el materno de otros postulantes
        /// </summary>
        /// <param name="classroomPostulants">Lista de postulantes asignados a las aulas</param>
        /// <param name="classRoomId">Id del aula a donde se asignara el postulante</param>
        /// <param name="postulantId">Id del postulante</param>
        /// <param name="postulantPaternalSurname">Apellido paterno</param>
        /// <param name="postulantMaternalSurname">Apellido Materno</param>
        /// <returns>Cantidad de coincidencias</returns>
        private int PossiblyHasPaternalCousins(List<AdmissionExamClassroomPostulant> classroomPostulants, Guid classRoomId, Guid postulantId, string postulantPaternalSurname, string postulantMaternalSurname)
        {
            return classroomPostulants.Count(x =>
                    x.PostulantId != postulantId &&
                    x.AdmissionExamClassroomId == classRoomId &&
                    x.Postulant.MaternalSurname.ToUpper().RemoveDiacritics() == postulantPaternalSurname.ToUpper().RemoveDiacritics() &&
                    x.Postulant.PaternalSurname.ToUpper().RemoveDiacritics() != postulantMaternalSurname.ToUpper().RemoveDiacritics());
        }
        /// <summary>
        /// Busca la coincidencia del apellido materno del postulante con el paterno de otros postulantes
        /// </summary>
        /// <param name="classroomPostulants">Lista de postulantes asignados a las aulas</param>
        /// <param name="classRoomId">Id del aula a donde se asignara el postulante</param>
        /// <param name="postulantId">Id del postulante</param>
        /// <param name="postulantPaternalSurname">Apellido paterno</param>
        /// <param name="postulantMaternalSurname">Apellido Materno</param>
        /// <returns>Cantidad de coincidencias</returns>
        private int PossiblyHasMaternalCousins(List<AdmissionExamClassroomPostulant> classroomPostulants, Guid classRoomId, Guid postulantId, string postulantPaternalSurname, string postulantMaternalSurname)
        {
            return classroomPostulants.Count(x =>
                    x.PostulantId != postulantId &&
                    x.AdmissionExamClassroomId == classRoomId &&
                    x.Postulant.PaternalSurname.ToUpper().RemoveDiacritics() == postulantMaternalSurname.ToUpper().RemoveDiacritics() &&
                    x.Postulant.MaternalSurname.ToUpper().RemoveDiacritics() == postulantPaternalSurname.ToUpper().RemoveDiacritics());
        }

        [HttpPost("asignacion/postulantes/asignar-excel")]
        public async Task<IActionResult> UploadClassroomPostulants(Guid id, IFormFile file)
        {
            var admissionExam = await _admissionExamService.GetWithData(id);
            var currentClassroomPostulants = await _admissionExamClassroomPostulantService.GetStudentClassroom(id);
            if (currentClassroomPostulants.Any())
                _admissionExamClassroomPostulantService.RemoveRange(currentClassroomPostulants);

            var classrooms = await _admissionExamClassroomService.GetAllByExam(id);
            if (!classrooms.Any()) return BadRequest("Debe asignar aulas al examen primero.");

            var postulants = await _postulantService.GetPostulantAdmission(admissionExam);

            var textError = "";
            var classroomPostulants = new List<AdmissionExamClassroomPostulant>();
            using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;
                var currentRow = 2;

                foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;

                    foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        var cells = row.Elements<Cell>();

                        var document = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                        var campusCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                        var classroomCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                        var seat = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3)));

                        var classroom = classrooms.Where(x => x.Classroom.Building.Campus.Code == campusCode && x.Classroom.Code == classroomCode).FirstOrDefault();
                        if (classroom == null)
                        {
                            textError = textError + $"Fila: {currentRow} | Aula con los datos {campusCode} - {classroomCode} no existe o no está asignada al examen" + Environment.NewLine;
                            currentRow++;
                            continue;
                        }

                        if (classroom.Vacancies < seat)
                        {
                            textError = textError + $"Fila: {currentRow} | El asiento {seat} excede el número de vacantes disponibles" + Environment.NewLine;
                            currentRow++;
                            continue;
                        }

                        var postulant = postulants.FirstOrDefault(x => x.Document == document);
                        if (postulant == null)
                        {
                            textError = textError + $"Fila: {currentRow} | Postulante {document} no existe" + Environment.NewLine;
                            currentRow++;
                            continue;
                        }

                        var classroomPostulant = new AdmissionExamClassroomPostulant
                        {
                            AdmissionExamClassroomId = classroom.Id,
                            PostulantId = postulant.Id,
                            Seat = seat
                        };

                        if (classroomPostulants.Any(x => x.AdmissionExamClassroomId == classroomPostulant.AdmissionExamClassroomId && x.Seat == classroomPostulant.Seat))
                        {
                            textError = textError + $"Fila: {currentRow} | El asiento {seat} ya esta ocupado" + Environment.NewLine;
                            currentRow++;
                            continue;
                        }

                        classroomPostulants.Add(classroomPostulant);
                        currentRow++;
                    }
                }
            }

            await _admissionExamClassroomPostulantService.InsertRange(classroomPostulants);
            return Ok($"{textError}");
        }


        #endregion

        #region Listados Postulantes
        /// <summary>
        /// Genera el reporte PDF del listado de postulantes del examen de admisión
        /// </summary>
        /// <param name="id">Id del examen de addmisión</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("asignacion/{id}/aulas/get/pdf")]
        public async Task<IActionResult> PostulantListPdf(Guid id)
        {
            var result = await GetPostulantList(id);

            var model = new PostulantListPdfViewModel
            {
                Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                Postulants = result,
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = $"Listado de Postulantes"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/AdmissionExam/PostulantListPdf.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);

            return File(fileByte, "application/pdf");
        }
        /// <summary>
        /// Retorna la lista de postulantes del examen de admisión formateada
        /// </summary>
        /// <param name="id">Id del examen de admisión</param>
        /// <returns>Lista de postulantes</returns>
        private async Task<List<PostulantListRow>> GetPostulantList(Guid id)
        {
            var admissionExam = await _admissionExamService.GetWithData(id);

            var daysToShowClassroom = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.ADMIN_PREVIOUS_DAYS_TO_SHOW_CLASSROOM));
            var showDate = admissionExam.DateEvaluation.ToDefaultTimeZone().Date.AddDays(daysToShowClassroom * -1) <= DateTime.UtcNow.ToDefaultTimeZone().Date;

            var studentClassroom = (await _admissionExamClassroomPostulantService.GetStudentClassroom(id))
                .Select(x => new
                {
                    x.PostulantId,
                    Classroom = $"{x.AdmissionExamClassroom.Classroom.Building.Name} - {x.AdmissionExamClassroom.Classroom.Description} - {x.AdmissionExamClassroom.Classroom.Code}",
                    Campus = x.AdmissionExamClassroom.Classroom.Building.Campus.Name
                })
                .ToList();

            var rr = await _postulantService.GetPostulantAdmission(admissionExam);

            var data = rr
                .Select(x => new PostulantListRow
                {
                    Document = x.Document,
                    FullName = x.FullName,
                    Classroom = studentClassroom.Any(y => y.PostulantId == x.Id) ? showDate ? studentClassroom.FirstOrDefault(y => y.PostulantId == x.Id).Classroom : "???" : "---",
                    Campus = studentClassroom.Any(y => y.PostulantId == x.Id) ? showDate ? studentClassroom.FirstOrDefault(y => y.PostulantId == x.Id).Campus : "???" : "---"
                })
                .ToList();

            data = data.OrderBy(x => x.FullName).ToList();
            return data;
        }

        [HttpGet("asignacion/postulantes/descargar-pdf")]
        public async Task<IActionResult> DownloadPostulantClassroomPdf(Guid id)
        {
            var postulants = (await _admissionExamClassroomPostulantService.GetStudentClassroom(id))
              .Select(x => new PostulantListRow
              {
                  Name = x.Postulant.Name,
                  PaternalSurname = x.Postulant.PaternalSurname,
                  MaternalSurname = x.Postulant.MaternalSurname,
                  Classroom = x.AdmissionExamClassroom.Classroom.Code,
                  Campus = x.AdmissionExamClassroom.Classroom.Building.Campus.Name,
                  Seat = x.Seat
              })
              .ToList();

            var exam = await _admissionExamService.Get(id);
            var classrooms = postulants
                .GroupBy(x => new { x.Campus, x.Classroom })
                .Select(x => new ClassroomPostulantListPdfViewModel
                {
                    Exam = exam.Name,
                    Campus = x.Key.Campus,
                    Classroom = x.Key.Classroom,
                    Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                    Postulants = postulants
                }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = $"Listado de Postulantes"
            };

            using var outPdf = new PdfDocument();

            foreach (var item in classrooms)
            {
                var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/AdmissionExam/ClassroomListPdf.cshtml", item);
                var objectSettings = new DinkToPdf.ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings = { DefaultEncoding = "utf-8" },
                };
                var pdf = new DinkToPdf.HtmlToPdfDocument()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };
                var fileByte = _dinkConverter.Convert(pdf);
                var partialPdf = PdfReader.Open(new MemoryStream(fileByte), PdfDocumentOpenMode.Import);
                CopyPages(partialPdf, outPdf);
            }

            if (outPdf.PageCount == 0)
            {
                var model = new ClassroomPostulantListPdfViewModel
                {
                    Exam = exam.Name,
                    Campus = "-",
                    Classroom = "-",
                    Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                };
                var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/AdmissionExam/ClassroomListPdf.cshtml", model);

                var objectSettings = new DinkToPdf.ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings = { DefaultEncoding = "utf-8" },
                };
                var pdf = new DinkToPdf.HtmlToPdfDocument()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };
                var fileByte = _dinkConverter.Convert(pdf);
                var partialPdf = PdfReader.Open(new MemoryStream(fileByte), PdfDocumentOpenMode.Import);
                CopyPages(partialPdf, outPdf);
            }

            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            var stream = new MemoryStream();
            outPdf.Save(stream, false);

            var bytes = stream.ToArray();
            return File(bytes, "application/pdf", $"DISTRIBUCION EXAMEN.pdf");
        }

        private void CopyPages(PdfDocument from, PdfDocument to)
        {
            for (int i = 0; i < from.PageCount; i++)
            {
                to.AddPage(from.Pages[i]);
            }
        }
        #endregion

        #region Notas
        /// <summary>
        /// Retorna la vista inicial de notas de un examen de admisión
        /// </summary>
        /// <param name="id">Id del examen de admisión</param>
        /// <returns>Vista de notas</returns>
        [HttpGet("notas/{id}")]
        public IActionResult StudentGrades(Guid id)
        {
            return View(id);
        }
        /// <summary>
        /// Retorna la lista de postulantes y sus notas en el examen de admisión segun los filtros
        /// </summary>
        /// <param name="id">Id del examen de admisión</param>
        /// <param name="applicationTermId">Id del proceso de admisión</param>
        /// <param name="searchValue"></param>
        /// <returns>Lista de postulantes</returns>
        [HttpGet("notas/{id}/get")]
        public async Task<IActionResult> GetStudents(Guid id, Guid applicationTermId, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var managers = await _postulantService.GetPostulantsByAppTermIdAndAdmissionExamIdDataTable(sentParameters, applicationTermId, id, searchValue);

            return Ok(managers);
        }
        /// <summary>
        /// Obtiene la lista de procesos de admisión relacionados al examen
        /// </summary>
        /// <param name="id">Id del examen de admisión</param>
        /// <returns>Lista de procesos de admisión</returns>
        [HttpGet("procesos/{id}/get")]
        public async Task<IActionResult> GetApplicationTermsByAdmissionExamId(Guid id)
        {
            var result = await _admissionExamApplicationTermService.GetApplicationTermsByAdmissionExamId(id);
            return Ok(result);
        }
        /// <summary>
        /// Carga de resultados del examen de admisión segun el formato Excel brindado por el sistema
        /// </summary>
        /// <param name="id">Id del examen de admisión</param>
        /// <param name="format">Archivo Excel</param>
        /// <param name="applicationTermId">Id del proceso de admisión</param>
        /// <returns>Retorna la lista de postulantes con observaciones en el excel</returns>
        [HttpPost("notas/subir-resultados")]
        public async Task<IActionResult> UploadResults(Guid id, IFormFile format, Guid applicationTermId)
        {
            var nonSavedPostulants = new List<string>();
            var exam = await _admissionExamService.Get(id);
            var exams = await _admissionExamService.GetByApplicationTermId(applicationTermId);

            using (var spreadsheetDocument = SpreadsheetDocument.Open(format.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;
                var list = new List<AdmissionExamPostulantGrade>();
                foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                        continue;
                    var test = wsPart.Worksheet.Descendants<Row>();

                    foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        var cells = row.Elements<Cell>();

                        if (cells.Count() < 2)
                            continue;

                        var postulantcode = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));

                        var grade = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));

                        var postulant = await _postulantService.GetPostulantByCode(postulantcode, applicationTermId);

                        if (postulant == null) continue;

                        var exist = await _admissionExamPostulantGradeService.AnyByIdAndPostulant(id, postulant.Id);
                        if (!exist)
                        {
                            var postulantGrade = new AdmissionExamPostulantGrade
                            {
                                AdmissionExamId = id,
                                Grade = Convert.ToDecimal(grade),
                                PostulantId = postulant.Id
                            };

                            list.Add(postulantGrade);

                            postulant.FinalScore = postulant.FinalScore + (postulantGrade.Grade * exam.Weight / (1.0M * exams.Sum(x => x.Weight)));
                        }
                        else
                        {
                            nonSavedPostulants.Add(postulant.Code);
                        }
                    }
                }
                await _admissionExamPostulantGradeService.InsertRange(list);
            }

            //RECALCULAR NOTA
            await _postulantService.RecalculateFinalScore(applicationTermId);

            return Ok(nonSavedPostulants);
        }
        /// <summary>
        /// Genera el formato excel para la carga de notas
        /// </summary>
        /// <returns>Archivo excel con la lista de postulantes</returns>
        [HttpGet("formato")]
        public IActionResult GetFormat()
        {
            var column = 0;
            var position = 1;

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Notas");

                column = GetColumnStyle(column, position, "CODIG_POST", worksheet);
                column = GetColumnStyle(column, position, "NOTA", worksheet);

                //worksheet.RangeUsed().SetAutoFilter();

                Response.Cookies.Append("fileDownload", "true", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddHours(1) });

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Admisión - Formato calificación.xlsx");
                }
            }
        }
        /// <summary>
        /// Función privada para dar formato a las columnas del excel
        /// </summary>
        /// <param name="column">Columna a formatear</param>
        /// <param name="position">Celda a formatear</param>
        /// <param name="name">Valor a asignar en la celda</param>
        /// <param name="worksheet">Libro del excel</param>
        /// <returns>Columna formateada</returns>
        private int GetColumnStyle(int column, int position, string name, IXLWorksheet worksheet)
        {
            worksheet.Column(++column).Width = 30;
            worksheet.Cell(position, column).Value = name;
            worksheet.Cell(position, column).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            worksheet.Cell(position, column).Style.Font.Bold = true;
            worksheet.Cell(position, column).Style.Font.FontColor = XLColor.White;
            worksheet.Cell(position, column).Style.Fill.BackgroundColor = XLColor.FromArgb(0x0c618c);
            worksheet.Cell(position, column).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            worksheet.Cell(position, column).Style.Border.OutsideBorderColor = XLColor.FromArgb(0x55acd8);
            return column;
        }
        #endregion

        #region asistencia
        /// <summary>
        /// Vista inicial de la gestión de asistencia de docentes al examen
        /// </summary>
        /// <param name="admissionExamId">Id del examen de admisión</param>
        /// <returns>Retorna la vista de asistencia</returns>
        [HttpGet("asistencia/{admissionExamId}")]
        public async Task<IActionResult> ManagersAssistance(Guid admissionExamId)
        {
            var query = await _admissionExamService.GetClassroomManagement(admissionExamId);
            var model = query
                .Select(x => new ClassroomManagementViewModel
                {
                    Id = x.Id,
                    Exam = $"{x.Code} - {x.Name}",
                    Date = x.DateEvaluation.ToLocalDateFormat(),
                    Time = x.DateEvaluation.ToLocalTimeFormat(),
                    HasStudentsAsigned = x.AdmissionExamClassrooms.Any(y => y.Postulants.Any()),
                    DateTime = x.DateEvaluation
                }).FirstOrDefault();

            return View(model);
        }
        /// <summary>
        /// Obtiene la lista de docentes y su asistencia al examen de admisión
        /// </summary>
        /// <param name="admissionExamId">Id del examen de admisión</param>
        /// <returns>Listado de docentes y su asistencia</returns>
        [HttpGet("asistencia/{admissionExamId}/get")]
        public async Task<IActionResult> GetManagersAssistance(Guid admissionExamId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _admissionExamClassroomTeacherService.GetClassroomsAssistanceDatatable(sentParameters, admissionExamId);
            return Ok(result);
        }

        /// <summary>
        /// Método para guardar la asistencia de docentes al examen de admisión
        /// </summary>
        /// <param name="admissionExamId"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("asistencia/{admissionExamId}/guardar")]
        public async Task<IActionResult> SaveAdmissionTypes(Guid admissionExamId, TeacherAssistanceViewModel model)
        {
            await _admissionExamClassroomTeacherService.SaveTeacherAssistance(admissionExamId, model.LstToAdd, model.LstToAvoid);
            return Ok();
        }
        /// <summary>
        /// Genera el reporte de asistencia al examen de admisión
        /// </summary>
        /// <param name="admissionExamId">Id del examen de admisión</param>
        /// <returns>Reporte PDF de asistencia</returns>
        [HttpGet("asistencia/{admissionExamId}/pdf")]
        public async Task<IActionResult> DownloadPdf(Guid admissionExamId)
        {
            var result = await _admissionExamClassroomTeacherService.GetClassroomsAssistanceData(admissionExamId);

            var admissionexam = await _admissionExamService.Get(admissionExamId);

            var model = new AdmissionExamClassroomAssistancePdfViewModel
            {
                Img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                Name = admissionexam.Name,
                Code = admissionexam.Code,
                Weight = admissionexam.Weight,
                DateEvaluation = admissionexam.DateEvaluation.ToLocalDateFormat(),
                Rows = result.Select(x => new AdmissionExamClassroomAssistanceDataViewModel
                {
                    building = x.building,
                    campus = x.campus,
                    @checked = x.@checked,
                    classroom = x.classroom,
                    classroomId = x.classroomId,
                    id = x.id,
                    isToday = x.isToday,
                    teacherId = x.teacherId,
                    teacherName = x.teacherName,
                    isPrincipal = x.isPrincipal,
                    picture = string.IsNullOrEmpty(x.PictureUrl) ? Path.Combine(_hostingEnvironment.WebRootPath, $@"images/demo/user.png") : GeneralHelpers.GetImageForStringPartialView(_storageCredentials, x.PictureUrl).Result,
                }).ToList()
            };
            DinkToPdf.GlobalSettings globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"Asistencia examen {admissionexam.Code}-{admissionexam.Name}"
            };

            string viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/AdmissionExam/ManagersAssistancePdf.cshtml", model);

            DinkToPdf.ObjectSettings objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" }
            };

            DinkToPdf.HtmlToPdfDocument pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            byte[] fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", $"Asistencia examen {admissionexam.Code}-{admissionexam.Name}.pdf");

        }

        #endregion

        [HttpGet("{id}/canales/get")]
        public async Task<IActionResult> GetChannels(Guid id)
        {
            var channels = await _admissionExamChannelService.GetChannelsByAdmissionExamId(id);

            var result = channels
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                })
                .OrderBy(x => x.text)
                .AsQueryable();

            return Ok(new
            {
                items = result
            });
        }
    }
}
