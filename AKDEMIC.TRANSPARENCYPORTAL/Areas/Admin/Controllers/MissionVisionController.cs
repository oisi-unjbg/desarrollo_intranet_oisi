using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.AdmissionViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using AKDEMIC.TRANSPARENCYPORTAL.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Route("administrador/misionvision")]
    [Area("Admin")]
    public class MissionVisionController : BaseController
    {
        private readonly ITransparencyPortalGeneralService _transparencyPortalGeneralService;

        public MissionVisionController(
            IOptions<CloudStorageCredentials> storageCredentials,
            ITransparencyPortalGeneralService transparencyPortalGeneralService
        ) : base(storageCredentials)
        {
            _transparencyPortalGeneralService = transparencyPortalGeneralService;
        }

        public async Task<IActionResult> Index()
        {
            var mision = await _transparencyPortalGeneralService.GetFirstByType(ConstantHelpers.TRANSPARENCYPORTALGENERAL.MISION);
            var vision = await _transparencyPortalGeneralService.GetFirstByType(ConstantHelpers.TRANSPARENCYPORTALGENERAL.VISION);

            var result = new List<MissionVisionViewModel>
            {
                new MissionVisionViewModel
                {
                    Id = mision.Id,
                    Content = mision.Content,
                    Url = mision.Url,
                    Title = mision.Title,
                    Type = mision.Type
                },
                new MissionVisionViewModel
                {
                      Id = vision.Id,
                    Content = vision.Content,
                    Url = vision.Url,
                    Title = vision.Title,
                    Type = vision.Type
                }
            };

            return View(result);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateMissionVision(List<MissionVisionViewModel> model)

        {
            var storage = new CloudStorageService(_storageCredentials);

            foreach (var item in model)
            {
                var entity = await _transparencyPortalGeneralService.Get(item.Id);

                if (entity.Type == ConstantHelpers.TRANSPARENCYPORTALGENERAL.MISION && entity.Title != "Misión")
                    entity.Title = "Misión";

                if (entity.Type == ConstantHelpers.TRANSPARENCYPORTALGENERAL.VISION && entity.Title != "Visión")
                    entity.Title = "Visión";

                entity.Content = item.Content;

                if (item.Image != null)
                {
                    if (!item.Image.ContentType.Contains("image"))
                        return BadRequest("El archivo adjunto no es de formato ");

                    if (!string.IsNullOrEmpty(entity.Url))
                        await storage.TryDelete(entity.Url.Split('/').Last(), "missionvision");

                    entity.Url = await storage.UploadFile(item.Image.OpenReadStream(), "missionvision",
                        System.IO.Path.GetExtension(item.Image.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);
                }

                await _transparencyPortalGeneralService.Update(entity);
            }

            return RedirectToAction("Index");
        }
    }
}
