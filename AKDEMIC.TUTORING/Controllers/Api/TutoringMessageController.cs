using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Controllers.Api
{
    [Route("api/mensajes")]
    [Authorize]
    public class TutoringMessageController : Controller
    {
        private readonly IUserService _userService;
        private readonly ITutoringMessageService _tutoringMessageService;
        private readonly ITutoringStudentService _tutoringStudentService;

        public TutoringMessageController(IUserService userService, 
            ITutoringMessageService tutoringMessageService,
            ITutoringStudentService tutoringStudentService)
        {
            _userService = userService;
            _tutoringMessageService = tutoringMessageService;
            _tutoringStudentService = tutoringStudentService;
        }

        /// <summary>
        /// Obtiene los mensajes de tutorados por estudiante logeado
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("alumno/get")]
        [Authorize(Roles = ConstantHelpers.ROLES.TUTORING_STUDENT)]
        public async Task<IActionResult> GetAttendanceByTeacher()
        {
            var user = await _userService.GetByUserName(HttpContext.User.Identity.Name);
            var tutoringStudent = await _tutoringStudentService.GetByUserId(user.Id);
            var data = await _tutoringMessageService.GetAllByTutoringStudentIdAndTutorId(tutoringStudent.StudentId);
            var result = data.Select(x => new
            {
                title = x.Title,
                text =  x.Message,
                time = x.CreatedAt?.ElapsedTime()
            }).ToList();
            return Ok(result);
        }
    }
}
