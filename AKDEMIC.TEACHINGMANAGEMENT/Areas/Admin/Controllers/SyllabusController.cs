using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.SyllabusViewModel;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.OTI_SUPPORT + "," +
        ConstantHelpers.ROLES.TEACHERS)]
    [Area("Admin")]
    [Route("admin/silabo")]
    public class SyllabusController : BaseController
    {
        private readonly ICloudStorageService _cloudStorageService;
        private readonly ISyllabusRequestService _syllabusRequestService;
        private readonly ISyllabusTeacherService _syllabusTeacherService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IConfigurationService _configurationService;
        private readonly ICourseTermService _courseTermService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ITermService _termService;

        public SyllabusController(ICloudStorageService cloudStorageService,
            UserManager<ApplicationUser> userManager,
            ISyllabusRequestService syllabusRequestService,
            ISyllabusTeacherService syllabusTeacherService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IDataTablesService dataTablesService,
            IConfigurationService configurationService,
            ICourseTermService courseTermService,
            ITermService termService
            ) : base(userManager)
        {
            _cloudStorageService = cloudStorageService;
            _storageCredentials = storageCredentials;
            _syllabusRequestService = syllabusRequestService;
            _syllabusTeacherService = syllabusTeacherService;
            _dataTablesService = dataTablesService;
            _configurationService = configurationService;
            _courseTermService = courseTermService;
            _termService = termService;
        }

        /// <summary>
        /// Vista principal de administrador donde se listan las solicitudes creadas
        /// </summary>
        /// <returns>Retorna la vista principal</returns>
        [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.OTI_SUPPORT)]
        public IActionResult Index() => View();

        /// <summary>
        /// Listado de solicitudes de silabo
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con los datos de la solicitud de silabo para ser usado en tablas.</returns>
        [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.OTI_SUPPORT)]
        [HttpGet("get")]
        public async Task<IActionResult> GetRequests(string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _syllabusRequestService.GetSyllabusRequestDatatable(parameters, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Método para agregar una solicitud de sílabo.
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la nueva solicitud de sílabo</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no registrar la solicitud de silabo.</returns>
        [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.OTI_SUPPORT)]
        [HttpPost("agregar")]
        public async Task<IActionResult> AddSolicitude(AddSyllabusViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(model);

            var condition = await _syllabusRequestService.AnyByTermId(model.TermId);

            if (condition != true)
            {
                var request = new SyllabusRequest
                {
                    Name = model.Name,
                    Start = ConvertHelpers.DatepickerToUtcDateTime(model.Start),
                    End = ConvertHelpers.DatepickerToUtcDateTime(model.End),
                    TermId = model.TermId,
                    Type = model.Type
                };
                await _syllabusRequestService.InsertAsync(request);

                return Ok();
            }
            else
            {
                return BadRequest("Ya existe una solicitud de sílabo para el periodo seleccionado.");
            }


        }

        /// <summary>
        /// Método para eliminar una solicitud de sílabo
        /// </summary>
        /// <param name="id">Identificador de la solicitud de sílabo</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar la solicitud de silabo.</returns>
        [HttpPost("eliminar/post")]
        [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.OTI_SUPPORT)]
        public async Task<IActionResult> AddSolicitude(Guid id)
        {
            var result = await _syllabusRequestService.GetAsync(id);
            await _syllabusRequestService.DeleteAsync(result);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene le los datos de una solicitud de silabo
        /// </summary>
        /// <param name="id">Identificador de la solicitud de sílabo</param>
        /// <returns>Retorna un objeto con los datos de la solicitud de silabo</returns>
        [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.OTI_SUPPORT)]
        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetSolicitude(Guid id)
            => Ok(await _syllabusRequestService.GetAsModelA(id: id));

        /// <summary>
        /// Método para editar una solicitud de silabo
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados de la solicitud de silabo</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o actualizar la solicitud de silabo.</returns>
        [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.OTI_SUPPORT)]
        [HttpPost("editar/post")]
        public async Task<IActionResult> EditSolicitude(AddSyllabusViewModel model)
        {

            if (!ModelState.IsValid)
                return BadRequest(model);

            var request = await _syllabusRequestService.GetAsync(model.Id);
            var condition = await _syllabusRequestService.AnyByTermId(model.TermId);

            if (condition != true)
            {
                request.Name = model.Name;
                request.Start = ConvertHelpers.DatepickerToUtcDateTime(model.Start);
                request.End = ConvertHelpers.DatepickerToUtcDateTime(model.End);
                await _syllabusRequestService.UpdateAsync(request);
                return Ok();
            }
            else if (request.TermId == model.TermId)
            {
                request.Name = model.Name;
                request.Start = ConvertHelpers.DatepickerToUtcDateTime(model.Start);
                request.End = ConvertHelpers.DatepickerToUtcDateTime(model.End);
                await _syllabusRequestService.UpdateAsync(request);
                return Ok();
            }
            else
            {
                return BadRequest();
            }
        }

        #region -- Teacher --

        /// <summary>
        /// Obtiene el listado de cursos asignados al docente que requieren subir silabo (Es necesario que el docente sea coordinador del curso).
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un objeto con los datos de los cursos para ser usado en tablas.</returns>
        [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS)]
        [HttpGet("getsolicitudes")]
        public async Task<IActionResult> GetSolicitudes(Guid termId, string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var user = await GetCurrentUserAsync();
            var result = await _syllabusRequestService.GetSyllabusRequestToTeachersDatatable(parameters, user.Id, termId, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Vista principal de los docentes donde se lista los cursos que requieren subir silabo
        /// </summary>
        /// <returns>Retorna la vista</returns>
        [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS)]
        [HttpGet("profesor")]
        public async Task<IActionResult> IndexTeacher()
        {
            var activeTerm = await _termService.GetActiveTerm();
            var request = await _syllabusRequestService.GetByTerm(activeTerm != null ? activeTerm.Id : Guid.Empty);
            ViewBag.RequestType = request?.Type;
            ViewBag.TermName = activeTerm?.Name;
            ViewBag.HasTermActive = activeTerm != null;
            return View();
        }

        /// <summary>
        /// Método para rehacer el registro de silabo
        /// </summary>
        /// <param name="courseId">Identificador del curso</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no rehacer el registro de silabo.</returns>
        [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS)]
        [HttpGet("rehacer")]
        public async Task<IActionResult> Remake(Guid courseId, Guid termId)
        {
            var courseTerm = await _courseTermService.GetFirstByCourseAndeTermId(courseId, termId);
            var syllabusTeacherRequest = await _syllabusTeacherService.GetByCourseTermId(courseTerm.Id);

            var syllabusRequest = await _syllabusRequestService.GetAsync(syllabusTeacherRequest.SyllabusRequestId);

            if (syllabusRequest.Start.Date > DateTime.UtcNow)
                return BadRequest($"No se encuentra dentro del rango de fechas para la solicitud seleccionada.");

            if (!string.IsNullOrEmpty(syllabusTeacherRequest.Url))
                await _cloudStorageService.TryDelete(syllabusTeacherRequest.Url, ConstantHelpers.CONTAINER_NAMES.SYLLABUS);

            await _syllabusTeacherService.Delete(syllabusTeacherRequest);
            return Ok();
        }

        /// <summary>
        /// Mëtodo para subir el archivo del silabo
        /// </summary>
        /// <param name="model">Objeto que contiene los datos para subir el silabo</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no adjuntar el silabo.</returns>
        [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS)]
        [HttpPost("silabo")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> AttachSyllabus(AttachSolicitudeViewModel model)
        {
            try
            {
                var confiValidation = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TeacherManagement.ENABLED_SYLLABUS_VALIDATION);

                var user = await GetCurrentUserAsync();
                var courseTerm = await _courseTermService.GetByFilters(model.CourseId, model.TermId);

                var syllabusRequest = await _syllabusRequestService.GetAsync(model.SyllabusRequestId);

                if (syllabusRequest.Start.Date > DateTime.UtcNow)
                    return BadRequest($"Se podrá subir sílabos a partir del {syllabusRequest.Start.ToLocalDateFormat()}.");

                if (courseTerm == null)
                    return BadRequest("No se encontró el 'CourseTerm' del curso seleccionado.");

                var entity = new SyllabusTeacher
                {
                    TeacherId = user.Id,
                    CourseTermId = courseTerm.Id,
                    SyllabusRequestId = model.SyllabusRequestId
                };

                if (model.File != null)
                {
                    string extension = Path.GetExtension(model.File.FileName);
                    string filename = $"{Guid.NewGuid().ToString()}{extension}";

                    if (model.File.Length <= ConstantHelpers.FILES.MAX_CONTENTLENGTH)
                    {
                        string path = await _cloudStorageService.UploadFile(model.File.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.SYLLABUS, filename, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TEACHING_MANAGEMENT);
                        entity.Url = path;

                        if (bool.Parse(confiValidation))
                        {
                            entity.Status = ConstantHelpers.SYLLABUS_TEACHER.STATUS.IN_VALIDATION;
                        }
                        else
                        {
                            entity.Status = ConstantHelpers.SYLLABUS_TEACHER.STATUS.PRESENTED;
                        }

                        entity.PresentationDate = DateTime.UtcNow;
                    }
                }

                await _syllabusTeacherService.InsertAsync(entity);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        #endregion

        #region --Helpers --

        /// <summary>
        /// Método para descargar el silabo
        /// </summary>
        /// <param name="id">Identificador del registro de silabo</param>
        /// <returns>Retorna el archivo adjuntado</returns>
        [AllowAnonymous]
        [HttpGet("descargar/silabo/{id}")]
        public async Task DownloadSyllabus(Guid id)
        {
            var entity = await _syllabusTeacherService.Get(id);
            var file = entity.Url;
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileName = file;
                await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.SYLLABUS, fileName);

                // Download file
                var text = $"attachment;filename=\"{fileName}\"";
                Response.Cookies.Append("fileDownload", "true");
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

        #endregion

    }
}
