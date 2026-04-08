// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.InstitutionalStrategicPlan;
using AKDEMIC.COMPUTERSMANAGEMENT.Controllers;
using AKDEMIC.COMPUTERSMANAGEMENT.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.ComputersManagement;
using AKDEMIC.REPOSITORY.Data;
using DocumentFormat.OpenXml.Office2021.DocumentTasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoreLinq;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.COMPUTERS_MANAGER)]
    [Area("Admin")]
    [Route("admin/pei")]
    public class InstitutionalStrategicPlanController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly AkdemicContext _context;
        private readonly ICloudStorageService _cloudStorageService;

        public InstitutionalStrategicPlanController(
            IDataTablesService dataTablesService,
            AkdemicContext context,
            ICloudStorageService cloudStorageService
            )
        {
            _dataTablesService = dataTablesService;
            _context = context;
            _cloudStorageService = cloudStorageService;
        }

        public IActionResult Index()
            => View();


        [HttpGet("get-datatable")]
        public async Task<IActionResult> GetDatatable(string search)
        {
            var parameters = _dataTablesService.GetSentParameters();

            var query = _context.InstitutionalStrategicPlans
                .OrderByDescending(x => x.CreatedAt)
                .AsNoTracking();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.Name.ToLower().Trim().Contains(search.Trim().ToLower()) || x.Description.ToLower().Trim().Contains(search.Trim().ToLower()));

            var recordsFiltered = await query.CountAsync();

            var data = await query
               .Skip(parameters.PagingFirstRecord)
               .Take(parameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Year,
                    x.Description,
                    x.FileUrl
                })
               .ToListAsync();

            var recordsTotal = data.Count;

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(InstitutionalStrategicPlanViewModel model)
        {
            var entity = new InstitutionalStrategicPlan
            {
                Name = model.Name,
                Description = model.Description,
                Year = model.Year
            };

            if (model.File != null)
                entity.FileUrl = await _cloudStorageService.UploadFile(model.File.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_STRATEGIC_PLAN, Path.GetExtension(model.File.FileName));


            await _context.InstitutionalStrategicPlans.AddAsync(entity);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(InstitutionalStrategicPlanViewModel model)
        {
            var entity = await _context.InstitutionalStrategicPlans.Where(x => x.Id == model.Id).FirstOrDefaultAsync();

            entity.Name = model.Name;
            entity.Description = model.Description;
            entity.Year = model.Year;

            if (model.File != null)
                entity.FileUrl = await _cloudStorageService.UploadFile(model.File.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_STRATEGIC_PLAN, Path.GetExtension(model.File.FileName));

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _context.InstitutionalStrategicPlans.Where(x => x.Id == id).FirstOrDefaultAsync();
            _context.InstitutionalStrategicPlans.Remove(entity);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
