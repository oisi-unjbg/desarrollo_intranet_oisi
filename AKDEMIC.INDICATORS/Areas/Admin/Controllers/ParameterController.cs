using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.INDICATORS.Areas.Admin.Models.ParameterViewModel;
using AKDEMIC.INDICATORS.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INDICATORS.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.INDICATORS_ADMIN)]
    [Area("Admin")]
    [Route("/admin/parametros")]
    public class ParameterController : BaseController
    {
        public ParameterController(AkdemicContext _context) : base(_context)
        {

        }

        public async Task<IActionResult> Index()
        {
            var listIndicators = await _context.Indicatorses.Select(x => new ParameterViewModel
            {
                Id = x.Id,
                Title = x.Title,
                MindRank = x.MindRank,
                MediumdRank = x.MediumdRank,
                MaxdRank = x.MaxdRank
            }).ToListAsync();
            return View(listIndicators);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateIndicators(List<ParameterViewModel> model)
        {
            foreach (var item in model)
            {
                var entity = await _context.Indicatorses.FindAsync(item.Id);
                entity.MindRank = item.MindRank;
                entity.MediumdRank = item.MediumdRank;
                entity.MaxdRank = item.MaxdRank;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}