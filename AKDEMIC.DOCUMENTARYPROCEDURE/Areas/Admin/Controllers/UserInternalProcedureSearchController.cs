// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using DocumentFormat.OpenXml.Office2021.DocumentTasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    [Route("admin/buscador/tramites-internos-usuarios")]
    public class UserInternalProcedureSearchController : BaseController
    {
        private readonly AkdemicContext _context;

        public UserInternalProcedureSearchController(
            AkdemicContext context
            )
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
            => View();

        [HttpGet("buscar-filtros")]
        public async Task<IActionResult> SearchFilters(Guid dependencyId, Guid documentTypeId, int year, int number)
        {
            var internalProcedure = await _context.InternalProcedures
                .Where(x => x.DependencyId == dependencyId && x.DocumentTypeId == documentTypeId && x.CreatedAt.HasValue && x.CreatedAt.Value.Year == year && x.Number == number)
                .FirstOrDefaultAsync();

            return Ok(internalProcedure.Id);
        }

        [HttpGet("buscar-codigo-expediente")]
        public async Task<IActionResult> SearchByCode(string documentTypeCode, int number, int year, string acrocymDependency)
        {
            var code = $"I-{documentTypeCode.ToUpper()}-{number}-{year}-{GeneralHelpers.GetInstitutionAbbreviation()}-{acrocymDependency.ToUpper()}";
            var internalProcedure = await _context.InternalProcedures
                .Where(x => x.Code == code)
                .FirstOrDefaultAsync();

            return Ok(internalProcedure.Id);
        }


    }
}
