using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Coordinator.ViewModels.TutorViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Areas.Coordinator.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TUTORING_COORDINATOR)]
    [Area("Coordinator")]
    [Route("coordinador/tutores")]
    public class TutorController : BaseController
    {
        private readonly ITutorService _tutorService;
        private readonly ITutoringCoordinatorService _tutoringCoordinatorService;
        private readonly ITeacherService _teacherService;
        private readonly ICareerService _careerService;
        private readonly ITutorTutoringStudentService _tutorTutoringStudentService;
        private readonly IUserRoleService _userRoleService;
        private readonly ITutoringMessageService _tutoringMessageService;

        public TutorController(ITutorService tutorService,
            ITutoringCoordinatorService tutoringCoordinatorService,
            IUserService userService,
            IDataTablesService dataTablesService, ITermService term,
            ITeacherService teacherService,
            ICareerService careerService,
            ITutorTutoringStudentService tutorTutoringStudentService,
            IUserRoleService userRoleService,
            ITutoringMessageService tutoringMessageService) : base(term, userService, dataTablesService)
        {
            _tutorService = tutorService;
            _tutoringCoordinatorService = tutoringCoordinatorService;
            _teacherService = teacherService;
            _userRoleService = userRoleService;
            _careerService = careerService;
            _tutorTutoringStudentService = tutorTutoringStudentService;
            _tutoringMessageService = tutoringMessageService;
        }

        /// <summary>
        /// Obtiene la vista inicial de los tutores
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene el detalle del tutor
        /// </summary>
        /// <param name="id">Identificador del tutor</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Detail(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest($"Id {id} inválido.");
            var tutor = await _tutorService.GetWithData(id);
            var career = await _careerService.Get(tutor.CareerId);

            if (tutor == null)
                return BadRequest($"Tutor con id '{id}' no encontrado.");
            var model = new TutorViewModel
            {
                Id = tutor.UserId,
                Name = tutor.User.Name,
                MaternalSurname = tutor.User.MaternalSurname,
                PaternalSurname = tutor.User.PaternalSurname,
                Dni = tutor.User.Dni,
                Email = tutor.User.Email,
                PhoneNumber = tutor.User.PhoneNumber,
                PictureUrl = tutor.User.Picture,
                Sex = tutor.User.Sex,
                BirthDate = tutor.User.BirthDate.ToLocalDateFormat(),
                Address = tutor.User.Address,
                UserName = tutor.User.UserName,
                CareerId = tutor.CareerId,
                FacultyId = career.FacultyId
            };
            return View(model);
        }

        /// <summary>
        /// Obtiene una lista de los tutores según el coordinador logeado
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="type">Indicador del tipo</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetTutors(string search, int? type = null)
        {
            var user = await GetCurrentUserAsync();
            var coordinator = await _tutoringCoordinatorService.Get(user.Id);
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutorService.GetTutorsDatatable(sentParameters, search, coordinator.CareerId, type);
            return Ok(result);
        }

        /// <summary>
        /// Elimina el tutor
        /// </summary>
        /// <param name="id">Identifciador del tutor</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest($"Id {id} inválido.");
            if (await _tutorTutoringStudentService.AnyByTutor(id))
                return BadRequest($"No se puede eliminar un tutor ya asignado");

            var tutoringMessage = await _tutoringMessageService.GetAllByTutor(id);
            await _tutoringMessageService.DeleteRange(tutoringMessage);


            await _tutorService.DeleteById(id);
            var userRole = await _userRoleService.GetByUserIdAndRoleName(id, ConstantHelpers.ROLES.TUTOR);

            if (userRole != null) await _userRoleService.Delete(userRole);
            return Ok();
        }
    }
}
