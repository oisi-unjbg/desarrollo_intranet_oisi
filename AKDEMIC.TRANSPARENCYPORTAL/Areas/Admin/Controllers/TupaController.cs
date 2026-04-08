using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Portal;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.TupaViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using AKDEMIC.TRANSPARENCYPORTAL.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Route("administrador/tupa")]
    [Area("Admin")]
    public class TupaController : BaseController
    {
        private readonly ITransparencyPortalGeneralService _transparencyPortalGeneralService;


        public TupaController(
            IOptions<CloudStorageCredentials> storageCredentials,
            ITransparencyPortalGeneralService transparencyPortalGeneralService
        ) : base(storageCredentials)
        {
            _transparencyPortalGeneralService = transparencyPortalGeneralService;
        }

        public async Task<IActionResult> Index()
        {
            var tupa = await _transparencyPortalGeneralService.GetFirstByType(Helpers.ConstantHelpers.TRANSPARENCYPORTALGENERAL.TUPA);

            var model = new TupaViewModel
            {
                Id = tupa.Id,
                Title = tupa.Title,
                Description = tupa.Content,
                Url = tupa.Url
            };

            return View(model);
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Update(TupaViewModel model)
        {
            var entity = await _transparencyPortalGeneralService.Get(model.Id);

            if (entity == null)
            {
                return BadRequest("Sucedio un error");
            }

            entity.Title = model.Title;
            entity.Content = model.Description;

            if (model.File != null)
            {
                var storage = new CloudStorageService(_storageCredentials);

                if (!string.IsNullOrEmpty(entity.Url))
                    await storage.TryDelete(entity.Url.Split('/').Last(), "admission");

                entity.Url = await storage.UploadFile(model.File.OpenReadStream(), "admission",
                    System.IO.Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);
            }
            await _transparencyPortalGeneralService.Update(entity);

            return Ok();
        }
    }
}
