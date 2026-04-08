using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.Annex;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ESCALAFON.Areas.User.Controllers
{
    [Area("User")]
    [Route("user/resolucion/usuarios")]
    [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS)]
    public class AnnexController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IScaleSectionService _scaleSectionService;
        private readonly IScaleSectionAnnexService _scaleSectionAnnexService;
        private readonly IStringLocalizer<AnnexController> _localizer;

        public AnnexController(IUserService userService, IScaleSectionService scaleSectionService, 
            IScaleSectionAnnexService scaleSectionAnnexService, 
            IStringLocalizer<AnnexController> localizer, IStringLocalizer<SharedResource> sharedLocalizer,
            UserManager<ApplicationUser> userManager,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials,userManager)
        {
            _userService = userService;
            _scaleSectionService = scaleSectionService;
            _scaleSectionAnnexService = scaleSectionAnnexService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene una lista de anexos segun la seccion especificada del usuario logeado
        /// </summary>
        /// <param name="sectionId">Identificador de la Seccion de escalafon</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("secciones/{sectionId}/anexos/listar")]
        public async Task<IActionResult> GetAnnexes( Guid sectionId)
        {
            var user = await _userManager.GetUserAsync(User);
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _scaleSectionAnnexService.GetScaleSectionAnnexesByPaginationParameters(user.Id, sectionId, paginationParameter);

            var filterRecords = await _scaleSectionAnnexService.GetScaleSectionAnnexesQuantity(user.Id, sectionId);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene un vista con el detalle del Anexo especificado del usuario logeado
        /// </summary>
        /// <param name="sectionId">Identificador de la seccion de escalafon</param>
        /// <param name="annexId">Identificador de la seccion del anexo</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("secciones/{sectionId}/anexos/{annexId}/detalle")]
        public async Task<IActionResult> AnnexDetail(Guid sectionId, Guid annexId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var userExists = await _userService.Any(user.Id);

                if (!userExists)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Detail", "User");
                }

                var annex = await _scaleSectionAnnexService.Get(annexId);

                if (annex == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Detail", "User");
                }

                var sectionNumber = (await _scaleSectionService.Get(sectionId)).SectionNumber;

                var viewModel = new AnnexViewModel
                {
                    AnnexId = annex.Id,
                    UserId = annex.UserId,
                    ScaleSectionId = annex.ScaleSectionId,
                    SectionNumber = sectionNumber,
                    Name = annex.Name,
                    IssueAgency = annex.IssueAgency,
                    Description = annex.Description,
                    DocumentNumber = annex.DocumentNumber,
                    AnnexDocumentUrl = annex.AnnexDocument,
                    ExpeditionDate = annex.ExpeditionDate.HasValue ? annex.ExpeditionDate.Value.ToLocalDateFormat() : null,
                    BeginDate = annex.BeginDate.HasValue ? annex.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = annex.EndDate.HasValue ? annex.EndDate.Value.ToLocalDateFormat() : null
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Detail", "User");
            }
        }
        
    }
}
