using AKDEMIC.ADMISSION.Areas.Admin.ViewModels.VocationalTestAnswerViewModels;
using AKDEMIC.ADMISSION.Areas.Admin.ViewModels.VocationalTestQuestionViewModels;
using AKDEMIC.ADMISSION.Areas.Admin.ViewModels.VocationalTestViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Admin")]
    [Route("admin/test-vocacional")]
    public class VocationalTestController : BaseController
    {
        private readonly IVocationalTestService _vocationalTestService;
        private readonly IVocationalTestQuestionService _vocationalTestQuestionService;
        private readonly IVocationalTestAnswerService _vocationalTestAnswerService;
        private readonly IVocationalTestAnswerCareerService _vocationalTestAnswerCareerService;
        private readonly ICareerService _careerService;

        public VocationalTestController(IVocationalTestService vocationalTestService,
            IDataTablesService dataTablesService,
            IVocationalTestQuestionService vocationalTestQuestionService,
            IVocationalTestAnswerService vocationalTestAnswerService,
            IVocationalTestAnswerCareerService vocationalTestAnswerCareerService,
            ICareerService careerService) : base(dataTablesService)
        {
            _vocationalTestService = vocationalTestService;
            _vocationalTestQuestionService = vocationalTestQuestionService;
            _vocationalTestAnswerService = vocationalTestAnswerService;
            _vocationalTestAnswerCareerService = vocationalTestAnswerCareerService;
            _careerService = careerService;
        }

        /// <summary>
        /// Obtiene la vista inicial del test vocacional
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }
        #region TEST-VOCACIONAL
        /// <summary>
        /// Obtiene una lista del test vocacional
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-test-vocacionales")]
        public async Task<IActionResult> GetDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _vocationalTestService.VocationalTestDatatable(sentParameters, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Agrega un test vocacional
        /// </summary>
        /// <param name="model">Modelo que contiene el test vocacional</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> AddVocationalTest(VocationalTestViewModel model)
        {
            if (await _vocationalTestService.ExistAnyActive())
            {
                return BadRequest("Ya existe un test vocacional activo");
            }
            var vocationalTest = new ENTITIES.Models.Admission.VocationalTest
            {
                Name = model.Description,
                IsActive = model.IsActive
            };

            await _vocationalTestService.Insert(vocationalTest);
            return Ok();
        }

        /// <summary>
        /// Obtiene la data de un test vocacional
        /// </summary>
        /// <param name="Id">Idenntificador del test vocacional</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener/{Id}")]
        public async Task<IActionResult> GetVocationalTest(Guid Id)
        {
            var vocationalTest = await _vocationalTestService.Get(Id);
            return Ok(vocationalTest);
        }

        /// <summary>
        /// Edita el test vocacional
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros del test vocacional</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> EditVocationalTest(VocationalTestViewModel model)
        {
            var vocationalTest = await _vocationalTestService.Get(model.Id);
            if (await _vocationalTestService.ExistAnyActive(model.Id))
            {
                return BadRequest("Ya existe un test vocacional activo");
            }
            vocationalTest.Name = model.Description;
            vocationalTest.IsActive = model.IsActive;
            await _vocationalTestService.Update(vocationalTest);
            return Ok();
        }

        /// <summary>
        /// Elimina el test vocacional
        /// </summary>
        /// <param name="Id">Identificador del test vocacional</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/{id}")]
        public async Task<IActionResult> DeleteVocationalTest(Guid id)
        {
            //var vocationalTestAnswer
            await _vocationalTestService.DeleteById(id);
            return Ok();
        }
        #endregion

        /// <summary>
        /// Obtiene la vista de las preguntas del test vocacional
        /// </summary>
        /// <param name="vocacionalTestId">Identificador del test vocacional</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("preguntas/{vocacionalTestId}")]
        public async Task<IActionResult> VocationalTestQuestions(Guid vocacionalTestId)
        {
            var vocationalTest = await _vocationalTestService.Get(vocacionalTestId);
            ViewBag.vocationalTestName = vocationalTest.Name;
            return View(vocacionalTestId);
        }

        /// <summary>
        /// Obtiene una lista de preguntas del test vocacional
        /// </summary>
        /// <param name="vocacionalTestId">Identificador del test vocacional</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-preguntas-test-vocacionales")]
        public async Task<IActionResult> GetVocationalTestQuestion(Guid vocationalTestId, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _vocationalTestQuestionService.VocationalTestQuestionDatatable(sentParameters, vocationalTestId, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Agrega una pregunta al test vocacional
        /// </summary>
        /// <param name="model">Modelo que contiene el la pregunta para agregar al test</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("agregar-pregunta")]
        public async Task<IActionResult> AddVocationalTestQuestion(VocationalTestQuestionViewModel model)
        {

            var vocationalTestQuestion = new ENTITIES.Models.Admission.VocationalTestQuestion
            {
                Description = model.Description,
                VocationalTestId = model.VocationalTestId
            };

            await _vocationalTestQuestionService.Insert(vocationalTestQuestion);
            return Ok();
        }

        /// <summary>
        /// Obtiene la información de la pregunta del test vocacional
        /// </summary>
        /// <param name="id">Identificador de la pregunta del test vocacional</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-pregunta/{id}")]
        public async Task<IActionResult> GetVocationalTestQuestion(Guid id)
        {
            var vocationalTestQuestion = await _vocationalTestQuestionService.Get(id);
            return Ok(vocationalTestQuestion);
        }

        /// <summary>
        /// Edita la información de la pregunta del test vocacional
        /// </summary>
        /// <param name="model">Modelo que contiene la pregunta del test vocacional</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar-pregunta")]
        public async Task<IActionResult> EditVocationalTestQuestion(VocationalTestQuestionViewModel model)
        {
            var vocationalTestQuestion = await _vocationalTestQuestionService.Get(model.Id);
            vocationalTestQuestion.Description = model.Description;


            await _vocationalTestQuestionService.Update(vocationalTestQuestion);
            return Ok();
        }

        /// <summary>
        /// Elimina la pregunta del test vocacional
        /// </summary>
        /// <param name="id">Identificador de la pregunta del test vocacional</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar-pregunta/{id}")]
        public async Task<IActionResult> DeleteVocationalTestQuestion(Guid id)
        {
            await _vocationalTestQuestionService.DeleteById(id);
            return Ok();
        }

        /// <summary>
        /// Obtiene la vista de las respuestas de la pregunta test vocacional
        /// </summary>
        /// <param name="vocacionalTestQuestionId">Identificador de la pregunta del test vocacional</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("respuestas/{vocacionalTestQuestionId}")]
        public async Task<IActionResult> VocationalTestAnswers(Guid vocacionalTestQuestionId)
        {
            var vocationalTestQuestion = await _vocationalTestQuestionService.Get(vocacionalTestQuestionId);
            ViewBag.vocationalTestQuestionName = vocationalTestQuestion.Description;
            ViewBag.vocationalTestId = vocationalTestQuestion.VocationalTestId;
            return View(vocacionalTestQuestionId);
        }

        /// <summary>
        /// Obtiene una lista de las respuestas de la pregunta del test vocacional
        /// </summary>
        /// <param name="vocacionalTestQuestionId">Identificador de la pregunta del test vocacional</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-respuestas-test-vocacionales")]
        public async Task<IActionResult> GetVocationalTestAnswerCareers(Guid vocationalTestQuestionId, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _vocationalTestAnswerService.VocationalTestAnswerDatatable(sentParameters, vocationalTestQuestionId, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Agrega una respuesta a una pregunta del test vocacional
        /// </summary>
        /// <param name="model">Modelo que contiene le respuesta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("agregar-respuesta")]
        public async Task<IActionResult> AddVocationalTestAnswer(VocationalTestAnswerViewModel model)
        {
            var vocationalTestAnswer = new ENTITIES.Models.Admission.VocationalTestAnswer
            {
                Description = model.Description,
                VocationalTestQuestionId = model.VocationalTestQuestionId
            };
            await _vocationalTestAnswerService.Insert(vocationalTestAnswer);

            if (model.Careers != null)
            {
                if (model.Careers.Count > 0)
                {
                    foreach (var item in model.Careers)
                    {
                        var vocationalTestAnswerCareer = new ENTITIES.Models.Admission.VocationalTestAnswerCareer
                        {
                            CareerId = item,
                            VocationalTestAnswerId = vocationalTestAnswer.Id,
                            Score = model.Score
                        };
                        await _vocationalTestAnswerCareerService.Insert(vocationalTestAnswerCareer);
                    }
                }
                else
                {
                    return BadRequest("No se encontraron escuelas escogidas");
                }
            }
            else
            {
                return BadRequest("No se encontraron escuelas escogidas");
            }

            return Ok();
        }

        /// <summary>
        /// Obtiene la información de una respuesta 
        /// </summary>
        /// <param name="id">Identificador de la respuesta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-respuesta/{Id}")]
        public async Task<IActionResult> GetVocationalTestAnswer(Guid id)
        {
            var vocationalTestAnswer = await _vocationalTestAnswerService.Get(id);
            var gaaa = await _vocationalTestAnswerCareerService.GetVocationalTestAnswerCareerFirstOrDefault(vocationalTestAnswer.Id);
            var careers = await _vocationalTestAnswerCareerService.GetCareersByAnswers(vocationalTestAnswer.Id);

            var result = new
            {
                vocationalTestAnswer.Id,
                vocationalTestAnswer.Description,
                careers,
                score = (gaaa != null) ? gaaa.Score : 0m
            };

            return Ok(result);
        }

        /// <summary>
        /// Edita la respuesta
        /// </summary>
        /// <param name="model">Modelo que contiene la respuesta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar-respuesta")]
        public async Task<IActionResult> EditVocationalTestAnswer(VocationalTestAnswerViewModel model)
        {
            var vocationalTestAnswer = await _vocationalTestAnswerService.Get(model.Id);
            vocationalTestAnswer.Description = model.Description;
            if (model.Careers != null)
            {
                if (model.Careers.Count >0)
                {
                    var vocationalTestAnswerCareer = await _vocationalTestAnswerCareerService.GetVocationalTestAnswerCareersFiltered(model.Id);
                    await _vocationalTestAnswerCareerService.DeleteRange(vocationalTestAnswerCareer);
                    foreach (var item in model.Careers)
                    {
                        var vocationalTestAnswerCareerNew = new ENTITIES.Models.Admission.VocationalTestAnswerCareer
                        {
                            CareerId = item,
                            VocationalTestAnswerId = vocationalTestAnswer.Id,
                            Score = model.Score
                        };
                        await _vocationalTestAnswerCareerService.Insert(vocationalTestAnswerCareerNew);
                    }
                }
            }

            await _vocationalTestAnswerService.Update(vocationalTestAnswer);
            return Ok();
        }

        /// <summary>
        /// Elimina la respuesta
        /// </summary>
        /// <param name="id">Identificador de la respuesta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar-respuesta/{id}")]
        public async Task<IActionResult> DeleteVocationalTestAnswer(Guid id)
        {
            await _vocationalTestAnswerService.DeleteById(id);
            return Ok();
        }

        /// <summary>
        /// Obtiene las escuelas profesionales
        /// </summary>
        /// <returns>Retorna un lista en formato de select</returns>
        [HttpGet("obtener-carreras")]
        public async Task<IActionResult> GetCareers()
        {
            return Ok(await _careerService.GetAllAsSelect2ClientSide());
        }
    }
}
