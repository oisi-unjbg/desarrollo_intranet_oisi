using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Controllers.Api
{
    [Route("api/oficinas-de-apoyo")]
    [Authorize]
    public class SupportOfficeController : Controller
    {
        private readonly ISupportOfficeService _supportOfficeService;
        private readonly ISupportOfficeUserService _supportOfficeUserService;
        private readonly IUserService _userService;
        protected readonly UserManager<ApplicationUser> _userManager;

        public SupportOfficeController(ISupportOfficeService supportOfficeService,
            IUserService userService,
            UserManager<ApplicationUser> userManager,
            ISupportOfficeUserService supportOfficeUserService)
        {
            _supportOfficeService = supportOfficeService;
            _userService = userService;
            _userManager = userManager;
            _supportOfficeUserService = supportOfficeUserService;
        }

        /// <summary>
        /// Obtiene la lista de las oficinas de soporte
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll()
        {
            var user = await _userManager.GetUserAsync(User);
            var supportOffice = await _supportOfficeUserService.GetSupportOfficeByUser(user.Id);
            Guid? supportOfficeId = null;
            if (supportOffice != null)
                supportOfficeId = supportOffice.Id;
            var data = await _supportOfficeService.GetSelect2WithOut(supportOfficeId);

            return Ok(new { items = data });
        }
    }
}
