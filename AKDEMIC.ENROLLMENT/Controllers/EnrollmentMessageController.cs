using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENROLLMENT.ViewModels.EnrollmentMessageViewModels;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Controllers
{
    [Route("matricula/soporte")]
    public class EnrollmentMessageController : BaseController
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEnrollmentMessageService _enrollmentMessageService;
        public EnrollmentMessageController(UserManager<ApplicationUser> userManager, 
            SignInManager<ApplicationUser> signInManager, IEnrollmentMessageService enrollmentMessageService) : base(userManager)
        {
            _signInManager = signInManager;
            _enrollmentMessageService = enrollmentMessageService;
        }
        /// <summary>
        /// Método usado para el envío de un nuevo mensaje de consulta por parte de los estudiantes
        /// </summary>
        /// <param name="model">Modelo con los datos del mensaje</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("enviar")]
        public async Task<IActionResult> SendMesage(SendMessageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Revise la información ingresada");
            }

            var message = new EnrollmentMessage
            {
                Name = model.Name,
                PhoneNumber = model.PhoneNumber,
                Email = model.Email,
                Message = model.Message
            };

            if (_signInManager.IsSignedIn(User) || User?.Identity.IsAuthenticated == true)
            {
                message.UserId = _userManager.GetUserId(User);
            }

            await _enrollmentMessageService.Insert(message);
            return Ok();
        }
    }
}
