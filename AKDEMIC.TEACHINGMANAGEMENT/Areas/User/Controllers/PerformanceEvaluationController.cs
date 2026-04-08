using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.User.Models.PerformanceEvaluationTemplateViewModel;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using static AKDEMIC.CORE.Structs.DataTablesStructs;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.User.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.DEAN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        ConstantHelpers.ROLES.TUTORING_COORDINATOR + "," +
        ConstantHelpers.ROLES.RESEARCH_COORDINATOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," +
        ConstantHelpers.ROLES.SOCIAL_RESPONSABILITY_COORDINATOR)]
    [Area("User")]
    [Route("usuario/evaluacion-desemepenio")]
    public class PerformanceEvaluationController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly IRoleService _roleService;
        private readonly ITermService _termService;
        private readonly IDataTablesService _dataTablesService;
        private readonly ITeacherService _teacherService;
        private readonly IUserService _userService;
        private readonly IPerformanceEvaluationService _performanceEvaluationService;
        private readonly IPerformanceEvaluationUserService _performanceEvaluationUserService;
        private readonly IPerformanceEvaluationCriterionService _performanceEvaluationCriterionService;
        private readonly IPerformanceEvaluationTemplateService _performanceEvaluationTemplateService;
        public PerformanceEvaluationController(
            AkdemicContext context,
            IRoleService roleService,
            ITermService termService,
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager,
            ITeacherService teacherService,
            IUserService userService,
            IPerformanceEvaluationService performanceEvaluationService,
            IPerformanceEvaluationUserService performanceEvaluationUserService,
            IPerformanceEvaluationCriterionService performanceEvaluationCriterionService,
            IPerformanceEvaluationTemplateService performanceEvaluationTemplateService) : base(userManager)
        {
            _context = context;
            _roleService = roleService;
            _termService = termService;
            _dataTablesService = dataTablesService;
            _teacherService = teacherService;
            _userService = userService;
            _performanceEvaluationService = performanceEvaluationService;
            _performanceEvaluationUserService = performanceEvaluationUserService;
            _performanceEvaluationCriterionService = performanceEvaluationCriterionService;
            _performanceEvaluationTemplateService = performanceEvaluationTemplateService;
        }

        /// <summary>
        /// Vista Principal donde se lista las evaluaciones de desempeño docente
        /// </summary>
        /// <returns>Retorna un OK</returns>
        public ActionResult Index() => View();

        /// <summary>
        /// Obtiene el listado de evaluaciones de desempeño docente habilitadas
        /// </summary>
        /// <param name="roleId">Identificador del rol a calificar</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string roleId)
        {
            string userId = _userManager.GetUserId(User);
            SentParameters sentParameters = _dataTablesService.GetSentParameters();
            ReturnedData<object> result = await _performanceEvaluationService.GetUsersDatatable(sentParameters, userId, roleId.ToString());
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de roles del usuario logueado
        /// </summary>
        /// <returns>REtorna un Ok</returns>
        [HttpGet("get/roles")]
        public async Task<IActionResult> GetRoles()
        {
            string userId = _userManager.GetUserId(User);
            IEnumerable<object> result = await _performanceEvaluationService.GetRoles(userId);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene la información del evaluador
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="roleId">Identificador del rol</param>
        /// <returns></returns>
        [HttpGet("encuesta/info/{id}/{roleId}")]
        public async Task<IActionResult> EvaluatorInfor(string id, string roleId)
        {
            ApplicationRole role = await _roleService.Get(roleId);
            object result = await _performanceEvaluationService.GetEvaluatorInfo(id, role.Name);
            return Ok(result);
        }

        /// <summary>
        /// Vista principal para calificar la evaluación de desempeño docente
        /// </summary>
        /// <param name="fromRoleId">Identificador del rol calificador</param>
        /// <param name="toUserId">Identificador del usuario a calificar</param>
        /// <returns></returns>
        [HttpGet("{fromRoleId}/encuesta/{toUserId}")]
        public async Task<IActionResult> Survey(string fromRoleId, string toUserId)
        {
            string userId = _userManager.GetUserId(User);

            var fromRole = await _roleService.Get(fromRoleId);
            var result = await _performanceEvaluationTemplateService.GetActiveTemplateByRole(fromRole.Name);

            var user = await _userService.Get(toUserId);
            var teacher = await _teacherService.GetByUserId(toUserId);

            ViewBag.Id = toUserId;
            ViewBag.FromRoleId = fromRoleId;

            PerformanceEvaluationTemplateViewModel template = new PerformanceEvaluationTemplateViewModel()
            {
                ToUser = new PerformanceEvaluationToUserViewModel
                {
                    UserId = toUserId,
                    AcademicDepartment = teacher?.AcademicDepartment?.Name,
                    FullName = teacher.User?.FullName,
                    Sex = ConstantHelpers.SEX.VALUES[user.Sex]
                },
                FromId = userId,
                Max = result.Max,
                Target = result.Target,
                Instructions = result.Instructions,
                TemplateId = result.Id,
                FromRoleId = fromRoleId,
                Questions = result.Questions.Select(x => new PerformanceEvaluationQuestionViewModel
                {
                    CreatedAt = x.CreatedAt,
                    Id = null,
                    Value = 0,
                    QuestionId = x.Id,
                    Description = x.Description,
                    CriterionId = x.PerformanceEvaluationCriterionId
                }).ToList()
            };

            if (result.EnabledCriterions)
            {
                var criterions = await _performanceEvaluationCriterionService.GetCriterions(result.Id);

                if (criterions.Any())
                {
                    template.Criterions = criterions.Select(y => new Areas.User.Models.PerformanceEvaluationTemplateViewModel.PerformanceEvaluationCriterionViewModel
                    {
                        CreatedAt = y.CreatedAt,
                        Id = y.Id,
                        Name = y.Name
                    }).ToList();
                }
            }

            if (await _performanceEvaluationUserService.ValidatePerformanceEvaluationUser(fromRoleId, result.Id, userId, toUserId))
            {
                InfoToastMessage("Ya se ha realizado la evaluación de desempeño.", "Información");
                return RedirectToAction("Index");
            }

            return View(template);
        }

        /// <summary>
        /// Método para enviar las respuestas de la evaluación
        /// </summary>
        /// <param name="model">Objeto que contiene las respuestas de la evaluación de desempeño docente</param>
        /// <returns>Retorna un OK o BadRequest</returns>
        [HttpPost("encuesta/enviar")]
        public async Task<IActionResult> SendEvaluation(PerformanceEvaluationTemplateViewModel model)
        {
            if (await _performanceEvaluationUserService.ValidatePerformanceEvaluationUser(model.FromRoleId, model.TemplateId, model.FromId, model.ToUser.UserId))
            {
                return BadRequest("Ya se ha realizado la evaluación al docente.");
            }

            if (model.Questions.Any(y => y.Value == 0))
                return BadRequest("Todas las preguntas son obligatorias.");

            List<PerformanceEvaluationResponse> responses = new List<PerformanceEvaluationResponse>();

            decimal value = 0;

            for (byte i = 0; i < model.Questions.Count; i++)
            {
                PerformanceEvaluationResponse response = new PerformanceEvaluationResponse()
                {
                    PerformanceEvaluationQuestionId = model.Questions[i].QuestionId,
                    Value = model.Questions[i].Value
                };
                value += model.Questions[i].Value;
                responses.Add(response);
            }

            if (value != 0)
            {
                value /= model.Questions.Count;
            }

            var term = await _termService.GetActiveTerm();
            var evaluation = await _performanceEvaluationService.GetPerformanceEvaluationInCourseByTerm();

            PerformanceEvaluationUser performanceEvaluationUser = new PerformanceEvaluationUser()
            {
                Value = value,
                TermId = term.Id,
                PerformanceEvaluationId = evaluation.Id,
                ToTeacherId = model.ToUser.UserId,
                Responses = responses,
                FromUserId = model.FromId,
                DateTime = DateTime.UtcNow,
                FromRoleId = model.FromRoleId,
                PerformanceEvaluationTemplateId = model.TemplateId
            };

            await _performanceEvaluationUserService.Insert(performanceEvaluationUser);

            return Ok();
        }
    }
}
