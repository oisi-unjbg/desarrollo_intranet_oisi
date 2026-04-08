using AKDEMIC.CORE.Services;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TermInformViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," + ConstantHelpers.ROLES.TEACHERS)]
    [Area("Admin")]
    [Route("admin/informes")]
    public class TermInformController : BaseController
    {
        private readonly ICloudStorageService _cloudStorageService;
        private readonly IDataTablesService _dataTablesService;
        private readonly ITermInformService _termInformService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly ITeacherTermInformService _teacherTermInformService;

        public TermInformController(
            ICloudStorageService cloudStorageService,
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager,
            ITermInformService termInformService,
            ITeacherSectionService teacherSectionService,
            ITermService termService,
            ITeacherTermInformService teacherTermInformService)
            : base(userManager, termService)
        {
            _cloudStorageService = cloudStorageService;
            _dataTablesService = dataTablesService;
            _termInformService = termInformService;
            _teacherSectionService = teacherSectionService;
            _teacherTermInformService = teacherTermInformService;
        }

        /// <summary>
        /// Vista principal donde se lista las solicitudes de informes
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public async Task<IActionResult> Index()
        {
            var currentTerm = await GetActiveTerm();
            ViewBag.TermId = currentTerm?.Id;
            ViewBag.TermName = currentTerm?.Name;
            return View();
        }

        /// <summary>
        /// Obtiene el listado de solicitudes de informes
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetRequests(Guid? termId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _termInformService.GetTermInformDatatable(parameters, termId);
            return Ok(result);
        }

        /// <summary>
        /// Mëtodo para agregar solicitudes de informes
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la nueva solicitud de informe</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("add")]
        public async Task<IActionResult> AddSolicitude(TermInformViewModel model)
        {
            var currentTerm = await GetActiveTerm();
            if (currentTerm is null)
                return BadRequest("No existe periodo activo.");

            if (await _termInformService.AnyByType(currentTerm.Id, model.Type))
                return BadRequest($"Ya se ha registrado una solicitud para {ConstantHelpers.TERM_INFORM.TYPE.VALUES[model.Type]} en el periodo actual.");

            var dateStart = ConvertHelpers.DatepickerToUtcDateTime(model.DateStart);
            var endDate = ConvertHelpers.DatepickerToUtcDateTime(model.DateEnd);

            if (dateStart >= endDate)
                return BadRequest("Ingresar fechas válidas.");

            var request = new TermInform
            {
                Type = model.Type,
                RequestType = model.RequestType,
                DateStart = dateStart,
                DateEnd = endDate,
                TermId = currentTerm.Id,
            };

            await _termInformService.InsertAsync(request);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar una solicitud de informe
        /// </summary>
        /// <param name="id">Identificador de la solicitud de informe</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("delete")]
        public async Task<IActionResult> AddSolicitude(Guid id)
        {
            if (await _termInformService.AnyTermInformTeacher(id))
                return BadRequest("Se han adjuntando informes para la solicitud.");

            var result = await _termInformService.GetAsync(id);
            await _termInformService.DeleteAsync(result);
            return Ok(result);
        }

        /// <summary>
        /// Reporte de las solicitudes creadas por periodo
        /// </summary>
        /// <returns>Retorna la vista</returns>
        [HttpGet("reporte")]
        public IActionResult Report()
            => View();

        /// <summary>
        /// Obtiene el listado presentación de informes
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="type">Tipo de solicitud de informe</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("reporte-get")]
        public async Task<IActionResult> GetReport(Guid termId, byte type, string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _termInformService.GetTermInformReportDatatable(parameters, termId, type, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle de la solicitud de informe
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="type">Tipo</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get-detalles")]
        public async Task<IActionResult> GetDetail(Guid termId, byte type)
        {
            var entity = await _termInformService.GetByFilters(termId, type);
            return Ok(entity);
        }

        /// <summary>
        /// Método para subir un informe
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del informe</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("subir-archivo")]
        public async Task<IActionResult> UploadFile(AttachSolicitudeViewModel model)
        {
            if (model.File == null)
                return BadRequest("Es necesario ingresar un archivo.");

            var termInform = await _termInformService.GetAsync(model.TermInformId);
            var entity = new TeacherTermInform();

            if (termInform.RequestType == ConstantHelpers.TERM_INFORM.REQUEST_TYPE.BYSECTION)
            {
                entity.TermInformId = termInform.Id;
                entity.SectionId = model.SectionId;
                entity.TeacherId = model.TeacherId;
            }
            else
            {
                entity.TermInformId = termInform.Id;
                entity.TeacherId = model.TeacherId;
            }

            var extension = Path.GetExtension(model.File.FileName);
            entity.Url = await _cloudStorageService.UploadFile(model.File.OpenReadStream(),
                ConstantHelpers.CONTAINER_NAMES.INFORMS, extension, ConstantHelpers.FileStorage.SystemFolder.TEACHING_MANAGEMENT);

            await _teacherTermInformService.InsertAsync(entity);
            return Ok();
        }

        [HttpPost("eliminar-archivo")]
        public async Task<IActionResult> RemoveFile(Guid id)
        {
            var teacherTerminform = await _teacherTermInformService.Get(id);
            await _cloudStorageService.TryDelete(teacherTerminform.Url, ConstantHelpers.CONTAINER_NAMES.INFORMS);

            await _teacherTermInformService.Delete(teacherTerminform);
            return Ok();

        }


        /// <summary>
        /// Vista del docente donde puede presentar su informe
        /// </summary>
        /// <returns></returns>
        [HttpGet("teacher")]
        public IActionResult IndexTeacher()
            => View();

        /// <summary>
        /// Método para adjuntar el informe solicitado por parte del docente
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Retorna un OK o BadRequest</returns>
        [HttpPost("attach")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> AttachInform(AttachSolicitudeViewModel model)
        {
            var termInform = await _termInformService.GetAsync(model.TermInformId);

            if (!ModelState.IsValid || termInform == null) return RedirectToAction(nameof(IndexTeacher));

            var User = await GetCurrentUserAsync();

            string extension = Path.GetExtension(model.File.FileName);
            string filename = $"{Guid.NewGuid().ToString()}{extension}";

            if (model.File.Length <= ConstantHelpers.FILES.MAX_CONTENTLENGTH)
            {
                //string path = await _cloudStorageService.UploadFile(model.File.OpenReadStream(),
                //                                                    ConstantHelpers.STORAGE_CONTAINERS.INFORMS,
                //                                                    filename, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TEACHING_MANAGEMENT);
                //var obj = new TeacherTermInform
                //{
                //    TeacherId = User.Id,
                //    Url = path,
                //    State = DateTime.UtcNow <= termInform.DateEnd ? ConstantHelpers.TERM_INFORM.STATES.EARLY : ConstantHelpers.TERM_INFORM.STATES.LATE,
                //    TermInformId = model.TermInformId,
                //};

                //await _teacherTermInformService.InsertAsync(obj);
            }

            return RedirectToAction(nameof(IndexTeacher));
        }
    }
}
