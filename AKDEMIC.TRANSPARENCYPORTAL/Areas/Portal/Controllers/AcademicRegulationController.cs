using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.AcademicRegulationViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.RegulationViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Controllers
{

    [Route("reglamento")]
    [Area("Portal")]
    public class AcademicRegulationController : BaseController
    {
        private readonly ITransparencyPortalRegulationService _transparencyPortalRegulationService;
        private readonly IConfigurationService _configurationService;
        private readonly IDirectiveService _directiveService;

        public AcademicRegulationController(ITransparencyPortalRegulationService transparencyPortalRegulationService,
            IConfigurationService configurationService, IDirectiveService directiveService) : base()
        {
            _transparencyPortalRegulationService = transparencyPortalRegulationService;
            _configurationService = configurationService;
            _directiveService = directiveService;
        }
        public async Task<IActionResult> Index()
        {
            var regulationTitle = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TransparencyPortalManagement.ACADEMIC_REGULATION_TITLE);
            var directiveTitle = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TransparencyPortalManagement.DIRECTIVE_TITLE);

            var model = new IndexViewModel
            {
                RegulationTitle = regulationTitle,
                DirectiveTitle = directiveTitle,
            };

            return View(model);
        }

        [HttpGet("lista")]
        public async Task<IActionResult> RegulationPartialView(int? page)
        {
            var pageNumber = page ?? 1;
            var pageSize = 10;

            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("es-ES");

            var query = _transparencyPortalRegulationService.GetIQueryable();

            var result = query
                .OrderBy(x => x.CreatedAt)
                .Select(x => new RegulationViewModel
                {
                    IsLink = x.IsLink,
                    Id = x.Id,
                    Title = x.Title,
                    Url = x.Url
                }).AsNoTracking();

            return PartialView(await PaginatedListViewModel<RegulationViewModel>.CreateAsync(result, pageNumber, pageSize));
        }

        [HttpGet("listar-directivas")]
        public async Task<IActionResult> DirectivePartialView(int? page)
        {
            var pageNumber = page ?? 1;
            var pageSize = 10;

            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("es-ES");

            var query = _directiveService.GetIQueryable();

            var result = query
                .OrderBy(x => x.CreatedAt)
                .Select(x => new DirectiveViewModel
                {
                    Title = x.Title,
                    IsLink = x.IsLink,
                    Path = x.Path
                })
                .AsNoTracking();

            return PartialView(await PaginatedListViewModel<DirectiveViewModel>.CreateAsync(result, pageNumber, pageSize));
        }
    }
}
