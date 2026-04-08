using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.ResolutiveActs.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.RESOLUTIVEACTS.Controllers
{
    public class JsonController : BaseController
    {
        private readonly ISorterService _sorterService;
        private readonly IResolutionCategoryService _resolutionCategoryService;
        private readonly IDocumentFileService _documentFileService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly AkdemicContext _context;
        private readonly IUserService _userService;
        private readonly ISelect2Service _select2Service;

        public JsonController(ISorterService sorterService, IResolutionCategoryService resolutionCategoryService,
            IOptions<CloudStorageCredentials> storageCredentials,
            AkdemicContext context,
            IUserService userService,
            ISelect2Service select2Service,
            IDocumentFileService documentFileService)
        {
            _sorterService = sorterService;
            _resolutionCategoryService = resolutionCategoryService;
            _documentFileService = documentFileService;
            _storageCredentials = storageCredentials;
            _context = context;
            _userService = userService;
            _select2Service = select2Service;
        }

        [HttpGet("get-clasificadores")]
        public async Task<IActionResult> GetSorters()
            => Ok(await _sorterService.GetSorterSelect2ClientSide());


        [HttpGet("get-categorias-resolucion")]
        public async Task<IActionResult> GetResolutionCategory()
            => Ok(await _resolutionCategoryService.GetResolutionCategorySelect2ClientSide());

        [HttpGet("get-administrativos")]
        public async Task<IActionResult> GetAdministrativeUsersSelect(string searchValue)
        {
            var parameters = _select2Service.GetRequestParameters();
            var result = await _userService.GetOnlyAdministrative(parameters, parameters.SearchTerm ?? searchValue);
            return Ok(result);
        }

        [HttpGet("get-plantillas/select2")]
        public async Task<IActionResult> GetDocumentTemplates()
        {
            var result = await _context.DocumentTemplates.Where(x => x.System == ConstantHelpers.SYSTEMS.RESOLUTIVE_ACTS)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name,
                    x.Html
                })
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("get-dependencias-emisoras/select2")]
        public async Task<IActionResult> GetDependenciesEnalbedResolutiveActsSelect2()
        {
            var query = _context.Dependencies.Where(x => x.EnabledResolutiveActs).AsNoTracking();
            var user = await _userService.GetUserByClaim(User);

            if (User.IsInRole(ConstantHelpers.ROLES.LEGAL_SECREATARY)
                ||

                User.IsInRole(ConstantHelpers.ROLES.RESOLUTIVE_ACTS_DIRECTOR)

                )
            {
                query = query.Where(x => x.LegalSecretaryId == user.Id || x.ResolutiveActsDirectorId == user.Id);
            }

            var result = await query
                .Select(x => new
                {
                    x.Id,
                    text = x.Name
                })
                .ToListAsync();

            return Ok(result);
        }

        #region -- Downdloads ---
        [HttpGet("descargar/actos-resolutivos/archivo/{id}")]
        public async Task DownloadResolutiveActFile(Guid id)
        {
            var documentFile = await _documentFileService.Get(id);
            var file = documentFile.UrlFile;
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileName = file;
                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.SCHOLARSHIPS_FILES, fileName);

                // Download file
                var text = $"attachment;filename=\"{fileName}\"";
                Response.Cookies.Append("fileDownload", "true");
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                mem.CopyTo(HttpContext.Response.Body);
            }
        }

        #endregion
    }
}
