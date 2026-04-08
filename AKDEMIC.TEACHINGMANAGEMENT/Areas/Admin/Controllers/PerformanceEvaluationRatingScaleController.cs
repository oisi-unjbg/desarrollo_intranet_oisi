// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.PerformanceEvaluationRaitingScaleViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.TEACHING_QUALITY)]
    [Area("Admin")]
    [Route("admin/evaluacion-docente-escala-valorativa")]
    public class PerformanceEvaluationRatingScaleController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly AkdemicContext _context;

        public PerformanceEvaluationRatingScaleController(
            IDataTablesService dataTablesService,
            AkdemicContext context
            )
        {
            _dataTablesService = dataTablesService;
            _context = context;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get-datatable")]
        public async Task<IActionResult> GetDatatable(byte? maxScore)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var query = _context.PerformanceEvaluationRatingScales
                .AsNoTracking();

            if (maxScore.HasValue)
                query = query.Where(x => x.MaxScore == maxScore);

            int recordsFiltered = await query.CountAsync();
            var data = await query
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .Select(x => new
                {
                    id = x.Id,
                    x.Value,
                    x.Description,
                    x.MaxScore
                })
                .ToListAsync();

            int recordsTotal = data.Count;

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(RaitingScaleViewModel model)
        {
            if (await _context.PerformanceEvaluationRatingScales.Where(x => x.MaxScore == model.MaxScore && x.Value == model.Value).AnyAsync())
                return BadRequest($"Se encontró un registro con valor {model.Value} - Max Puntaje {model.MaxScore}.");

            if (model.MaxScore == 4 && model.Value == 5)
                return BadRequest("No se puede seleccionar un valor mayor a 4.");

            var entity = new PerformanceEvaluationRatingScale
            {
                Description = model.Description,
                MaxScore = model.MaxScore,
                Value = model.Value
            };

            await _context.PerformanceEvaluationRatingScales.AddAsync(entity);
            await _context.SaveChangesAsync();
            return Ok();
        }


        [HttpPost("editar")]
        public async Task<IActionResult> Edit(RaitingScaleViewModel model)
        {
            var entity = await _context.PerformanceEvaluationRatingScales.Where(x => x.Id == model.Id.Value).FirstOrDefaultAsync();
            entity.Description = model.Description;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _context.PerformanceEvaluationRatingScales.Where(x => x.Id == id).FirstOrDefaultAsync();
            _context.PerformanceEvaluationRatingScales.Remove(entity);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
