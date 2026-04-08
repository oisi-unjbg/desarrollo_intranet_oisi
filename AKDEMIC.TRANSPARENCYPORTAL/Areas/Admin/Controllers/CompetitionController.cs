using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Portal;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.CompetitionViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using AKDEMIC.TRANSPARENCYPORTAL.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Route("concursos")]
    [Area("Admin")]
    public class CompetitionController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ITransparencyCompetitionService _transparencyCompetitionService;
        private readonly ITransparencyCompetitionFilesService _transparencyCompetitionFilesService;

        public CompetitionController(
            IOptions<CloudStorageCredentials> storageCredentials,
            IDataTablesService dataTablesService,
            ITransparencyCompetitionService transparencyCompetitionService,
            ITransparencyCompetitionFilesService transparencyCompetitionFilesService
        ) : base(storageCredentials)
        {
            _dataTablesService = dataTablesService;
            _transparencyCompetitionService = transparencyCompetitionService;
            _transparencyCompetitionFilesService = transparencyCompetitionFilesService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("lista")]
        public async Task<IActionResult> ListCompetition(string search)
        {
            var paginationParameter = GetDataTablePaginationParameter();

            var query = await _transparencyCompetitionService.GetAll();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x => x.Title.ToUpper().Contains(search.ToUpper()));
            }

            var filterRecordsAsync = query.Count();

            switch (paginationParameter.SortField)
            {
                default:
                    query = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? query.OrderByDescending(q => q.Id) : query.OrderBy(q => q.Id);
                    break;
            }

            var pagedList = query
                .Select(x => new
                {
                    id = x.Id,
                    title = x.Title,
                    publishDate = x.ParsedPublishDate,
                    x.ExternalLink,
                    type = ConstantHelpers.COMPETITION.Type.VALUES.ContainsKey(x.Type)
                            ? ConstantHelpers.COMPETITION.Type.VALUES[x.Type]
                            : "--",
                    state = ConstantHelpers.COMPETITION.State.VALUES.ContainsKey(x.State)
                            ? ConstantHelpers.COMPETITION.State.VALUES[x.State]
                            : "--"
                })
                .Skip(paginationParameter.CurrentNumber).Take(paginationParameter.RecordsPerPage).ToList();

            var filterRecords = filterRecordsAsync;

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        [HttpGet("{id}/get")]
        public async Task<IActionResult> GetCompetition(Guid id)
        {
            var x = await _transparencyCompetitionService.Get(id);
            var result = new
            {
                id = x.Id,
                title = x.Title,
                publishDate = x.ParsedPublishDate,
                type = x.Type,
                state = x.State,
                x.ExternalLink
            };

            return Ok(result);
        }

        [HttpGet("{id}/detalle")]
        public IActionResult GetCompetitionDetail(Guid id)
        {
            ViewBag.competitionId = id;
            return View();
        }

        [HttpGet("{id}/detalle/get")]
        public async Task<IActionResult> GetCompetitionDetailInfo(Guid id)
        {
            var x = await _transparencyCompetitionService.Get(id);
            var result = new
            {
                title = x.Title,
                publishDate = x.ParsedPublishDate,
                x.ExternalLink,
                type = ConstantHelpers.COMPETITION.Type.VALUES.ContainsKey(x.Type)
                            ? ConstantHelpers.COMPETITION.Type.VALUES[x.Type]
                            : "--",
                state = ConstantHelpers.COMPETITION.State.VALUES.ContainsKey(x.State)
                            ? ConstantHelpers.COMPETITION.State.VALUES[x.State]
                            : "--"
            };

            return Ok(result);
        }

        [HttpGet("{id}/detalle/datatable")]
        public async Task<IActionResult> GetCompetitionDetailDatatable(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var query = await _transparencyCompetitionFilesService.GetByTransparencyCompetitionId(id);

            var filtered = query.Count();

            var dataResult = query
                        .Select(x => new
                        {
                            x.Id,
                            x.FileUrl,
                            x.FileExtension,
                            Type = ConstantHelpers.COMPETITION.FileType.VALUES.ContainsKey(x.Type)
                                ? ConstantHelpers.COMPETITION.FileType.VALUES[x.Type]
                                : "-"
                        })
                        .Skip(sentParameters.PagingFirstRecord)
                        .Take(sentParameters.RecordsPerDraw)
                        .ToList();

            var total = dataResult.Count;

            var result = new DataTablesStructs.ReturnedData<object>
            {
                DrawCounter = sentParameters.DrawCounter,
                RecordsTotal = total,
                RecordsFiltered = filtered,
                Data = dataResult
            };

            return Ok(result);
        }


        [HttpPost("agregar")]
        public async Task<IActionResult> AddCompetition(CompetitionViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var publishDate = ConvertHelpers.DatepickerToUtcDateTime(model.PublishDate);

            var Competition = new TransparencyCompetition
            {
                Title = model.Title,
                PublishDate = publishDate,
                Type = model.Type,
                State = model.State,
                ExternalLink = model.ExternalLink
            };

            await _transparencyCompetitionService.Insert(Competition);

            return Ok();
        }


        [HttpPost("editar")]
        public async Task<IActionResult> UpdateCompetition(CompetitionViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var competition = await _transparencyCompetitionService.Get(model.Id);

            var publishDate = ConvertHelpers.DatepickerToUtcDateTime(model.PublishDate);

            competition.Title = model.Title;
            competition.ExternalLink = model.ExternalLink;
            competition.PublishDate = publishDate;
            competition.State = model.State;
            competition.Type = model.Type;

            await _transparencyCompetitionService.Update(competition);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteCompetition(Guid id)
        {
            await _transparencyCompetitionService.DeleteById(id);

            return Ok();
        }

        #region CompetitionFile

        [HttpGet("descargar/{id}")]
        public async Task DownloadInformationFile(Guid id)
        {
            //CompetitionFileId = Id
            var transparencyCompetitionFile = await _transparencyCompetitionFilesService.Get(id);

            if (!string.IsNullOrEmpty(transparencyCompetitionFile.FileUrl))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.COMPETITION_FILES, transparencyCompetitionFile.FileUrl.Split('/').Last());

                    // Download file             
                    var fileName = $"{transparencyCompetitionFile.FileUrl.Split('/').Last()}{transparencyCompetitionFile.FileExtension}";
                    var text = $"attachment;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                    HttpContext.Response.Headers["Content-Disposition"] = text;
                    mem.Position = 0;
                    await mem.CopyToAsync(HttpContext.Response.Body);
                }
            }
        }

        [HttpPost("archivo/agregar")]
        public async Task<IActionResult> AddCompetitionFile(CompetitionFileViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (viewModel.CompetitionFile == null)
            {
                return BadRequest("Debe ingresar un archivo PDF, Word o Excel");
            }

            var competitionFile = new TransparencyCompetitionFile
            {
                TransparencyCompetitionId = viewModel.CompetitionId,
                Type = viewModel.FileType,
                FileExtension = Path.GetExtension(viewModel.CompetitionFile.FileName)
            };
            var storage = new CloudStorageService(_storageCredentials);
            var fileUrl = await storage.UploadProductBinary(viewModel.CompetitionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.COMPETITION_FILES);

            competitionFile.FileUrl = fileUrl;

            await _transparencyCompetitionFilesService.Insert(competitionFile);
            return Ok();
        }

        [HttpPost("archivo/actualizar")]
        public async Task<IActionResult> UpdateCompetitionFile(CompetitionFileViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var competitionFile = await _transparencyCompetitionFilesService.Get(viewModel.CompetitionFileId);

            if (competitionFile == null) return BadRequest("Sucedio un Error");

            competitionFile.Type = viewModel.FileType;

            if (viewModel.CompetitionFile != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadProductBinary(viewModel.CompetitionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.COMPETITION_FILES);
                var fileExtension = Path.GetExtension(viewModel.CompetitionFile.FileName);
                competitionFile.FileUrl = fileUrl;
                competitionFile.FileExtension = fileExtension;
            }

            await _transparencyCompetitionFilesService.Update(competitionFile);
            return Ok();
        }

        [HttpGet("archivo/{id}/detalle")]
        public async Task<IActionResult> GetCompetitionFile(Guid id)
        {
            //CompetitionFileId = id
            var competitionFile = await _transparencyCompetitionFilesService.Get(id);

            var result = new
            {
                competitionFile.Type,
                CompetitionFileId = competitionFile.Id
            };

            return Ok(result);
        }

        [HttpPost("archivo/eliminar")]
        public async Task<IActionResult> DeleteCompetitionFile(Guid id)
        {
            await _transparencyCompetitionFilesService.DeleteById(id);
            return Ok();
        }

        #endregion

    }
}
