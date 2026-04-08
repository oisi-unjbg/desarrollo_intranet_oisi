using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.PerformanceEvaluationTemplateViewModel;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static AKDEMIC.CORE.Structs.DataTablesStructs;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + 
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.TEACHING_QUALITY)]
    [Area("Admin")]
    [Route("admin/plantilla-evaluacion-desempenio")]
    public class PerformanceEvaluationTemplateController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISelect2Service _select2Service;
        private readonly IPerformanceEvaluationTemplateService _performanceEvaluationTemplateService;
        private readonly IPerformanceEvaluationQuestionService _performanceEvaluationQuestionService;
        private readonly IPerformanceEvaluationCriterionService _performanceEvaluationCriterionService;

        public PerformanceEvaluationTemplateController(
            IDataTablesService dataTablesService,
            ISelect2Service select2Service,
            IPerformanceEvaluationQuestionService performanceEvaluationQuestionService,
            IPerformanceEvaluationCriterionService performanceEvaluationCriterionService,
            IPerformanceEvaluationTemplateService performanceEvaluationTemplateService) : base()
        {
            _dataTablesService = dataTablesService;
            _select2Service = select2Service;
            _performanceEvaluationQuestionService = performanceEvaluationQuestionService;
            _performanceEvaluationCriterionService = performanceEvaluationCriterionService;
            _performanceEvaluationTemplateService = performanceEvaluationTemplateService;
        }

        #region Templates

        /// <summary>
        /// Vista principal donde se muestran las opciones para crear, editar y eliminar plantillas de evaluación de desempeño docente
        /// </summary>
        /// <returns>Retorna la vista principal</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Listado de plantillas creadas
        /// </summary>
        /// <param name="searchValue">texto de búsqueda</param>
        /// <returns>Retorna un objeto con los datos para ser usado en tablas</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string searchValue)
        {
            SentParameters sentParameters = _dataTablesService.GetSentParameters();
            ReturnedData<object> result = await _performanceEvaluationTemplateService.GetPerformanceEvaluationTemplatesDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los detalles de una plantilla
        /// </summary>
        /// <param name="id">Identificador de la plantilla</param>
        /// <returns>Retorna el objeto que con tiene los detalles</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> GetPerformanceEvaluationTemplate(Guid id) => Ok(await _performanceEvaluationTemplateService.GetPerformanceEvaluationTemplate(id));

        /// <summary>
        /// Método para agregar una plantilla
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la nueva plantilla</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no registrar la plantilla.</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> AddPerformanceEvaluationTemplate([Bind(Prefix = "Add")] PerformanceEvaluationTemplateViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Verifique los datos ingresados.");
                }

                if (await _performanceEvaluationTemplateService.AnyPerformanceEvaluationTemplateByName(model.Name, null))
                {
                    return BadRequest("Ya existe una plantilla con el mismo nombre.");
                }

                if (model.Max != 4 && model.Max != 5)
                {
                    return BadRequest("Debe seleccionar una de las opciones válidas para el puntaje máximo.");
                }

                PerformanceEvaluationTemplate entity = new PerformanceEvaluationTemplate()
                {
                    EnabledCriterions = model.EnabledCriterions,
                    Max = model.Max,
                    Name = model.Name,
                    RoleId = model.RoleId,
                    Target = model.Target,
                    Instructions = model.Instructions
                };

                await _performanceEvaluationTemplateService.Insert(entity);

                return Ok("Plantilla creada satisfactoriamente.");
            }
            catch (Exception)
            {
                return BadRequest("Error al agregar la plantilla.");
            }
        }

        /// <summary>
        /// Método para editar la plantilla
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados de la plantilla</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no editar la plantilla.</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> EditPerformanceEvaluationTemplate([Bind(Prefix = "Edit")] PerformanceEvaluationTemplateViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Verifique los datos ingresados.");
                }

                if (await _performanceEvaluationTemplateService.AnyPerformanceEvaluationTemplateByName(model.Name, model.Id))
                {
                    return BadRequest("Ya existe una plantilla con el mismo nombre.");
                }

                PerformanceEvaluationTemplate entity = await _performanceEvaluationTemplateService.Get(model.Id.Value);
                
                if (entity == null)
                {
                    return BadRequest("Plantilla no encontrada.");
                }

                entity.Name = model.Name;
                entity.Target = model.Target;
                entity.Instructions = model.Instructions;
                await _performanceEvaluationTemplateService.Update(entity);
                return Ok("Plantilla actualizada satisfactoriamente.");
            }
            catch (Exception)
            {
                return BadRequest("Error al editar la plantilla.");
            }
        }

        /// <summary>
        /// Eliminar la plantilla
        /// </summary>
        /// <param name="id">Identificador de la plantilla</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar la plantilla.</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> DeletePerformanceEvaluationTemplate(Guid id)
        {
            try
            {
                await _performanceEvaluationTemplateService.DeleteById(id);
                return Ok("La plantilla ha sido eliminada.");
            }
            catch (Exception)
            {
                return BadRequest("Error al eliminar la plantilla.");
            }
        }

        /// <summary>
        /// Método para activar una plantilla
        /// </summary>
        /// <param name="id">Identificador de la plantilla</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no activar la plantilla.</returns>
        [HttpPost("activar")]
        public async Task<IActionResult> ActivePerformanceEvaluationTemplate(Guid id)
        {
            try
            {
                await _performanceEvaluationTemplateService.Active(id);
                return Ok("La plantilla ha sido activada.");
            }
            catch (Exception)
            {
                return BadRequest("Error al activar la plantilla.");
            }
        }


        /// <summary>
        /// Vista donde se muestra la vista previa de la plantilla
        /// </summary>
        /// <param name="templateId">Identificador de la plantilla</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("previsualizar/{templateId}")]
        public async Task<IActionResult> TemplatePreview(Guid templateId)
        {
            var result = await _performanceEvaluationTemplateService.GetPerformanceEvaluationWithQuestions(templateId);
            var template = await _performanceEvaluationTemplateService.Get(templateId);

            var model = new User.Models.PerformanceEvaluationTemplateViewModel.PerformanceEvaluationTemplateViewModel()
            {
                Max = result.Max,
                TemplateId = result.Id,
                Target = result.Target,
                Instructions = result.Instructions,
                Questions = result.Questions.Select(x => new User.Models.PerformanceEvaluationTemplateViewModel.PerformanceEvaluationQuestionViewModel
                {
                    CreatedAt = x.CreatedAt,
                    CriterionId = x.PerformanceEvaluationCriterionId,
                    Id = null,
                    Value = 0,
                    QuestionId = x.Id,
                    Description = x.Description
                }).ToList()
            };

            if (template.EnabledCriterions)
            {
                var criterions = await _performanceEvaluationCriterionService.GetCriterions(templateId);

                if (criterions.Any())
                {
                    model.Criterions = criterions.Select(y => new Areas.User.Models.PerformanceEvaluationTemplateViewModel.PerformanceEvaluationCriterionViewModel
                    {
                        CreatedAt = y.CreatedAt,
                        Id = y.Id,
                        Name = y.Name
                    }).ToList();
                }
            }

            return View(model);
        }

        /// <summary>
        /// Obtiene el listado de las plantillas
        /// </summary>
        /// <returns>Retorna un objeto con las plantillas para ser usado en select</returns>
        [HttpGet("get/plantillas")]
        public async Task<IActionResult> GetTemplatesSelect2()
        {
            var parameters = _select2Service.GetRequestParameters();
            var result = await _performanceEvaluationTemplateService.GetTemplatesSelet2(parameters, parameters.SearchTerm);
            return Ok(result);
        }

        /// <summary>
        /// Método para crear una plantilla en base a otra plantilla donde se duplican las preguntas.
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la importación</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no importar la plantilla.</returns>
        [HttpPost("importar-plantilla")]
        public async Task<IActionResult> ImportPerformanceEvaluationTemplate(ImportPerformanceEvaluationTemplateViewModel model)
        {
            var newTemplate = await _performanceEvaluationTemplateService.ImportEvaluationPerformanceTemplate(model.PerformanceEvaluationTemplateId, model.NewName);
            await _performanceEvaluationTemplateService.Insert(newTemplate);
            await _performanceEvaluationTemplateService.Active(newTemplate.Id);
            return Ok();
        }

        #endregion Templates

        #region Questions

        /// <summary>
        /// Vista donde se lista las preguntas  de la plantilla
        /// </summary>
        /// <param name="id">Identificador de la plantilla</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("{id}/preguntas")]
        public async Task<IActionResult> Questions(Guid id)
        {
            PerformanceEvaluationTemplate template = await _performanceEvaluationTemplateService.Get(id);
            ViewBag.Name = template.Name;
            ViewBag.Id = id;
            ViewBag.EnabledCriterions = template.EnabledCriterions;
            return View();
        }

        /// <summary>
        /// Listado de preguntas en base a los siguientes parámetros
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <param name="id">Identificador de la plantilla</param>
        /// <returns>Retorna un objeto con los datos de las preguntas para ser usado en tablas.</returns>
        [HttpGet("preguntas/{id}/get")]
        public async Task<IActionResult> GetQuestions(string searchValue, Guid id)
        {
            SentParameters sentParameters = _dataTablesService.GetSentParameters();
            ReturnedData<object> result = await _performanceEvaluationQuestionService.GetPerformanceEvaluationQuestionsDatatable(sentParameters, id, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los detalles de las preguntas
        /// </summary>
        /// <param name="id">Identificador de la pregunta</param>
        /// <returns>Retorna el objeto con los detalles de las preguntas</returns>
        [HttpGet("pregunta/{id}/get")]
        public async Task<IActionResult> GetPerformanceEvaluationQuestion(Guid id) => Ok(await _performanceEvaluationQuestionService.GetPerformanceEvaluationQuestion(id));

        /// <summary>
        /// Método para agregar preguntas a una plantilla
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la nueva pregunta</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no registrar la pregunta.</returns>
        [HttpPost("preguntas/agregar")]
        public async Task<IActionResult> AddPerformanceEvaluationQuestion([Bind(Prefix = "Add")] PerformanceEvaluationQuestionViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Verifique los datos ingresados.");
                }

                if (await _performanceEvaluationQuestionService.AnyPerformanceEvaluationQuestionByDescription(model.Description, model.TemplateId, null))
                {
                    return BadRequest("Ya existe una pregunta con la misma descripción.");
                }

                var template = await _performanceEvaluationTemplateService.Get(model.TemplateId);

                PerformanceEvaluationQuestion entity = new PerformanceEvaluationQuestion()
                {
                    Description = model.Description,
                    PerformanceEvaluationTemplateId = model.TemplateId
                };

                if (template.EnabledCriterions)
                {
                    if (!model.CriterionId.HasValue)
                        return BadRequest("Es necesario seleccionar el criterio.");

                    entity.PerformanceEvaluationCriterionId = model.CriterionId;
                }

                await _performanceEvaluationQuestionService.Insert(entity);

                return Ok("Plantilla creada satisfactoriamente.");
            }
            catch (Exception)
            {
                return BadRequest("Error al agregar la plantilla.");
            }
        }

        /// <summary>
        /// Método para editar una pregunta
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados de la pregunta.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no editar la pregunta.</returns>
        [HttpPost("preguntas/editar")]
        public async Task<IActionResult> EditPerformanceEvaluationQuestion([Bind(Prefix = "Edit")] PerformanceEvaluationQuestionViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Verifique los datos ingresados.");
                }

                if (await _performanceEvaluationQuestionService.AnyPerformanceEvaluationQuestionByDescription(model.Description, model.TemplateId, model.Id))
                {
                    return BadRequest("Ya existe una plantilla con la misma descripción.");
                }

                PerformanceEvaluationQuestion entity = await _performanceEvaluationQuestionService.Get(model.Id.Value);

                if (entity == null)
                {
                    return BadRequest("Pregunta no encontrada.");
                }

                var template = await _performanceEvaluationTemplateService.Get(model.TemplateId);

                if (template.EnabledCriterions)
                {
                    if (!model.CriterionId.HasValue)
                        return BadRequest("Es necesario seleccionar el criterio.");

                    entity.PerformanceEvaluationCriterionId = model.CriterionId;
                }

                entity.Description = model.Description;

                await _performanceEvaluationQuestionService.Update(entity);
                return Ok("Pregunta actualizada satisfactoriamente.");
            }
            catch (Exception)
            {
                return BadRequest("Error al editar la pregunta.");
            }
        }

        /// <summary>
        /// Método para eliminar una pregunta
        /// </summary>
        /// <param name="id">Identificador de pregunta</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no actualizar la pregunta.</returns>
        [HttpPost("preguntas/eliminar")]
        public async Task<IActionResult> DeletePerformanceEvaluationQuestion(Guid id)
        {
            try
            {
                await _performanceEvaluationQuestionService.DeleteById(id);
                return Ok("La pregunta ha sido eliminada.");
            }
            catch (Exception)
            {
                return BadRequest("Error al eliminar la pregunta.");
            }
        }

        #endregion Questions

        #region Criterions

        /// <summary>
        /// Método para obtener el listado de criterios
        /// </summary>
        /// <param name="templateId">Identificador de la plantilla</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un objeto con la información de los criterios para ser usado en tablas</returns>
        [HttpGet("criterios/{templateId}/get-datatable")]
        public async Task<IActionResult> GetCriterions(Guid templateId, string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _performanceEvaluationCriterionService.GetDatatable(parameters, templateId, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Método para agregar un criterio
        /// </summary>
        /// <param name="model">Objeto que contiene la información del nuevo criterio</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("criterios/agregar")]
        public async Task<IActionResult> AddCriterion(PerformanceEvaluationCriterionViewModel model)
        {
            if (await _performanceEvaluationCriterionService.AnyByName(model.Name, model.TemplateId, null))
                return BadRequest($"Se encontró un criterio con el nombre {model.Name}");

            var entity = new PerformanceEvaluationCriterion
            {
                PerformanceEvaluationTemplateId = model.TemplateId,
                Name = model.Name,
                Description = model.Description
            };

            await _performanceEvaluationCriterionService.Insert(entity);
            return Ok();
        }

        /// <summary>
        /// Método para editar un criterio
        /// </summary>
        /// <param name="model">Objeto que contiene la información actualizada del criterio</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("criterios/editar")]
        public async Task<IActionResult> EditCriterion(PerformanceEvaluationCriterionViewModel model)
        {
            if (await _performanceEvaluationCriterionService.AnyByName(model.Name, model.TemplateId, model.Id))
                return BadRequest($"Se encontró un criterio con el nombre {model.Name}");

            var entity = await _performanceEvaluationCriterionService.Get(model.Id.Value);
            entity.Name = model.Name;
            entity.Description = model.Description;

            await _performanceEvaluationCriterionService.Update(entity);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar un criterio
        /// </summary>
        /// <param name="id">Identificador del criterio</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("criterios/eliminar")]
        public async Task<IActionResult> DeleteCriterion(Guid id)
        {
            if (await _performanceEvaluationCriterionService.AnyQuestions(id))
                return BadRequest($"El criterio tiene preguntas asignadas");

            var entity = await _performanceEvaluationCriterionService.Get(id);

            await _performanceEvaluationCriterionService.Delete(entity);
            return Ok();
        }

        #endregion
    }
}
