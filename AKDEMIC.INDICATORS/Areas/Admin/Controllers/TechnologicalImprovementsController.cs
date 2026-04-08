// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Indicators;
using AKDEMIC.INDICATORS.Areas.Admin.Models.TechnologicalImprovements;
using AKDEMIC.INDICATORS.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ThirdParty.Json.LitJson;

namespace AKDEMIC.INDICATORS.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.INDICATORS_ADMIN)]
    [Area("Admin")]
    [Route("admin/indicadores/mejoras-tecnologicas-implementadas")]
    public class TechnologicalImprovementsController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly ISelect2Service _select2Service;
        private readonly IDataTablesService _dataTablesService;

        public TechnologicalImprovementsController(
            AkdemicContext context,
            ISelect2Service select2Service,
            IDataTablesService dataTablesService
            )
        {
            _context = context;
            _select2Service = select2Service;
            _dataTablesService = dataTablesService;
        }

        [HttpGet]
        public IActionResult Index()
            => View();

        [HttpGet("gestion")]
        public IActionResult Management()
            => View();

        #region Procesos

        [HttpGet("procesos-datatable")]
        public async Task<IActionResult> ProcessesDatatable()
        {
            var parameters = _dataTablesService.GetSentParameters();

            var query = _context.IndicatorProcesses.AsNoTracking();
            int recordsFiltered = await query.CountAsync();

            var data = await query
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Id,
                    x.Description,
                    x.Code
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

        [HttpGet("procesos/select")]
        public async Task<IActionResult> ProcessesSelect()
        {
            var query = _context.IndicatorProcesses.AsNoTracking();
            var requestParameters = _select2Service.GetRequestParameters();

            var currentPage = requestParameters.CurrentPage != 0 ? requestParameters.CurrentPage - 1 : 0;
            var result = await query.ToSelect2(requestParameters, (x) => new Select2Structs.Result
            {
                Id = x.Id,
                Text = x.Code
            }, ConstantHelpers.SELECT2.DEFAULT.PAGE_SIZE);

            return Ok(result);
        }

        [HttpPost("procesos/agregar")]
        public async Task<IActionResult> AddProcesses(ProcessesViewModel model)
        {
            var entity = new IndicatorProcesses
            {
                Code = model.Code,
                Description = model.Description
            };

            await _context.IndicatorProcesses.AddAsync(entity);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPost("procesos/editar")]
        public async Task<IActionResult> EditProcesses(ProcessesViewModel model)
        {
            var entity = await _context.IndicatorProcesses.Where(x => x.Id == model.Id.Value).FirstOrDefaultAsync();

            entity.Code = model.Code;
            entity.Description = model.Description;

            await _context.SaveChangesAsync();
            return Ok();
        }


        [HttpPost("procesos/eliminar")]
        public async Task<IActionResult> DeleteProcesses(Guid id)
        {
            var entity = await _context.IndicatorProcesses.Where(x => x.Id == id).FirstOrDefaultAsync();
            _context.IndicatorProcesses.Remove(entity);
            await _context.SaveChangesAsync();
            return Ok();
        }

        #endregion


        #region Mejoras

        [HttpGet("mejoras-datatable")]
        public async Task<IActionResult> ImprovementsDatatable()
        {
            var parameters = _dataTablesService.GetSentParameters();

            var query = _context.IndicatorImprovements.AsNoTracking();
            int recordsFiltered = await query.CountAsync();

            var data = await query
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Id,
                    x.Year,
                    x.Number,
                    x.IndicatorProcessesId,
                    IndicatorProcesses = x.IndicatorProcesses.Code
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

        [HttpPost("mejoras/agregar")]
        public async Task<IActionResult> AddImprovements(ImprovementViewModel model)
        {
            var entity = new IndicatorImprovement
            {
                Number = model.Number,
                IndicatorProcessesId = model.IndicatorProcessesId,
                Year = model.Year
            };

            await _context.IndicatorImprovements.AddAsync(entity);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPost("mejoras/editar")]
        public async Task<IActionResult> EditImprovements(ImprovementViewModel model)
        {
            var entity = await _context.IndicatorImprovements.Where(x => x.Id == model.Id.Value).FirstOrDefaultAsync();

            entity.Number = model.Number;
            entity.IndicatorProcessesId = model.IndicatorProcessesId;
            entity.Year = model.Year;
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPost("mejoras/eliminar")]
        public async Task<IActionResult> DeleteImprovements(Guid id)
        {
            var entity = await _context.IndicatorImprovements.Where(x => x.Id == id).FirstOrDefaultAsync();
            _context.IndicatorImprovements.Remove(entity);
            await _context.SaveChangesAsync();

            return Ok();
        }
        #endregion
    }
}
