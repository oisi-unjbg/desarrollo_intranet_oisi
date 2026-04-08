
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.ViewModels.TermInformViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS)]
    [Area("Teacher")]
    [Route("docente/informes")]
    public class TermInformController : BaseController
    {
        private readonly IUserService _userService;
        private readonly ICloudStorageService _cloudStorageService;
        private readonly ITermInformService _termInformService;
        private readonly ITermService _termService;
        private readonly ITeacherTermInformService _teacherTermInformService;

        public TermInformController(
            IUserService userService,
            ICloudStorageService cloudStorageService,
            ITermInformService termInformService,
            ITermService termService,
            ITeacherTermInformService teacherTermInformService
            )
        {
            _userService = userService;
            _cloudStorageService = cloudStorageService;
            _termInformService = termInformService;
            _termService = termService;
            _teacherTermInformService = teacherTermInformService;
        }

        /// <summary>
        /// Vista principal de los informes del docente
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
            => View();

        /// <summary>
        /// Listado de los informes de medio ciclo
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get-medio-ciclo")]
        public async Task<IActionResult> GetTeacherTermInformBySection()
        {
            var user = await _userService.GetUserByClaim(User);
            var result = await _termInformService.GetTermInformTemplate(user.Id, ConstantHelpers.TERM_INFORM.TYPE.HALFTERM);
            return Ok(result);
        }

        /// <summary>
        /// Listado de los informes de fin de ciclo
        /// </summary>
        /// <returns>Retorna un OK</returns>
        [HttpGet("get-fin-ciclo")]
        public async Task<IActionResult> GetTeacherTermInformByTeacher()
        {
            var user = await _userService.GetUserByClaim(User);
            var result = await _termInformService.GetTermInformTemplate(user.Id, ConstantHelpers.TERM_INFORM.TYPE.ENDTERM);
            return Ok(result);
        }

        /// <summary>
        /// Método para subir un informe
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del informe</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("subir-archivo")]
        public async Task<IActionResult> UploadFile(UploadFileViewModel model)
        {
            if (model.File == null)
                return BadRequest("Es necesario ingresar un archivo.");

            var termInform = await _termInformService.GetAsync(model.TermInformId);
            var user = await _userService.GetUserByClaim(User);
            var entity = new TeacherTermInform();
            if (termInform.RequestType == ConstantHelpers.TERM_INFORM.REQUEST_TYPE.BYSECTION)
            {
                entity.TermInformId = termInform.Id;
                entity.SectionId = model.SectionId;
                entity.TeacherId = user.Id;
            }
            else
            {
                entity.TermInformId = termInform.Id;
                entity.TeacherId = user.Id;
            }

            var extension = Path.GetExtension(model.File.FileName);
            entity.Url = await _cloudStorageService.UploadFile(model.File.OpenReadStream(),
                ConstantHelpers.CONTAINER_NAMES.INFORMS, extension, ConstantHelpers.FileStorage.SystemFolder.TEACHING_MANAGEMENT);

            await _teacherTermInformService.InsertAsync(entity);
            return Ok();
        }

    }
}
