using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Education.ViewModels.Dina;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ESCALAFON.Areas.Education.Controllers
{
    [Area("Education")]
    [Route("educacion/usuarios")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class DinaController : BaseController
    {
        private readonly IWorkerDinaService _workerDinaService;
        private readonly IWorkerDinaSupportExperienceService _workerDinaSupportExperienceService;
        private readonly IUserService _userService;

        public DinaController(
            IWorkerDinaService workerDinaService, 
            IWorkerDinaSupportExperienceService workerDinaSupportExperienceService,
            IUserService userService
            )
        {
            _workerDinaService = workerDinaService;
            _workerDinaSupportExperienceService = workerDinaSupportExperienceService;
            _userService = userService;
        }

        /// <summary>
        /// Obtiene la informacion de la tabla de trabajadorDina del usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/dina")]
        public async Task<IActionResult> Index(string id)
        {
            var user = await _userService.Get(id);
            var dina = await _workerDinaService.GetByUserId(id);

            var model = new DinaViewModel
            {
                UserName = user.UserName,
                Id = user.Id,
                UserFullName = user.FullName,
            };

            if(dina == null)
            {
                dina = new WorkerDina
                {
                    UserId = id
                };

                await _workerDinaService.Insert(dina);

                return View(model);
            }

            model.EvaluatorExperience = dina?.EvaluatorExperience;
            model.ExperienceAsThesisSupportMember = dina?.ExperienceAsThesisSupportMember.Select(x => x.Type).ToList();
            model.IndustrialDevelopmentProducts = dina?.IndustrialDevelopmentProducts;
            model.IntellectualPropertyRights = dina?.IntellectualPropertyRights;
            model.OrcidCode = dina?.OrcidCode;
            model.OrcidProjects = dina?.OrcidProjects;
            model.Publications = dina?.Publications;
            model.ResearchProjects = dina?.ResearchProjects;
            model.ThesisAdvisoryExperience = dina?.ThesisAdvisoryExperience;

            return View(model);
        }

        /// <summary>
        /// Actualiza los campos especificados en el modelo, para el registro de trabajador de Dina
        /// </summary>
        /// <param name="model">Modelo del registro de DINA</param>
        /// <returns></returns>
        [HttpPost("dina/actualizar")]
        public async Task<IActionResult> DinaUpdate(DinaViewModel model)
        {
            var dina = await _workerDinaService.GetByUserId(model.Id);
            dina.EvaluatorExperience = model.EvaluatorExperience;
            dina.IndustrialDevelopmentProducts = model.IndustrialDevelopmentProducts;
            dina.IntellectualPropertyRights = model.IntellectualPropertyRights;
            dina.OrcidCode = model.OrcidCode;
            dina.OrcidProjects = model.OrcidProjects;
            dina.Publications = model.Publications;
            dina.ResearchProjects = model.ResearchProjects;
            dina.ThesisAdvisoryExperience = model.ThesisAdvisoryExperience;

            await _workerDinaSupportExperienceService.UpdateExperience(model.ExperienceAsThesisSupportMember, dina.Id);
            await _workerDinaService.Update(dina);
            return Ok();
        }
    }
}
