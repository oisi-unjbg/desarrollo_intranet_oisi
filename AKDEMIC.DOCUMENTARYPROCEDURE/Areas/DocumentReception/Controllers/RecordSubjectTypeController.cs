using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.RecordSubjectTypeViewModels;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.Controllers
{
    [Area("DocumentReception")]
    [Route("mesa-partes/tipos-asuntos")]
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.DOCUMENT_RECEPTION + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    public class RecordSubjectTypeController : Controller
    {
        private readonly IRecordSubjectTypeService _recordSubjectTypeService;
        private readonly IDataTablesService _dataTablesService;

        public RecordSubjectTypeController(
            IRecordSubjectTypeService recordSubjectTypeService,
            IDataTablesService dataTablesService
        )
        {
            _recordSubjectTypeService = recordSubjectTypeService;
            _dataTablesService = dataTablesService;
        }

        /// <summary>
        /// Vista principal donde se gestionan los tipos de asuntos
        /// </summary>
        /// <returns>Vista principal</returns>
        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene el listado de los tipos de asuntos para ser usado en tablas
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Listado de los tipos de asuntos</returns>
        [HttpGet("listar")]
        public async Task<IActionResult> GetRecordSubjectTypes(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            sentParameters.SearchValue = searchValue;

            var tuple = await _recordSubjectTypeService.GetRecordSubjectTypes(sentParameters);

            var result = _dataTablesService.GetPaginationObject(tuple.Item1, tuple.Item2);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de los tipos de asuntos
        /// </summary>
        /// <param name="search">Texto de búsqueda</param>
        /// <returns>Listado de los tipos de asuntos</returns>
        [Route("todos")]
        public async Task<IActionResult> GetAllRecordSubjectTypes(string search)
        {
            var result = (await _recordSubjectTypeService.GetAll())
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                });

            return Ok(result);
        }

        /// <summary>
        /// Método para crear un tipo de asunto
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los datos del nuevo asunto</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> AddRecordSubjectType(RecordSubjectTypeViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            if (await _recordSubjectTypeService.IsCodeDuplicated(viewModel.Code))
                return BadRequest("El código del tipo de asunto ingresado ya existe");

            var recordSubjectType = new RecordSubjectType
            {
                Code = viewModel.Code,
                Name = viewModel.Name
            };

            await _recordSubjectTypeService.Insert(recordSubjectType);

            return Ok();
        }

        /// <summary>
        /// Método para editar un tipo de asunto
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los datos actualizados del tipo de asunto.</param>
        /// <returns>Código de estado HTTP.</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> EditRecordSubjectType(RecordSubjectTypeViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            if (await _recordSubjectTypeService.IsCodeDuplicated(viewModel.Code, viewModel.Id))
                return BadRequest("El código del tipo de asunto ingresado ya existe");

            var recordSubjectType = await _recordSubjectTypeService.Get(viewModel.Id);

            if (recordSubjectType == null)
                return BadRequest();

            recordSubjectType.Code = viewModel.Code;
            recordSubjectType.Name = viewModel.Name;

            await _recordSubjectTypeService.Update(recordSubjectType);

            return Ok();
        }

        /// <summary>
        /// Método para obtener los detalles del tipo de asunto
        /// </summary>
        /// <param name="id">Identificador del tipo de asunto</param>
        /// <returns>Detalles del tipo de asunto</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> DetailRecordSubjectType(Guid id)
        {
            var recordSubjectType = await _recordSubjectTypeService.Get(id);

            if (recordSubjectType == null)
                return BadRequest();

            var viewModel = new RecordSubjectTypeViewModel
            {
                Id = recordSubjectType.Id,
                Code = recordSubjectType.Code,
                Name = recordSubjectType.Name
            };

            return Ok(viewModel);
        }

        /// <summary>
        /// Método para eliminar un tipo de asunto
        /// </summary>
        /// <param name="id">Identificador del tipo de asunto</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{id}/eliminar")]
        public async Task<IActionResult> DeleteRecordSubjectType(Guid id)
        {
            var recordSubjectType = await _recordSubjectTypeService.Get(id);

            if (recordSubjectType == null)
                return BadRequest();

            var hasAnyUserExternalProcedure = await _recordSubjectTypeService.HasRelatedUserProcedures(recordSubjectType.Id);

            if (hasAnyUserExternalProcedure)
                return BadRequest();

            await _recordSubjectTypeService.Delete(recordSubjectType);

            return Ok();
        }
    }
}
