using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.ActivityViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    [Route("admin/actividades-lectivas")]
    public class ActivityController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IActivityService _activityService;
        private readonly IResolutionService _resolutionService;
        private readonly IClassService _classService;

        public ActivityController(UserManager<ApplicationUser> userManager, IOptions<CloudStorageCredentials> storageCredentials, IActivityService activityService, IResolutionService resolutionService, ITermService termService, IClassService classService) : base(userManager, termService)
        {
            _storageCredentials = storageCredentials;
            _activityService = activityService;
            _resolutionService = resolutionService;
            _classService = classService;
        }

        public async Task<IActionResult> Index()
        {
            var enabled = await _termService.IsActiveTermInTime();
            if (!enabled)
                return View("Error", "No se encuentra en periodo de clases activo.");
            return View();
        }

        [HttpGet("{id}/periodo/{termId}/semana/{weekNumber}/get")]
        public async Task<IActionResult> GetActivityDetails(string id, int weekNumber, Guid termId)
            => Ok(await _classService.GetAllAsModelByTeacherIdWeekNumberAndTermId(id, weekNumber, termId));


        [HttpGet("get")]
        public async Task<IActionResult> Get()
            => Ok(await _activityService.GetAllAsModelA());

        [HttpGet("agregar")]
        public IActionResult Add()
        {
            var model = new ActivityViewModel();
            return View(model);
        }

        [HttpPost("agregar/post")]
        public async Task<IActionResult> Add(ActivityViewModel model)
        {

            if (!ModelState.IsValid) return View(model);
            var storage = new CloudStorageService(_storageCredentials);
            var FilePath = await storage.UploadProductBinary(model.ResolutionFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS);

            var user = await _userManager.GetUserAsync(User);

            var activity = new Activity()
            {
                Description = model.Description,
                MinHours = model.MinHours,
                MaxHours = model.MaxHours,
                Name = model.Name,
                Resolution = new Resolution()
                {
                    FilePath = FilePath,
                    Number = model.Number,
                    IssueDate = ConvertHelpers.DatepickerToDatetime(model.IssueDate),
                    TableName = "Activity",
                    Description = "Registro de una actividad lectiva",
                    UserName = user.UserName
                }
            };
            await _activityService.InsertAsync(activity);
            activity.Resolution.KeyValue = activity.Id;
            await _activityService.UpdateAsync(activity);
            return RedirectToAction("Index");
        }

        [Route("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var rest = await _activityService.GetAsModelB(id);
            var model = new ActivityViewModel
            {
                Id = rest.Id,
                Description = rest.Description,
                IssueDate = rest.IssueDate,
                MaxHours =rest.MaxHours,
                MinHours = rest.MinHours,
                Name = rest.Name,
                Number = rest.Number,
                ResolutionPath = rest.ResolutionPath
            };
            return View(model);
        }

        [HttpPost("editar/post")]
        public async Task<IActionResult> Edit(ActivityViewModel model)
        {

            if (!ModelState.IsValid) return View(model);
            var activity = await _activityService.GetAsync(model.Id);
            activity.Resolution = await _resolutionService.GetAsync(activity.ResolutionId);
            var storage = new CloudStorageService(_storageCredentials);
            if (activity == null) return View(model);

            activity.Description = model.Description;
            activity.Name = model.Name;
            activity.MinHours = model.MinHours;
            activity.MaxHours = model.MaxHours;
            if (model.ResolutionFile != null)
            {
                var FilePath = await storage.UploadProductBinary(model.ResolutionFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS);
                activity.Resolution.FilePath = FilePath;

            }
            activity.Resolution.Number = model.Number;
            activity.Resolution.IssueDate = ConvertHelpers.DatepickerToDatetime(model.IssueDate);
            await _activityService.UpdateAsync(activity);
            return RedirectToAction("Index");
        }

        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var nonActivity = await _activityService.GetAsync(id);
            await _activityService.DeleteAsync(nonActivity);
            return Ok();
        }

        [Route("getResolutionFile/{id}")]
        public async Task DownloadResolutionFile(Guid id)
        {
            var nonActivity = await _activityService.GetAsync(id);
            nonActivity.Resolution = await _resolutionService.GetAsync(nonActivity.ResolutionId);

            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, nonActivity.Resolution.FilePath.Split('/').Last());

                // Download file             
                var fileName = $"{nonActivity.Id}.pdf";
                var text = $"attachment;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                mem.CopyTo(HttpContext.Response.Body);
            }
        }
    }
}
