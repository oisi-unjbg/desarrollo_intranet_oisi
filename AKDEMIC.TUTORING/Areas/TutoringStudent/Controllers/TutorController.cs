using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.TutoringStudent.ViewModels.TutorViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Areas.TutoringStudent.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TUTORING_STUDENT)]
    [Area("TutoringStudent")]
    [Route("tutorado/tutores")]
    public class TutorController : BaseController
    {
        private readonly ITutorService _tutorService;
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly IStudentService _studentService;
        private readonly ITutorTutoringStudentService _tutorTutoringStudentService;

        public TutorController(ITutorService tutorService,
            IStudentService studentService,
            ITutoringStudentService tutoringStudentService,
            ITutorTutoringStudentService tutorTutoringStudentService,
            IUserService userService) : base(userService)
        {
            _tutorService = tutorService;
            _studentService = studentService;
            _tutoringStudentService = tutoringStudentService;
            _tutorTutoringStudentService = tutorTutoringStudentService;
        }

        /// <summary>
        /// Obtiene la vista de los tutores
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene los tutores por estudiante logeado
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetTutors()
        {
            var user = await GetCurrentUserAsync();
            var tutoringStudent = await _tutoringStudentService.GetByUserId(user.Id);
            var data = await _tutorTutoringStudentService.GetByTutoringStudentId(tutoringStudent.StudentId);
            var result = data.Select(x => new
            {
                teacherId = x.Tutor.UserId,
                teacher = new
                {
                    career = new
                    {
                        name = x.Tutor.Career.Name
                    },
                    user = new
                    {
                        fullName = x.Tutor.User.FullName,
                        dni = x.Tutor.User.Dni,
                        userName = x.Tutor.User.UserName
                    }
                }
            });
            return Ok(result);
        }


        /// <summary>
        /// Obtiene el detalle de la información del tutor
        /// </summary>
        /// <param name="id">Identificador del tutor</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Detail(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest($"Id {id} inválido.");
            var tutor = await _tutorService.GetWithData(id);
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
                FacultyId = tutor.Career.FacultyId
            };
            return View(model);
        }
    }
}
