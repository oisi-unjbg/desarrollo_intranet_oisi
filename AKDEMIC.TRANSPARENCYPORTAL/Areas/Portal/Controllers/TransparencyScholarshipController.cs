using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Portal;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using AKDEMIC.TRANSPARENCYPORTAL.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Controllers
{
    [Route("becas-otorgadas")]
    [Area("Portal")]
    public class TransparencyScholarshipController : BaseController
    {
        private readonly IConfigurationService _configurationService;
        private readonly AkdemicContext _context;

        public TransparencyScholarshipController(
            IConfigurationService configurationService,
            AkdemicContext context
            )
        {
            _configurationService = configurationService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var configuration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TransparencyPortalManagement.SCHOLARSHIP_FOOTER);
            ViewBag.Footer = configuration;
            return View();
        }

        [HttpGet("lista")]
        public async Task<IActionResult> ScholarshipPartialView(int? page)
        {
            var pageNumber = page ?? 1;
            var pageSize = 10;

            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("es-ES");

            var query = _context.TransparencyScholarships.AsNoTracking();

            var result = query
                .Select(x => new TransparencyScholarship
                {
                    Id = x.Id,
                    Title = x.Title,
                    Url = x.Url,
                    IsFile = x.IsFile
                }).AsNoTracking();

            return PartialView(await PaginatedListViewModel<TransparencyScholarship>.CreateAsync(result, pageNumber, pageSize));
        }
    }
}
