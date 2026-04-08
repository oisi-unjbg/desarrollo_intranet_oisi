using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.Controllers
{
    [Authorize]
    [Area("Dependency")]
    [Route("dependencia/documentos/tipos")]
    public class DocumentTypeController : Controller
    {
        private readonly ISelect2Service _select2Service;
        private readonly IDocumentTypeService _documentTypeService;

        public DocumentTypeController(ISelect2Service select2Service, IDocumentTypeService documentTypeService)
        {
            _select2Service = select2Service;
            _documentTypeService = documentTypeService;
        }

        /// <summary>
        /// Obtiene el listado de tipos de documentos
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [Route("get")]
        public async Task<IActionResult> GetDocumentTypes()
        {
            var result = await _documentTypeService.GetAll();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de tipos de documentos para ser usado en select server-side
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un Ok</returns>
        [Route("select2/get")]
        public async Task<IActionResult> GetDocumentTypesSelect2(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _documentTypeService.GetDocumentTypesSelect2(requestParameters, searchValue ?? requestParameters.SearchTerm);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de tipos de docuemnots para ser usado en select
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [Route("select2/2/get")]
        public async Task<IActionResult> GetSelect2DocumentTypes()
        {
            var data = await _documentTypeService.GetAll();
            var result = data.Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).ToList();
            return Ok(new
            {
                items = result
            });
        }
    }
}
