using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ForumViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.JOBEXCHANGE.Helpers;
using AKDEMIC.ENTITIES.Models.Intranet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using System.Collections.Generic;
using AKDEMIC.CORE.Extensions;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
    [Area("Admin")]
    [Route("admin/foros")]
    public class ForumController : BaseController
    {
        private readonly IForumService _forumService;
        private readonly IForumCareerService _forumCareerService;
        private readonly ICareerService _careerService;

        public ForumController(
            IForumService forumService,
            IForumCareerService forumCareerService,
            ICareerService careerService

        ) : base()
        {
            _forumService = forumService;
            _careerService = careerService;
            _forumCareerService = forumCareerService;
        }

        /// <summary>
        /// Obtiene la vista inicial de los foros
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene una lista de todos los foros en el sistema de bolsa
        /// </summary>
        /// <returns>Retorna una lista de los foros</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetForums()
        {
            var forums = await _forumService.GetAllBySystem(ConstantHelpers.Project.CONSTANT_CODE);
            var result = forums
                .Select(s => new
                {
                    creationDate = s.CreatedAt.ToLocalDateFormat(),
                    state = s.Active,
                    description = s.Description,
                    name = s.Name,
                    id = s.Id
                }).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el foro a editar
        /// </summary>
        /// <param name="Id">Identificador del foro</param>
        /// <returns>Retorna el foro</returns>
        [HttpGet("editar/{Id}")]
        public async Task<IActionResult> GetForumById(Guid Id)
        {
            var careerCount = await _careerService.Count();

            var forum = await _forumService.GetWithIncludes(Id);
            var result = new
            {
                forum.Active,
                forum.Description,
                forum.Id,
                forum.Name,
                forum.CanUploadFile,
                Careers = forum.ForumCareers.Count == careerCount ? new Guid[] { Guid.Empty } : forum.ForumCareers.Select(y => y.CareerId).ToArray()
            };
            return Ok(result);
        }

        /// <summary>
        /// Obtiene las carreras en formato select
        /// </summary>
        /// <returns>Retorna una lista de carreras en formato de select</returns>
        [HttpGet("carreras")]
        public async Task<IActionResult> GetCareers()
        {
            var careers = await _careerService.GetAll();
            var result = careers
                .Select(x => new
                {
                    x.Id,
                    Text = x.Name
                }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Crea un nuevo foro
        /// </summary>
        /// <param name="model">Modelo que contiene el nuevo Foro</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreateForum(ForumViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();
            var allCareers = false;
            var forum = new Forum
            {
                Active = true,
                Description = model.Description,
                Name = model.Name,
                CanUploadFile = model.CanUploadFile,
                System = ConstantHelpers.Project.CONSTANT_CODE,
                ForumCareers = new List<ForumCareer>()
            };

            allCareers = model.Careers == null ? true : model.Careers.Any(x => x == Guid.Empty);
            if (allCareers)
            {
                var careers = await _careerService.GetAll();
                var forumCareers = careers.Select(x => new ForumCareer
                {
                    CareerId = x.Id
                }).ToList();
                forum.ForumCareers = forumCareers;
            }
            else
            {
                foreach (var career in model.Careers)
                {
                    var forumCareer = new ForumCareer
                    {
                        CareerId = career
                    };

                    forum.ForumCareers.Add(forumCareer);
                }
            }
            await _forumService.Insert(forum);
            return Ok();
        }

        /// <summary>
        /// Actualiza el foro
        /// </summary>
        /// <param name="model">Modelo que contiene el foro y los parametros a actualizar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> UpdateForum(ForumViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();
            var forum = await _forumService.GetWithIncludes(model.Id);
            _forumCareerService.DeleteRangeWithOutSaving(forum.ForumCareers);

            var allCareers = model.Careers.Any(x => x == Guid.Empty);

            if (allCareers)
            {
                var careers = await _careerService.GetAll();
                var forumCareers = careers.Select(x => new ForumCareer
                {
                    CareerId = x.Id
                }).ToList();
                forum.ForumCareers = forumCareers;
            }
            else
            {
                foreach (var career in model.Careers)
                {
                    var forumCareer = new ForumCareer
                    {
                        CareerId = career
                    };

                    forum.ForumCareers.Add(forumCareer);
                }
            }

            forum.Name = model.Name;
            forum.Description = model.Description;
            forum.Active = model.Active;
            forum.CanUploadFile = model.CanUploadFile;
            await _forumService.Update(forum);
            return Ok();
        }

        /// <summary>
        /// Elimina el foro
        /// </summary>
        /// <param name="model">Modelo que contiene el foro a eliminar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> DeleteForum(ForumViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();

            try
            {
                await _forumService.DeteleInformationForum(model.Id);

                return Ok();
            }
            catch (Exception)
            {
                return BadRequest();
            }

        }
    }
}
