using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.TUTORING.Areas.Admin.Models.ForumsViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.Forum;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;

namespace AKDEMIC.TUTORING.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    [Route("admin/foros")]
    public class ForumController : BaseController
    {
        private readonly IForumService _forumService;
        private readonly ICareerService _careerService;
        private readonly IAcademicDepartmentService _academicDepartmentService;
        private readonly IMapper _mapper;
        public ForumController(IForumService forumService,
            ICareerService careerService,
            IAcademicDepartmentService academicDepartmentService,
            IMapper mapper) : base()
        {
            _forumService = forumService;
            _careerService = careerService;
            _mapper = mapper;
            _academicDepartmentService = academicDepartmentService;
        }

        /// <summary>
        /// Obtiene la vista inicial de foros
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene los foros creados en el sistema de tutoria
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetForums()
        {
            var result = await _forumService.GetForumBySystemToTutoring();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la información del foro especificado
        /// </summary>
        /// <param name="id">Identificador del foro</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("editar/{id}")]
        public async Task<IActionResult> GetForumById(Guid id)
        {
            var careerCount = await _careerService.Count();
            var forum = await _forumService.GetoForumById(id, careerCount);
            return Ok(forum);
        }

        /// <summary>
        /// Obtiene las escuelas profesionales
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("carreras")]
        public async Task<IActionResult> GetCareers()
        {
            var careers = await _careerService.GetCareersToForum();

            return Ok(careers);
        }

        /// <summary>
        /// Crea un foro para el sistema de tutorias
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros del nuevo foro</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreateForum(ForumViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();

            var modelTemplate = _mapper.Map<ForumTemplate>(model);
            var forumcareers = await _careerService.GetForumCareer(modelTemplate);

            var forum = new Forum
            {
                Active = true,
                Description = model.Description,
                Name = model.Name,
                ForumCareers = forumcareers
            };
            if (model.Rol == 1)
            {
                forum.System = ConstantHelpers.Project.CONSTANT_CODE_FORUM_COORDINATOR;
            }
            else 
            {
                forum.System = ConstantHelpers.Project.CONSTANT_CODE_FORUM_TUTOR;
            }

            await _forumService.Insert(forum);
            return Ok();
        }

        /// <summary>
        /// Actualiza un foro
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros del foro</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> UpdateForum(ForumViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();
            var modelTemplate = _mapper.Map<ForumTemplate>(model);
            await _forumService.UpdateForumCompleted(modelTemplate);

            return Ok();

        }
        /// <summary>
        /// Elimina un foro
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros del foro</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> DeleteForum(ForumViewModel model)
        {
            await _forumService.DeleteForum(model.Id);
            return Ok();
        }
    }
}
