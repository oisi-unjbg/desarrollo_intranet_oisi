using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Controllers.Api
{
    [Route("api/tutores")]
    [Authorize]
    public class TutorController : Controller
    {
        private readonly ITutorService _tutorService;
        private readonly IUserService _userService;
        private readonly ITutoringStudentService _tutoringStudentService;

        public TutorController(ITutorService tutorService,
            IUserService userService,
            ITutoringStudentService tutoringStudentService)
        {
            _tutorService = tutorService;
            _userService = userService;
            _tutoringStudentService = tutoringStudentService;
        }

        /// <summary>
        /// Obtiene una lista de los tutores
        /// </summary>
        /// <param name="careerId">Identificador de escuela profesional</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll(Guid? careerId = null)
        {
            var data = careerId.HasValue
                ? await _tutorService.GetAllByCareerIdAndTermId(careerId.Value)
                : await _tutorService.GetAll();
            var result = data.Select(x => new
            {
                id = x.UserId,
                text = x.User.FullName
            }).ToList();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los tutores por escuela profesional
        /// </summary>
        /// <param name="careerId">Identificador de escuela profesional</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("~/api/carreras/{careerId}/tutores/get")]
        public async Task<IActionResult> GetByCareerId(Guid careerId)
        {
            var data = await _tutorService.GetAllByCareerIdAndTermId(careerId);
            var result = data.Select(x => new
            {
                id = x.UserId,
                text = x.User.FullName
            }).ToList();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los tutores por usuario logeado
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("propios/get")]
        [Authorize(Roles = ConstantHelpers.ROLES.TUTORING_STUDENT)]
        public async Task<IActionResult> GetOwnTutors()
        {
            var user = await _userService.GetByUserName(HttpContext.User.Identity.Name);
            var tutoringStudent = await _tutoringStudentService.GetByUserId(user.Id);
            var data = await _tutorService.GetAllByTutoringStudentId(tutoringStudent.StudentId);
            var result = data.Select(x => new
            {
                id = x.UserId,
                text = x.User.FullName
            }).ToList();
            return Ok(new { items = result });
        }
    }
}
