using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using AKDEMIC.TRANSPARENCYPORTAL.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Controllers
{
    [Route("concursos/seleccion")]
    [Area("Portal")]
    public class CompetitionController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IDataTablesService _dataTablesService;
        private readonly ITransparencyCompetitionService _transparencyCompetitionService;
        private readonly ITransparencyCompetitionFilesService _transparencyCompetitionFilesService;
        public CompetitionController(
            IOptions<CloudStorageCredentials> storageCredentials,
            IDataTablesService dataTablesService,
            ITransparencyCompetitionService transparencyCompetitionService,
            ITransparencyCompetitionFilesService transparencyCompetitionFilesService
        ) : base()
        {
            _storageCredentials = storageCredentials;
            _dataTablesService = dataTablesService;
            _transparencyCompetitionService = transparencyCompetitionService;
            _transparencyCompetitionFilesService = transparencyCompetitionFilesService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("lista")]
        public async Task<IActionResult> GetListCompetition(int year)
        {
            var paginationParameter = _dataTablesService.GetSentParameters();
            var result = await _transparencyCompetitionService.GetListCompetition(paginationParameter,year);

            return Ok(result);
        }
  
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
    }


}
