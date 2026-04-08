using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Controllers.Api
{
    [Route("api/atenciones")]
    [Authorize]
    public class TutoringAttendanceController : Controller
    {
        private readonly ITutoringAttendanceService _tutoringAttendanceService;
        private readonly IUserService _userService;

        public TutoringAttendanceController(ITutoringAttendanceService tutoringAttendanceService,
            IUserService userService, ITutoringStudentService tutoringStudentService)
        {
            _tutoringAttendanceService = tutoringAttendanceService;
            _userService = userService;
        }

        /// <summary>
        /// Obtiene los atenciones a tutorados del usuario logeado
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("profesor/get")]
        [Authorize(Roles = ConstantHelpers.ROLES.TUTOR)]
        public async Task<IActionResult> GetAttendanceByTeacher()
        {
            var user = await _userService.GetByUserName(HttpContext.User.Identity.Name);
            var data = await _tutoringAttendanceService.GetAllByTutorId(user.Id);
            var result = data.Select(x => new
            {
                text = x.TutoringStudent != null ? $"El tutorado {x.TutoringStudent.Student.User.FullName} se ha acercado a la oficina de {x.SupportOffice.Name} y ha sido atendido." : "",
                time = x.CreatedAt.ElapsedTime()
            }).ToList();
            return Ok(result);
        }
    }
}
