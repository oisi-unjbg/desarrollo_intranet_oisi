// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AKDEMIC.COMPLAINTSBOOK.Areas.Admin.ViewModels.ComplaintType;
using AKDEMIC.COMPLAINTSBOOK.Controllers;
using AKDEMIC.COMPLAINTSBOOK.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.COMPLAINTSBOOK.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.RESOLUTIVE_ACTS_ADMIN)]
    [Area("Admin")]
    [Route("admin/tipo-reclamo")]
    public class ComplaintTypeController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly AkdemicContext _context;

        public ComplaintTypeController(
            IDataTablesService dataTablesService,
            AkdemicContext context
            )
        {
            _dataTablesService = dataTablesService;
            _context = context;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get")]
        public async Task<IActionResult> GetComplaintTypeDatatable(string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var query = _context.ComplaintTypes.AsNoTracking();

            Expression<Func<ComplaintType, dynamic>> orderByPredicate = null;

            switch (parameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.CreatedAt);
                    break;
                case "1":
                    orderByPredicate = ((x) => x.Name);
                    break;
                default:
                    orderByPredicate = ((x) => x.CreatedAt);
                    break;
            }

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.Name.ToLower().Trim().Contains(search.ToLower().Trim()));

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByDescendingCondition(parameters.OrderDirection == ConstantHelpers.DATATABLE.SERVER_SIDE.DEFAULT.ORDER_DIRECTION, orderByPredicate)
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .ToListAsync();

            var recordsTotal = data.Count;

            var result = new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };

            return Ok(result);
        }

        [HttpPost("nuevo")]
        public async Task<IActionResult> Add(ComplaintTypeViewModel model)
        {
            if (await _context.ComplaintTypes.AnyAsync(y => y.Name.ToLower().Trim() == model.Name.ToLower().Trim()))
                return BadRequest($"Se encontró un tipo con el nombre {model.Name}");

            await _context.ComplaintTypes.AddAsync(new ComplaintType
            {
                Name = model.Name
            });

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(ComplaintTypeViewModel model)
        {
            if (await _context.ComplaintTypes.AnyAsync(y => y.Id != model.Id && y.Name.ToLower().Trim() == model.Name.ToLower().Trim()))
                return BadRequest($"Se encontró un tipo con el nombre {model.Name}");

            var entity = await _context.ComplaintTypes.Where(x => x.Id == model.Id).FirstOrDefaultAsync();
            entity.Name = model.Name;

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _context.ComplaintTypes.Where(x => x.Id == id).FirstOrDefaultAsync();

            _context.ComplaintTypes.Remove(entity);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
