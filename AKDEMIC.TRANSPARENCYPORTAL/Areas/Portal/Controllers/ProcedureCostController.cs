using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.ProcedureCostViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using AKDEMIC.TRANSPARENCYPORTAL.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Controllers
{
    [Route("servicios")]
    [Area("Portal")]
    public class ProcedureCostController : BaseController
    {
        private readonly IProcedureService _procedureService;
        private readonly ITransparencyPortalGeneralService _transparencyPortalGeneralService;

        public ProcedureCostController(ITransparencyPortalGeneralService transparencyPortalGeneralService,
            IProcedureService procedureService) : base()
        {
            _transparencyPortalGeneralService = transparencyPortalGeneralService;
            _procedureService = procedureService;
        }

        public async Task<IActionResult> Index()
        {
            var model = (await _transparencyPortalGeneralService.GetByType(ConstantHelpers.TRANSPARENCYPORTALGENERAL.TUPA))
                .Select(x => new IndexViewModel
                {
                    Description = x.Content,
                    FileName = x.Title,
                    Url = x.Url
                }).FirstOrDefault();

            if (model == null)
            {
                model = new IndexViewModel();
            }

            return View(model);
        }


        [HttpGet("lista")]
        public async Task<IActionResult> GetListProcedure()
        {
            var listRegulation = (await _procedureService.GetProcedures())
                .Select(x => new ProcedureCostViewModel
                {
                    Title = x.Name,
                    Cost = x.ProcedureRequirementsCostSum
                }).ToList();

            return Ok(new
            {
                data = listRegulation
            });
        }
    }
}
