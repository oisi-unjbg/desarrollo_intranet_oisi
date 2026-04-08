using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.MissionVisionViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using AKDEMIC.TRANSPARENCYPORTAL.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Controllers
{
    [Route("misionvision")]
    [Area("Portal")]
    public class MissionVisionController : BaseController
    {
        private readonly ITransparencyPortalGeneralService _transparencyPortalGeneralService;
        public MissionVisionController(ITransparencyPortalGeneralService transparencyPortalGeneralService) : base()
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
                    Content = mision.Content,
                    Url = mision.Url,
                    Title = mision.Title
                },
                new MissionVisionViewModel
                {
                       Content = vision.Content,
                    Url = vision.Url,
                    Title = vision.Title
                }
            };

            return View(result);
        }
    }
}
