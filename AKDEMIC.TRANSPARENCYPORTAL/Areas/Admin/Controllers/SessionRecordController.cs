using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Portal;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.SessionRecordViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using AKDEMIC.TRANSPARENCYPORTAL.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN + "," +
        ConstantHelpers.ROLES.TRANSPARENCY_RECORD_MANAGER
        )]
    [Area("Admin")]
    [Route("administrador/sesiones")]
    public class SessionRecordController : BaseController
    {
        private readonly ISessionRecordService _sessionRecordService;
        private readonly ISessionRecordFilesService _sessionRecordFilesService;
        private readonly IDataTablesService _dataTablesService;
        private readonly AkdemicContext _context;

        public SessionRecordController(
            IOptions<CloudStorageCredentials> storageCredentials,
            IDataTablesService dataTablesService,
            AkdemicContext context,
            ISessionRecordService sessionRecordService,
            ISessionRecordFilesService sessionRecordFilesService
        ) : base(storageCredentials)
        {
            _sessionRecordFilesService = sessionRecordFilesService;
            _sessionRecordService = sessionRecordService;
            _dataTablesService = dataTablesService;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get()
        {
            var paginationParameter = GetDataTablePaginationParameter();

            var query = (await _sessionRecordService.GetAll())
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name
                })
                .AsQueryable();

            var filterRecordsAsync = query.Count();

            var pagedList = query
                .Skip(paginationParameter.CurrentNumber)
                .Take(paginationParameter.RecordsPerPage)
                .ToList();

            var filterRecords = filterRecordsAsync;

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Create(SessionRecordViewModel model)
        {
            var session = new SessionRecord
            {
                Name = model.Name,
                Slug = model.Name.GenerateSlug(),
                OrderByFaculty = model.EnabledFaculty,
                FacultyId = model.FacultyId
            };

            await _sessionRecordService.Insert(session);

            return RedirectToAction("Edit", new { id = session.Id });
        }

        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var x = await _sessionRecordService.Get(id);
            var model = new SessionRecordViewModel
            {
                Id = x.Id,
                Name = x.Name,
                EnabledFaculty = x.OrderByFaculty,
                Content = x.Content,
                FacultyId = x.FacultyId
            };

            return View(model);
        }

        [HttpPost("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id, SessionRecordViewModel model)
        {
            var exist = await _sessionRecordService.ExistAnyWithName(id, model.Name);

            if (exist)
            {
                return BadRequest("El título debe ser único");
            }

            var session = await _sessionRecordService.Get(id);

            session.Name = model.Name;
            session.Content = model.Content;
            session.Slug = model.Name.GenerateSlug();
            session.OrderByFaculty = model.EnabledFaculty;
            session.FacultyId = model.FacultyId;

            await _sessionRecordService.Update(session);
            return Ok();
        }

        [HttpGet("editar/{sessionRecordId}/archivos/get")]
        public async Task<IActionResult> GetFiles(Guid sessionRecordId)
        {

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _sessionRecordFilesService.GetFilesDatatable(sentParameters, sessionRecordId);
            return Ok(result);
        }

        [HttpGet("editar/{sessionRecordFileId}/archivos-data/get")]
        public async Task<IActionResult> GetSessionRecordFileData(Guid sessionRecordFileId)
        {
            var data = await _sessionRecordFilesService.GetById(sessionRecordFileId);
            return Ok(data);
        }

        [HttpPost("editar/archivos-data/post")]
        public async Task<IActionResult> EditSessionRecordFileData(SessionRecordFileViewModel model)
        {

            var sessionRecordFile = await _sessionRecordFilesService.Get(model.Id);

            if (sessionRecordFile == null)
                return BadRequest("Sucedio un error");

            var sessionRecord = await _sessionRecordService.Get(sessionRecordFile.SessionRecordId);

            sessionRecordFile.Name = model.Name;

            if (!string.IsNullOrEmpty(model.Date))
            {
                //Lo convierte en fecha sin hora
                sessionRecordFile.Date = ConvertHelpers.DatepickerToUtcDateTime(model.Date);
            }
            else
            {
                sessionRecordFile.Date = null;
            }

            if (sessionRecord.OrderByFaculty)
            {
                sessionRecordFile.FacultyId = model.FacultyId;
            }
            else
            {
                sessionRecordFile.FacultyId = null;
            }

            if (model.IsLink)
            {
                sessionRecordFile.Url = model.Url;
            }
            else
            {
                if (model.File != null)
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    var fileUrl = await storage.UploadFile(model.File.OpenReadStream(),
                  CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.SESSION_RECORD, Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);
                    sessionRecordFile.Url = fileUrl;
                }
                else
                {
                    if (sessionRecordFile.IsLink)
                    {
                        return BadRequest("Debe ingresar un archivo PDF");
                    }
                }
            }

            sessionRecordFile.IsLink = model.IsLink;

            await _sessionRecordFilesService.Update(sessionRecordFile);

            return Ok();
        }

        [HttpPost("editar/archivos/crear")]
        public async Task<IActionResult> CreateFile(FileViewModel model)
        {
            if (!model.IsLink)
            {
                if (model.File == null) return BadRequest("Debe ingresar un archivo PDF");
            }
            else
            {
                if (string.IsNullOrEmpty(model.Url)) return BadRequest("Debe ingresar la url externa");
            }

            var sessionRecord = await _sessionRecordService.Get(model.Id);

            if (sessionRecord == null) return BadRequest("Sucedió un error");

            var detail = new SessionRecordFile
            {
                Name = model.Name,
                SessionRecordId = model.Id,
                IsLink = model.IsLink
            };

            if (!string.IsNullOrEmpty(model.Date))
            {
                //Lo convierte en fecha sin hora
                detail.Date = ConvertHelpers.DatepickerToUtcDateTime(model.Date);
            }

            if (sessionRecord.OrderByFaculty)
            {
                detail.FacultyId = model.FacultyId;
            }
            else
            {
                detail.FacultyId = null;
            }

            if (model.IsLink)
            {
                detail.Url = model.Url;
            }
            else
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadFile(model.File.OpenReadStream(),
              CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.SESSION_RECORD, Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);
                detail.Url = fileUrl;

            }

            await _sessionRecordFilesService.Insert(detail);

            return Ok();
        }

        [HttpPost("archivos/eliminar")]
        public async Task<IActionResult> DeleteFile(Guid id)
        {
            var detail = await _sessionRecordFilesService.Get(id);

            if (!detail.IsLink)
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDelete(detail.Url, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.SESSION_RECORD);
            }

            await _sessionRecordFilesService.DeleteById(id);

            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _context.SessionRecords.Where(x => x.Id == id).FirstOrDefaultAsync();
            var files = await _context.SessionRecordFiles.Where(x => x.SessionRecordId == id).ToListAsync();

            _context.SessionRecordFiles.RemoveRange(files);
            _context.SessionRecords.Remove(entity);

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
