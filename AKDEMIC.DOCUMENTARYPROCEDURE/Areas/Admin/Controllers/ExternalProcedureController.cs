using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.ExternalProcedureViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/tramites/externos")]
    public class ExternalProcedureController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISelect2Service _select2Service;
        private readonly IExternalProcedureService _externalProcedureService;
        private readonly IUITService _uitService;
        private readonly IConceptService _conceptService;
        private readonly IConfigurationService _configurationService;

        public ExternalProcedureController(
            IDataTablesService dataTablesService,
            ISelect2Service select2Service,
            IExternalProcedureService externalProcedureService,
            IUITService uitService,
            IConceptService conceptService,
            IConfigurationService configurationService
        )
        {
            _dataTablesService = dataTablesService;
            _select2Service = select2Service;
            _externalProcedureService = externalProcedureService;
            _uitService = uitService;
            _conceptService = conceptService;
            _configurationService = configurationService;
        }

        /// <summary>
        /// Vista inicial de la gestión de trámites externos
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public async Task<IActionResult> Index()
        {
            var uit = await _uitService.GetCurrentUIT();
            //var hasConcept = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.EconomicManagement.ASSOCIATE_PROCEDURE_CONCEPT));
            var hasConcept = false;
            var externalProcedureViewModel = new ExternalProcedureViewModel
            {
                UITViewModel = (uit != null ? new UITViewModel
                {
                    Value = uit.Value
                } : null),
                HasConcept = hasConcept
            };

            return View(externalProcedureViewModel);
        }

        /// <summary>
        /// Obtiene el listado de los trámites externos
        /// </summary>
        /// <returns>Retorna un Ok con la información de los trámites</returns>
        [Route("get")]
        public async Task<IActionResult> GetExternalProcedures()
        {
            var result = await _externalProcedureService.GetExternalProcedures();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de los trámites externos para ser usado en tablas en base a los siguientes parámetros
        /// </summary> 
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <param name="classifierId">Identificador del clasificador</param>
        /// <param name="dependencyId">Identificador de la dependencia</param>
        /// <returns>Retorna un OK con la información de los trámites externos</returns>
        [Route("datatable/get")]
        public async Task<IActionResult> GetExternalProceduresDatatable(string searchValue, Guid? classifierId = null, Guid? dependencyId = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            DataTablesStructs.ReturnedData<ExternalProcedure> result;

            result = await _externalProcedureService.GetExternalProceduresDatatableByClassifier(sentParameters, classifierId.HasValue ? classifierId.Value : Guid.Empty, dependencyId.HasValue ? dependencyId.Value : Guid.Empty, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de tramites externos para ser usado en select
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un OK</returns>
        [Route("select2/get")]
        public async Task<IActionResult> GetExternalProceduresSelect2(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _externalProcedureService.GetExternalProceduresSelect2(requestParameters, searchValue ?? requestParameters.SearchTerm);

            return Ok(result);
        }

        /// <summary>
        /// Méotodo para crear un trámite externo
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del nuevo trámite externo</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreateExternalProcedure(ExternalProcedureViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            if (model.Code != null)
            {
                var externalProcedureAny = await _externalProcedureService.AnyExternalProcedureByCode(model.Code);

                if (externalProcedureAny)
                {
                    return BadRequest("El código ingresado ya existe");
                }
            }

            var currentUIT = await _uitService.GetCurrentUIT();

            if (currentUIT is null)
                return BadRequest($"No se encontró la UIT para el año {DateTime.UtcNow.Year}");

            var externalProcedure = new ExternalProcedure
            {
                ClassifierId = model.ClassifierId,
                DependencyId = model.DependencyId,
                Code = model.Code,
                Comment = model.Comment,
                Cost = model.Cost,
                IsTransparency = model.IsTransparency,
                Name = model.Name,
                UITId = currentUIT.Id
            };

            //if (model.ConceptId != Guid.Empty)
            //    externalProcedure.ConceptId = model.ConceptId;

            await _externalProcedureService.Insert(externalProcedure);

            return Ok();
        }

        /// <summary>
        /// Método para editar un trámite externo
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados del trámite externo</param>
        /// <returns>Retorna un OK o BadRequest</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> UpdateExternalProcedure(ExternalProcedureViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var externalProcedure = await _externalProcedureService.Get(model.Id);

            if (model.Code != null)
            {
                var externalProcedureAny = await _externalProcedureService.AnyExternalProcedureByCode(model.Code);

                if (externalProcedureAny && externalProcedure.Code != model.Code)
                {
                    return BadRequest("El código ingresado ya existe");
                }
            }

            if (model.Cost != externalProcedure.Cost || !externalProcedure.UITId.HasValue)
            {
                var currentUIT = await _uitService.GetCurrentUIT();

                if(currentUIT is null)
                    return BadRequest($"No se encontró la UIT para el año {DateTime.UtcNow.Year}");

                externalProcedure.UITId = currentUIT.Id;
            }

            externalProcedure.ClassifierId = model.ClassifierId;
            externalProcedure.DependencyId = model.DependencyId;
            externalProcedure.Code = model.Code;
            externalProcedure.Comment = model.Comment;
            externalProcedure.Cost = model.Cost;
            externalProcedure.IsTransparency = model.IsTransparency;
            externalProcedure.Name = model.Name;
            externalProcedure.ConceptId = null;

            //if (model.ConceptId != Guid.Empty)
            //    externalProcedure.ConceptId = model.ConceptId;

            await _externalProcedureService.Update(externalProcedure);

            return Ok();
        }

        /// <summary>
        /// Método para eliminar un trámite externo
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del trámite a eliminar</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> DeleteExternalProcedure(ExternalProcedureViewModel model)
        {
            var externalProcedure = await _externalProcedureService.Get(model.Id);

            /*if (externalProcedure.StaticType != null)
            {
                return BadRequest("No se puede eliminar un registro estático");
            }*/

            await _externalProcedureService.Delete(externalProcedure);

            return Ok();
        }

        /// <summary>
        /// Método para obtener los detalles del concepto
        /// </summary>
        /// <param name="id">identificador del concepto</param>
        /// <returns>Retorna un OK con la información del concepto</returns>
        [HttpGet("concepto/get/{id}")]
        public async Task<IActionResult> GetConcept(Guid id)
        {
            var concept = await _conceptService.GetConcept(id);

            return Ok(concept);
        }
    }
}
