using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.ProcedureViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.DOCUMENT_RECEPTION + "," + ConstantHelpers.ROLES.OFFICE + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/tramites/categorias")]
    public class ProcedureCategoryController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISelect2Service _select2Service;

        private readonly IProcedureCategoryService _procedureCategoryService;
        private readonly IProcedureService _procedureService;
        private readonly IProcedureSubcategoryService _procedureSubcategoryService;

        public ProcedureCategoryController(
            IDataTablesService dataTablesService,
            ISelect2Service select2Service,
            IProcedureCategoryService procedureCategoryService,
            IProcedureService procedureService,
            IProcedureSubcategoryService procedureSubcategoryService
        )
        {
            _dataTablesService = dataTablesService;
            _select2Service = select2Service;
            _procedureCategoryService = procedureCategoryService;
            _procedureService = procedureService;
            _procedureSubcategoryService = procedureSubcategoryService;
        }

        /// <summary>
        /// Obtiene el listado de categorias
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [Route("get")]
        public async Task<IActionResult> GetProcedureCategories()
        {
            var result = await _procedureCategoryService.GetAll();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de categorias para ser usado en tablas
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un Ok</returns>
        [Route("datatable/get")]
        public async Task<IActionResult> GetProcedureCategoriesDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _procedureCategoryService.GetProcedureCategoriesDatatable(sentParameters, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de categorias para ser usado en select
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un Ok</returns>
        [Route("select2/get")]
        public async Task<IActionResult> GetProcedureCategoriesSelect2(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _procedureCategoryService.GetProcedureCategoriesSelect2(requestParameters, searchValue ?? requestParameters.SearchTerm);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de categorias para ser usado en select2 server-side
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un OK</returns>
        [Route("tramites/select2/get")]
        public async Task<IActionResult> GetProcedureProcedureCategoriesSelect2(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _procedureCategoryService.GetProcedureProcedureCategoriesSelect2(requestParameters, searchValue ?? requestParameters.SearchTerm);

            return Ok(result);
        }

        /// <summary>
        /// Método para crear una categoría
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la nueva categoria</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [Route("crear/post")]
        [HttpPost]
        public async Task<IActionResult> CreateProcedureCategory(ProcedureCategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var procedureCategory = new ProcedureCategory
            {
                Name = model.Name
            };

            await _procedureCategoryService.Insert(procedureCategory);

            return Ok();
        }

        /// <summary>
        /// Mëtodo para editar una categoría
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados de la categoria</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [Route("editar/post")]
        [HttpPost]
        public async Task<IActionResult> UpdateProcedureCategory(ProcedureCategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var procedureCategory = await _procedureCategoryService.Get(model.Id);
            procedureCategory.Name = model.Name;

            await _procedureCategoryService.Update(procedureCategory);

            return Ok();
        }

        /// <summary>
        /// Método para eliminar una categoría
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la categoría a eliminar</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [Route("eliminar/post")]
        [HttpPost]
        public async Task<IActionResult> DeleteProcedureCategory(ProcedureCategoryViewModel model)
        {
            var procedureAny = await _procedureService.AnyProcedureByCategory(model.Id);

            if (procedureAny)
            {
                return BadRequest("Existe un trámite relacionado");
            }

            var procedureSubcategoryAny = await _procedureSubcategoryService.AnyProcedureSubcategoryByCategory(model.Id);

            if (procedureSubcategoryAny)
            {
                return BadRequest("Existe una subcategoría relacionada");
            }

            var procedureCategory = await _procedureCategoryService.Get(model.Id);

            await _procedureCategoryService.Delete(procedureCategory);

            return Ok();
        }
    }
}
