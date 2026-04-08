using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.RecordDocumentTypeViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.Controllers
{
    [Area("DocumentReception")]
    [Route("mesa-partes/tipos-documentos")]
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.DOCUMENT_RECEPTION + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    public class RecordDocumentTypeController : Controller
    {
        private readonly IDocumentTypeService _documentTypeService;
        private readonly IDataTablesService _dataTablesService;

        public RecordDocumentTypeController(
            IDocumentTypeService documentTypeService,
            IDataTablesService dataTablesService
        )
        {
            _documentTypeService = documentTypeService;
            _dataTablesService = dataTablesService;
        }

        /// <summary>
        /// Vista principal donde se gestionan los tipos de documentos
        /// </summary>
        /// <returns>Vista principal</returns>
        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Método para listar los tipos de documentos para ser usado en tablas
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Listado de tipos de documentos</returns>
        [HttpGet("listar")]
        public async Task<IActionResult> GetRecordDocumentTypes(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            sentParameters.SearchValue = searchValue;

            var tuple = await _documentTypeService.GetDatatableDocumentTypes(sentParameters);

            var result = _dataTablesService.GetPaginationObject(tuple.Item1, tuple.Item2);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de los tipos de documentos
        /// </summary>
        /// <param name="search">Texto de búsqueda</param>
        /// <returns>Listado de los tipos de documentos</returns>
        [Route("todos")]
        public async Task<IActionResult> GetAllRecordDocumentTypes(string search)
        {
            var result = (await _documentTypeService.GetAll())
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                });
            return Ok(result);
        }

        /// <summary>
        /// Método para crear un tipo de documento
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los datos del nuevo tipo de documento</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> AddRecordDocumentType(RecordDocumentTypeViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            if (await _documentTypeService.HasCode(viewModel.Code))
                return BadRequest("El código del tipo de expediente ingresado ya existe");

            var documentType = new DocumentType
            {
                Code = viewModel.Code,
                Name = viewModel.Name
            };

            await _documentTypeService.Insert(documentType);

            return Ok();
        }

        /// <summary>
        /// Método para editar un tipo de documento
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los datos actualizados del tipo de documento</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> EditRecordDocumentType(RecordDocumentTypeViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            if (await _documentTypeService.HasCode(viewModel.Code, viewModel.Id))
                return BadRequest("El código del tipo de expediente ingresado ya existe");

            var recordDocumentType = await _documentTypeService.Get(viewModel.Id);

            if (recordDocumentType == null)
                return BadRequest();

            recordDocumentType.Code = viewModel.Code;
            recordDocumentType.Name = viewModel.Name;

            await _documentTypeService.Update(recordDocumentType);

            return Ok();
        }

        /// <summary>
        /// Obtiene los detalles del tipo de documento
        /// </summary>
        /// <param name="id">Identificador del tipo de documento</param>
        /// <returns>Detalles del tipo de documento</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> DetailRecordDocumentType(Guid id)
        {
            var recordDocumentType = await _documentTypeService.Get(id);

            if (recordDocumentType == null)
                return BadRequest();

            var viewModel = new RecordDocumentTypeViewModel
            {
                Id = recordDocumentType.Id,
                Code = recordDocumentType.Code,
                Name = recordDocumentType.Name
            };

            return Ok(viewModel);
        }

        /// <summary>
        /// Método para eliminar un tipo de documento
        /// </summary>
        /// <param name="id">Identificador del tipo de documento</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{id}/eliminar")]
        public async Task<IActionResult> DeleteRecordDocumentType(Guid id)
        {
            var recordDocumentType = await _documentTypeService.Get(id);

            if (recordDocumentType == null)
                return BadRequest();

            var hasAnyUserExternalProcedure = await _documentTypeService.HasRelated(recordDocumentType.Id);

            if (hasAnyUserExternalProcedure)
                return BadRequest();

            await _documentTypeService.Delete(recordDocumentType);

            return Ok();
        }
    }
}
