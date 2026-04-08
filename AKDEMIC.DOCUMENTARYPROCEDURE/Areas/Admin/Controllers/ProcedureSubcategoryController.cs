using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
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
    [Route("admin/tramites/subcategorias")]
    public class ProcedureSubcategoryController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISelect2Service _select2Service;

        private readonly IProcedureService _procedureService;
        private readonly IProcedureSubcategoryService _procedureSubcategoryService;

        public ProcedureSubcategoryController(
            IDataTablesService dataTablesService,
            ISelect2Service select2Service,
            IProcedureService procedureService,
            IProcedureSubcategoryService procedureSubcategoryService
        )
        {
            _dataTablesService = dataTablesService;
            _select2Service = select2Service;
            _procedureService = procedureService;
            _procedureSubcategoryService = procedureSubcategoryService;
        }

        /// <summary>
        /// Método para obtener el listado de sub-categorias 
        /// </summary>
        /// <returns>Retorna un OK</returns>
        [Route("get")]
        public async Task<IActionResult> GetProcedureSubcategories()
        {
            var result = await _procedureSubcategoryService.GetProcedureSubcategories();

            return Ok(result);
        }

        /// <summary>
        /// Mëtodo para obtener el listado de las sub-categorias en base a los siguientes parámetros para ser usado en tablas
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <param name="procedureCategoryId">Identificador de la cateogria</param>
        /// <returns>Retorna un OK</returns>
        [Route("datatable/get")]
        public async Task<IActionResult> GetProcedureSubcategoriesDatatable(string searchValue, Guid? procedureCategoryId = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            DataTablesStructs.ReturnedData<ProcedureSubcategory> result;

            if (procedureCategoryId != null)
            {
                result = await _procedureSubcategoryService.GetProcedureSubcategoriesDatatableByProcedureCategory(sentParameters, (Guid)procedureCategoryId, searchValue);
            }
            else
            {
                result = await _procedureSubcategoryService.GetProcedureSubcategoriesDatatable(sentParameters, searchValue);
            }

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de las sub-categorias para ser usado en select
        /// </summary>
        /// <param name="pcid">Identificador de la categoria</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un Ok</returns>
        [Route("tramites/categorias/{pcid}/select2/get")]
        public async Task<IActionResult> GetProcedureSubcategoriesSelect2ByProcedureCategory(Guid pcid, string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _procedureSubcategoryService.GetProcedureSubcategoriesSelect2ByProcedureCategory(requestParameters, pcid, searchValue ?? requestParameters.SearchTerm);

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de las sub-categorias para ser usado en select
        /// </summary>
        /// <param name="pcid">Identificador de la categoria</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un Ok</returns>
        [Route("tramites/categorias/{pcid}/tramites/select2/get")]
        public async Task<IActionResult> GetProcedureProcedureSubcategoriesSelect2ByProcedureCategory(Guid pcid, string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _procedureSubcategoryService.GetProcedureProcedureSubcategoriesSelect2ByProcedureCategory(requestParameters, pcid, searchValue ?? requestParameters.SearchTerm);

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de las sub-categorías en base a la categoría
        /// </summary>
        /// <param name="cid">Identificador de la categoría</param>
        /// <returns>Retorna un OK</returns>
        [HttpGet("categorias/{cid}/get")]
        public async Task<IActionResult> GetProcedureSubcategoriesByCategory(Guid cid)
        {
            var result = await _procedureSubcategoryService.GetProcedureSubcategoriesByCategory(cid);

            return Ok(result);
        }

        /// <summary>
        /// Método para crear una sub-categoría
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la sub-categoría</param>
        /// <returns>Retorna un OK o BadRequest</returns>
        [Route("crear/post")]
        [HttpPost]
        public async Task<IActionResult> CreateProcedureSubcategory(ProcedureSubcategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var procedureSubcategory = new ProcedureSubcategory
            {
                ProcedureCategoryId = model.ProcedureCategoryId,
                Name = model.Name
            };

            await _procedureSubcategoryService.Insert(procedureSubcategory);

            return Ok();
        }

        /// <summary>
        /// Mëtodo para editar la sub-categoría
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados de la sub-categoría</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [Route("editar/post")]
        [HttpPost]
        public async Task<IActionResult> UpdateProcedureSubcategory(ProcedureSubcategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var procedureSubcategory = await _procedureSubcategoryService.Get(model.Id);
            procedureSubcategory.ProcedureCategoryId = model.ProcedureCategoryId;
            procedureSubcategory.Name = model.Name;

            await _procedureSubcategoryService.Update(procedureSubcategory);

            return Ok();
        }

        /// <summary>
        /// Mëtodo para eliminar la sub-categoría
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la sub-categoría a eliminar</param>
        /// <returns>Retorna un OK O BadRequest</returns>
        [Route("eliminar/post")]
        [HttpPost]
        public async Task<IActionResult> DeleteProcedureSubcategory(ProcedureSubcategoryViewModel model)
        {
            var procedureAny = await _procedureService.AnyProcedureBySubcategory(model.Id);

            if (procedureAny)
            {
                return BadRequest("Existe un trámite relacionado");
            }

            var procedureSubcategory = await _procedureSubcategoryService.Get(model.Id);

            await _procedureSubcategoryService.Delete(procedureSubcategory);

            return Ok();
        }
    }
}
