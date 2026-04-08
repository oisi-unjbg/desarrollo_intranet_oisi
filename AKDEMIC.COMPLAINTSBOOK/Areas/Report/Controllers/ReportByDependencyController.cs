// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.COMPLAINTSBOOK.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ThirdParty.Json.LitJson;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;

namespace AKDEMIC.COMPLAINTSBOOK.Areas.Report.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN
    )]
    [Area("Report")]
    [Route("reportes/por-dependencia")]
    public class ReportByDependencyController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly IUserService _userService;

        public ReportByDependencyController(
            AkdemicContext context,
            IUserService userService
            )
        {
            _context = context;
            _userService = userService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("grafico-dependencia")]
        public async Task<IActionResult> ChartByDependency(string startDate, string endDate, string dependenciesJson)
        {
            var query = _context.Complaints.AsNoTracking();

            if (!string.IsNullOrEmpty(dependenciesJson))
            {
                var dependencies = JsonConvert.DeserializeObject<List<Guid>>(dependenciesJson);
                query = query.Where(x => x.DependencyId.HasValue && dependencies.Contains(x.DependencyId.Value));
            }

            if (!string.IsNullOrEmpty(startDate))
            {
                var start = ConvertHelpers.DatepickerToDatetime(startDate);
                query = query.Where(x => x.CreatedAt.Value.Date >= start);
            }

            if (!string.IsNullOrEmpty(endDate))
            {
                var end = ConvertHelpers.DatepickerToDatetime(endDate);
                query = query.Where(x => x.CreatedAt.Value.Date <= end);
            }

            var data = await query
                .GroupBy(x => x.Dependency.Name)
                .Select(x => new
                {
                    x.Key,
                    count = x.Count()
                })
                .ToListAsync();

            var result = new
            {
                Name = "Cant. Reclamos",
                Data = data
                .Select(x => new object[]
                {
                    x.Key,
                    x.count
                }).ToList()
            };

            return Ok(result);
        }

        [HttpGet("grafico-por-mes")]
        public async Task<IActionResult> ChartByMonths(string startDate, string endDate, string dependenciesJson)
        {
            var query = _context.Complaints.AsNoTracking();

            if (!string.IsNullOrEmpty(dependenciesJson))
            {
                var dependencies = JsonConvert.DeserializeObject<List<Guid>>(dependenciesJson);
                query = query.Where(x => x.DependencyId.HasValue && dependencies.Contains(x.DependencyId.Value));
            }

            if (!string.IsNullOrEmpty(startDate))
            {
                var start = ConvertHelpers.DatepickerToDatetime(startDate);
                query = query.Where(x => x.CreatedAt.Value.Date >= start);
            }

            if (!string.IsNullOrEmpty(endDate))
            {
                var end = ConvertHelpers.DatepickerToDatetime(endDate);
                query = query.Where(x => x.CreatedAt.Value.Date <= end);
            }

            var data = await query
                .GroupBy(x => x.CreatedAt.Value.Month)
                .Select(x => new
                {
                    x.Key,
                    count = x.Count()
                })
                .ToListAsync();

            var result = new
            {
                Name = "Cant. Reclamos",
                Data = data
                .Select(x => new object[]
                {
                    ConstantHelpers.MONTHS.VALUES[x.Key],
                    x.count
                }).ToList()
            };

            return Ok(result);
        }

    }
}
