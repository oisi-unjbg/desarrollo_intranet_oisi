using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.DocumentaryRecordTypeViewModels;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.Controllers
{
    [Area("DocumentReception")]
    [Route("mesa-partes/tipos-expedientes")]
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.DOCUMENT_RECEPTION + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    public class DocumentaryRecordTypeController : Controller
    {
        private readonly IDocumentaryRecordTypeService _documentaryRecordTypeService;
        private readonly IDataTablesService _dataTablesService;
        private readonly AkdemicContext _context;

        public DocumentaryRecordTypeController(
            IDocumentaryRecordTypeService documentaryRecordTypeService,
            IDataTablesService dataTablesService,
            AkdemicContext context
        )
        {
            _documentaryRecordTypeService = documentaryRecordTypeService;
            _dataTablesService = dataTablesService;
            _context = context;
        }

        /// <summary>
        /// Vista donde se muestra el listado de tipos de expedientes
        /// </summary>
        /// <returns>Vista principal</returns>
        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Método para obtener el listado de tipos de expedientes para ser usado en tablas
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Listado de tipos de expedientes</returns>
        [HttpGet("listar")]
        public async Task<IActionResult> GetDocumentaryRecordTypes(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            sentParameters.SearchValue = searchValue;

            var tuple = await _documentaryRecordTypeService.GetDocumentaryRecordTypes(sentParameters);

            var result = _dataTablesService.GetPaginationObject(tuple.Item1, tuple.Item2);

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de tipos de expedientes
        /// </summary>
        /// <returns>Listado de tipos de expedientes</returns>
        [Route("todos")]
        public async Task<IActionResult> GetAllDocumentaryRecordTypes()
        {
            var result = (await _documentaryRecordTypeService.GetAll())
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                });

            return Ok(result);
        }

        /// <summary>
        /// Método para crear un nuevo tipo de expediente
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los datos del nuevo tipo de expediente</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> AddDocumentaryRecordType(DocumentaryRecordTypeViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var anyDelete = await _context.DocumentaryRecordTypes.Where(x => x.Code == viewModel.Code).IgnoreQueryFilters().FirstOrDefaultAsync();

            if(anyDelete != null)
            {
                anyDelete.DeletedAt = null;
                anyDelete.DeletedBy = null;
                anyDelete.Name = viewModel.Name;

                await _documentaryRecordTypeService.Update(anyDelete);
                return Ok();
            }

            if (await _documentaryRecordTypeService.IsCodeDuplicated(viewModel.Code))
                return BadRequest("El código del tipo de expediente ingresado ya existe");

            var documentaryRecordType = new DocumentaryRecordType
            {
                Code = viewModel.Code,
                Name = viewModel.Name
            };

            await _documentaryRecordTypeService.Insert(documentaryRecordType);

            return Ok();
        }

        /// <summary>
        /// Método para editar un tipo de expediente
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los datos actualizados del tipo de expediente</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> EditDocumentaryRecordType(DocumentaryRecordTypeViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            if (await _documentaryRecordTypeService.IsCodeDuplicated(viewModel.Code, viewModel.Id))
                return BadRequest("El código del tipo de expediente ingresado ya existe");

            var documentaryRecordType = await _documentaryRecordTypeService.Get(viewModel.Id);

            if (documentaryRecordType == null)
                return BadRequest();

            documentaryRecordType.Code = viewModel.Code;
            documentaryRecordType.Name = viewModel.Name;

            await _documentaryRecordTypeService.Update(documentaryRecordType);

            return Ok();
        }

        /// <summary>
        /// Método para obtener los detalles del tipo de expediente
        /// </summary>
        /// <param name="id">Identificador del tipo de expediente</param>
        /// <returns>Datos del tipo de expediente</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> DetailDocumentaryRecordType(Guid id)
        {
            var documentaryRecordType = await _documentaryRecordTypeService.Get(id);

            if (documentaryRecordType == null)
                return BadRequest();

            var viewModel = new DocumentaryRecordTypeViewModel
            {
                Id = documentaryRecordType.Id,
                Code = documentaryRecordType.Code,
                Name = documentaryRecordType.Name
            };

            return Ok(viewModel);
        }

        /// <summary>
        /// Método para eliminar un tipo de expediente
        /// </summary>
        /// <param name="id">Identificador del tipo de expediente</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{id}/eliminar")]
        public async Task<IActionResult> DeleteDocumentaryRecordType(Guid id)
        {
            var documentaryRecordType = await _documentaryRecordTypeService.Get(id);

            if (documentaryRecordType == null)
                return BadRequest();

            var hasAnyUserExternalProcedure = await _documentaryRecordTypeService.HasRelatedUserProcedures(documentaryRecordType.Id);

            if (hasAnyUserExternalProcedure)
                return BadRequest();

            await _documentaryRecordTypeService.Delete(documentaryRecordType);

            return Ok();
        }
    }
}
