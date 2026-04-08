using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.ViewModels.DigitalResourceViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS)]
    [Area("Teacher")]
    [Route("teacher/recursos-digitales")]
    public class DigitalResourceController : BaseController
    {
        private readonly IDigitalResourceService _digitalResourceService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IUserService _userService;

        public DigitalResourceController(
            IDigitalResourceService digitalResourceService,
            IDataTablesService dataTablesService,
            IUserService userService
            ) 
        {
            _digitalResourceService = digitalResourceService;
            _dataTablesService = dataTablesService;
            _userService = userService;
        }

        /// <summary>
        /// Vista principal de los recursos digitales
        /// </summary>
        /// <returns>Retorna la vista principal</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene el listado de recursos digitales en base al usuario logueado
        /// </summary>
        /// <param name="search">Texto de búsqueda</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var user = await _userService.GetUserByClaim(User);
            var result = await _digitalResourceService.GetDigitalResourceToTeacherDatatable(parameters,user.Id,search);
            return Ok(result);
        }
    }
}
