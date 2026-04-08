// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INTRANET.Controllers
{
    [Route("jobs")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INTRANET_ADMIN)]
    public class JobController : BaseController
    {
        private readonly AkdemicContext _context;

        public JobController(
            AkdemicContext context
            )
        {
            _context = context;
        }

        [HttpGet("eliminar-meritos/{termName}")]
        public async Task<IActionResult> DeleteMeritOrders(string termName)
        {
            var term = await _context.Terms.Where(x => x.Name == termName).FirstOrDefaultAsync();
            var academicSummaries = await _context.AcademicSummaries.Where(x => x.TermId == term.Id).ToListAsync();

            academicSummaries.ForEach(x =>
            {
                x.MeritOrder = 0;
                x.MeritType = ConstantHelpers.ACADEMIC_ORDER.NONE;
                x.TotalMeritType = ConstantHelpers.ACADEMIC_ORDER.NONE;
                x.TotalOrder = 0;
            });

            await _context.SaveChangesAsync();

            return Ok("Resumenes académicos actualizados.");
        }
    }
}
