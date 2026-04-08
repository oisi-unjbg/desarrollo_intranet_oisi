// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Linq.Expressions;
using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;
using System.Linq;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.PSYCHOLOGY)]
    [Area("Report")]
    [Route("reporte/examen-psicologico")]
    public class PsychologyTestExamController : BaseController
    {
        public PsychologyTestExamController(
            AkdemicContext context,
            IDataTablesService dataTablesService
        ) : base(context, dataTablesService)
        {

        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> OnGetDatatable(bool? state = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var query = _context.PsychologyTestQuestions.AsNoTracking();

            if (state != null)
                query = query.Where(x => x.State == state.Value);

            var data = await query
                .Select(x => new
                {
                    x.Id,
                    x.Question,
                    Category = x.Category.Name,
                    x.State,
                    StateText = x.State ? "Activo" : "Inactivo",
                    YesCount = x.PsychologyTestExams.Where(y => y.PsychologyTestQuestionId == x.Id && y.Answer).Count(),
                    NoCount = x.PsychologyTestExams.Where(y => y.PsychologyTestQuestionId == x.Id && !y.Answer).Count()
                })
                .ToListAsync();

            int recordsTotal = data.Count;

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsTotal,
                RecordsTotal = recordsTotal
            });
        }
    }
}
