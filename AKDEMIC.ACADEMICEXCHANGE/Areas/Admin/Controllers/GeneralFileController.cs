// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.GeneralFiles;
using AKDEMIC.ACADEMICEXCHANGE.Controllers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.AcademicExchange;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin/archivos")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_EXCHANGE_ADMIN)]
    public class GeneralFileController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IDataTablesService _dataTablesService;
        private readonly AkdemicContext _context;

        public GeneralFileController(
            IOptions<CloudStorageCredentials> storageCredentials,
            IDataTablesService dataTablesService,
            AkdemicContext context
            )
        {
            _storageCredentials = storageCredentials;
            _dataTablesService = dataTablesService;
            _context = context;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get-datatable")]
        public async Task<IActionResult> GetDatatable(string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var query = _context.AeGeneralFiles.OrderByDescending(x => x.CreatedAt).AsNoTracking();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.Name.ToLower().Trim().Contains(search));

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .Select(x => new
                {
                    CreatedAt = x.CreatedAt.ToLocalDateFormat(),
                    x.Id,
                    x.Number,
                    x.Name,
                    x.Path,
                    PublicationDate = x.PublicationDate == null? "" : x.PublicationDate.Value.ToLocalDateFormat(),
                    x.Status,
                    StatusText = ConstantHelpers.ACADEMIC_EXCHANGE.AE_GENERALFILE_STATUS.VALUES.ContainsKey(x.Status) ?
                    ConstantHelpers.ACADEMIC_EXCHANGE.AE_GENERALFILE_STATUS.VALUES[x.Status] : "",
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

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetTerm(Guid id)
        {
            var result = await _context.AeGeneralFiles.Where(x => x.Id == id)
                .Select(x => new GeneralFileModel
                {
                    PublicationDate = x.PublicationDate.Value.ToLocalDateFormat(),
                    Number = x.Number,
                    Status = x.Status,
                    Name = x.Name,
                    FilePath = "/imagenes/" + x.Path
                }).FirstOrDefaultAsync();

            return Ok(result);
        }
        [HttpPost("agregar")]
        public async Task<IActionResult> Add(GeneralFileModel model)
        {
            var storage = new CloudStorageService(_storageCredentials);

            var fileUrl = await storage.UploadFile(model.File.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.SCHOLARSHIP_GALLERY,
                 Path.GetExtension(model.File.FileName).ToLower(), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ACADEMIC_EXCHANGE);

            var entity = new AeGeneralFile
            {
                Name = model.Name,
                Path = fileUrl,
                PublicationDate = ConvertHelpers.DatepickerToUtcDateTime(model.PublicationDate),
                Status = model.Status,
                Number = model.Number,
            };

            await _context.AeGeneralFiles.AddAsync(entity);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(GeneralFileModel model)
        {
            var entity = await _context.AeGeneralFiles.Where(x => x.Id == model.Id).FirstOrDefaultAsync();
            entity.Name = model.Name;
            entity.PublicationDate = ConvertHelpers.DatepickerToUtcDateTime(model.PublicationDate);
            entity.Status = model.Status;

            var storage = new CloudStorageService(_storageCredentials);

            if(model.File != null)
            {
                var fileUrl = await storage.UploadFile(model.File.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.SCHOLARSHIP_GALLERY,
                 Path.GetExtension(model.File.FileName).ToLower(), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ACADEMIC_EXCHANGE);

                entity.Path = fileUrl;
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _context.AeGeneralFiles.Where(x => x.Id == id).FirstOrDefaultAsync();

            _context.AeGeneralFiles.Remove(entity);
            await _context.SaveChangesAsync();
            return Ok();
        }

    }
}
