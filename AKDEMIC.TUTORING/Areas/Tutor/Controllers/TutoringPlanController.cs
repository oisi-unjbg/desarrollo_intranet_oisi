using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutoringPlanViewModels;
using AKDEMIC.TUTORING.Areas.Tutor.ViewModels.TutoringPlanViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.TUTORING.Areas.Tutor.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TUTOR)]
    [Area("Tutor")]
    [Route("tutor/plan")]
    public class TutoringPlanController : BaseController
    {
        private readonly ITutoringPlanService _tutoringPlanService;
        private readonly ITutorWorkingPlanService _tutorWorkingPlanService;
        private readonly ITutorService _tutorService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public TutoringPlanController(
            ITutoringPlanService tutoringPlanService,
            ITutorWorkingPlanService tutorWorkingPlanService,
            ITutorService tutorService,
            IOptions<CloudStorageCredentials> storageCredentials,
            ITermService termService,
            IDataTablesService dataTablesService,
            IUserService userService)
            : base(termService, userService, dataTablesService)
        {
            _tutoringPlanService = tutoringPlanService;
            _tutorService = tutorService;
            _storageCredentials = storageCredentials;
            _tutorWorkingPlanService = tutorWorkingPlanService;
        }

        /// <summary>
        /// Obtiene una vista inicial del plan de tutoria del usuario logeado
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentUserAsync();
            var tutor = await _tutorService.Get(user.Id);
            var tutoringPlan = await _tutoringPlanService.GetByCareerId(tutor.CareerId);

            var result = new PlanViewModel();
            var name = "";
            var nameCareer = "";
            var model = new TutoringPlanViewModel();
            if (Directory.Exists("wwwroot/files/"))
            {
                var files = Directory.GetFiles($"wwwroot/files/", $"{ConstantHelpers.TUTORING_PLAN.TEMPLATE_FILE_NAME}.*");
                result.ResultPlan = files?.Any() ?? false;
                if (result.ResultPlan)
                    name = $"{ConstantHelpers.TUTORING_PLAN.TEMPLATE_FILE_NAME}";
            }

            if (tutoringPlan != null)
            {
                result.ResultCareer = !string.IsNullOrEmpty(tutoringPlan?.Url);
                if (result.ResultCareer)
                    nameCareer = $"{ConstantHelpers.TUTORING_PLAN.TEMPLATE_FILE_NAME_CAREER}";
            }


            ViewBag.Name = name;
            ViewBag.nameCareer = nameCareer;
            return View(result);
        }

        /// <summary>
        /// Descarga el archivo de plantilla para el plan de tutoría
        /// </summary>
        /// <returns>Descarga un archivo</returns>
        [HttpGet("descargar-plantilla")]
        public async Task DownloadTemplate()
        {
            var file = Directory.GetFiles($"wwwroot/files/", $"{ConstantHelpers.TUTORING_PLAN.TEMPLATE_FILE_NAME}.*")?[0];
            var fileName = file.Split("/").Last();
            var path = Path.Combine(
                           Directory.GetCurrentDirectory(),
                           "wwwroot/files/", fileName);

            var memory = new MemoryStream();
            using (var stream = new FileStream(path, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            var text = $"attachment;filename=\"{fileName}\"";
            HttpContext.Response.Headers["Content-Disposition"] = text;
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            memory.Position = 0;
            await memory.CopyToAsync(HttpContext.Response.Body);
            memory.Position = 0;
        }

        /// <summary>
        /// Descarga el plan de tutoría de la escuela del usuario logeado
        /// </summary>
        /// <returns>Retorna un archivo</returns>
        [HttpGet("descargar-plan")]
        public async Task<IActionResult> DownloadPlan()
        {
            var user = await GetCurrentUserAsync();
            var tutor = await _tutorService.Get(user.Id);
            var tutoringPlan = await _tutoringPlanService.GetByCareerId(tutor.CareerId);
            if (tutoringPlan == null || string.IsNullOrEmpty(tutoringPlan.Url))
                return BadRequest("No se encontró el plan de tutorías de la escuela.");

            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                //var storageName = tutoringPlan.Url.Split('/').Last();

                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TUTORING_PLANS, tutoringPlan.Url);

                // Download file
                var fileName = $"Plan de Tutorias - {tutoringPlan.Career.Name.RemoveAccents().RemoveDiacritics()} {Path.GetExtension(tutoringPlan.Url)}";

                var text = $"attachment;filename=\"{fileName}\"";

                HttpContext.Response.Headers["Content-Disposition"] = text;
                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                mem.Position = 0;
                return File(mem.ToArray(), "application/octet-stream", fileName);
            }
        }

        [HttpGet("plan-trabajo/datatable/get")]
        public async Task<IActionResult> GetWorkingPlanTutorDatatable()
        {
            var user = await GetCurrentUserAsync();
            var tutor = await _tutorService.Get(user.Id);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutorWorkingPlanService.GetAllByTutorDatatable(sentParameters, tutor.UserId);
            return Ok(result);
        }

        [HttpGet("plan-trabajo/{id}/obtener-info")]
        public async Task<IActionResult> GetWorkingPlanTutorInformation(Guid id)
        {
            var user = await GetCurrentUserAsync();
            var tutor = await _tutorService.Get(user.Id);
            var term = await _termService.GetActiveTerm();

            if (tutor == null)
                return BadRequest("El usuario no es tutor");

            if (term == null)
                return BadRequest("No se encuentró ningún periodo activo");

            var tutorWorkingPlan = await _tutorWorkingPlanService.GetInfo(id);

            if (tutorWorkingPlan == null)
                return BadRequest("Sucedio un error");

            if (tutorWorkingPlan.TermId != term.Id || tutorWorkingPlan.TutorId != tutor.UserId)
                return BadRequest("Sucedio un error");

            var data = new
            {
                tutorWorkingPlan.Id,
                tutorWorkingPlan.WorkingPlanPath,
                tutorWorkingPlan.TermName
            };

            return Ok(data);
        }

        [HttpPost("plan-trabajo/subir")]
        public async Task<IActionResult> AddWorkingPlan(TutorWorkingPlanViewModel viewModel)
        {
            var user = await GetCurrentUserAsync();
            var tutor = await _tutorService.Get(user.Id);
            var term = await _termService.GetActiveTerm();

            if (viewModel.WorkingPlanFile == null)
                return BadRequest("Debe subir un archivo");

            if (viewModel.WorkingPlanFile.Length > 10 * 1024 * 1024)
                return BadRequest("El plan de trabajo excede el límite de 10MB");

            if (!(Path.GetExtension(viewModel.WorkingPlanFile.FileName) == ".pdf" ||
                Path.GetExtension(viewModel.WorkingPlanFile.FileName) == ".doc" ||
                Path.GetExtension(viewModel.WorkingPlanFile.FileName) == ".docx"))
                return BadRequest("El plan de trabajo debe ser un pdf o word");

            if (tutor == null)
                return BadRequest("El usuario no es tutor");

            if (term == null)
                return BadRequest("No se puede subir un plan de trabajo, ya que no se encuentra ningún periodo activo");

            var exist = await _tutorWorkingPlanService.AnyByTermTutor(tutor.UserId, term.Id);

            if (exist)
                return BadRequest($"Ya existe un plan de trabajo subido por el usuario en el periodo {term.Name}");

            var tutorWorkingPlan = new TutorWorkingPlan
            {
                TutorId = tutor.UserId,
                TermId = term.Id
            };

            var cloudStorageService = new CloudStorageService(_storageCredentials);

            tutorWorkingPlan.WorkingPlanPath = await cloudStorageService.UploadFile(viewModel.WorkingPlanFile.OpenReadStream(),
                ConstantHelpers.CONTAINER_NAMES.TUTOR_WORKING_PLANS, Path.GetExtension(viewModel.WorkingPlanFile.FileName), ConstantHelpers.FileStorage.SystemFolder.TUTORING);

            await _tutorWorkingPlanService.Insert(tutorWorkingPlan);
            return Ok();
        }

        [HttpPost("plan-trabajo/editar")]
        public async Task<IActionResult> EditWorkingPlan(TutorWorkingPlanEditViewModel viewModel)
        {
            var user = await GetCurrentUserAsync();
            var tutor = await _tutorService.Get(user.Id);
            var term = await _termService.GetActiveTerm();

            if (viewModel.WorkingPlanFile == null)
                return BadRequest("Debe subir un archivo");

            if (viewModel.WorkingPlanFile.Length > 10 * 1024 * 1024)
                return BadRequest("El plan de trabajo excede el límite de 10MB");

            if (!(Path.GetExtension(viewModel.WorkingPlanFile.FileName) == ".pdf" ||
                Path.GetExtension(viewModel.WorkingPlanFile.FileName) == ".doc" ||
                Path.GetExtension(viewModel.WorkingPlanFile.FileName) == ".docx"))
                return BadRequest("El plan de trabajo debe ser un pdf o word");

            if (tutor == null)
                return BadRequest("El usuario no es tutor");

            if (term == null)
                return BadRequest("No se puede subir un plan de trabajo, ya que no se encuentra ningún periodo activo");

            var tutorWorkingPlan = await _tutorWorkingPlanService.Get(viewModel.Id);

            if (tutorWorkingPlan.TermId != term.Id)
                return BadRequest("No puedes editar el plan de un periodo pasado");

            if (tutorWorkingPlan.TutorId != tutor.UserId)
                return BadRequest("No puedes editar este plan de trabajo");

            var cloudStorageService = new CloudStorageService(_storageCredentials);

            tutorWorkingPlan.WorkingPlanPath = await cloudStorageService.UploadFile(viewModel.WorkingPlanFile.OpenReadStream(),
                ConstantHelpers.CONTAINER_NAMES.TUTOR_WORKING_PLANS, Path.GetExtension(viewModel.WorkingPlanFile.FileName), ConstantHelpers.FileStorage.SystemFolder.TUTORING);

            await _tutorWorkingPlanService.Update(tutorWorkingPlan);
            return Ok();
        }
    }
}
