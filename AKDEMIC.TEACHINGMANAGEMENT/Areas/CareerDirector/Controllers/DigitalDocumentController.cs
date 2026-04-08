using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Models.DigitalDocumentViewModel;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS+ "," + 
        ConstantHelpers.ROLES.DEAN + "," + 
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + 
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," + 
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + 
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY)]
    [Area("CareerDirector")]
    [Route("coordinador-academico/documentos-digitales")]
    public class DigitalDocumentController : BaseController
    {
        private readonly ICloudStorageService _cloudStorageService;
        private readonly IDigitalDocumentService _digitalDocumentService;
        private readonly IDependencyService _dependencyService;

        public DigitalDocumentController(ICloudStorageService cloudStorageService, UserManager<ApplicationUser> userManager, IDigitalDocumentService digitalDocumentService, IDependencyService dependencyService) : base(userManager)
        {
            _cloudStorageService = cloudStorageService;
            _digitalDocumentService = digitalDocumentService;
            _dependencyService = dependencyService;
        }


        /// <summary>
        /// Vista principal de los documentos digitales
        /// </summary>
        /// <returns>Retorna la vista principal</returns>
        public IActionResult Index()
        {
            var model = new IndexViewModel();
            return View(model);
        }

        /// <summary>
        /// Obtiene el listado de los documentos digitales
        /// </summary>
        /// <returns>Retorna un Ok con los datos de los documentos digitales</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get()
            => Ok(await _digitalDocumentService.GetAllAsModelA());

        /// <summary>
        /// Obtiene los detalles de un documento digital
        /// </summary>
        /// <param name="dgid">Identificador del documento digital</param>
        /// <returns>Retorna un Ok con los datos del documento digital</returns>
        [HttpGet("get/{dgid}")]
        public async Task<IActionResult> GetDetail(Guid dgid)
        {
            var userId = _userManager.GetUserId(User);

            return Ok(await _digitalDocumentService.GetAsModelB(id: dgid, userToVerify: userId));
        }

        /// <summary>
        /// Agrega un documento digital
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del documento digital</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no insertar el documento digital.</returns>
        [HttpPost("add")]
        public async Task<IActionResult> AddEdit(IndexViewModel model)
        {
            var userId = _userManager.GetUserId(User);

            string extension = Path.GetExtension(model.File.FileName);

            if (model.File.Length <= ConstantHelpers.FILES.MAX_CONTENTLENGTH)
            {
                var file = _cloudStorageService.UploadFile(model.File.OpenReadStream(),
                                                                    ConstantHelpers.CONTAINER_NAMES.DIGITALDOCUMENTS,
                                                                    extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TEACHING_MANAGEMENT);

                var resolution = _cloudStorageService.UploadFile(model.Resolution.OpenReadStream(),
                                                                    ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS,
                                                                    extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TEACHING_MANAGEMENT);
                var obj = new DigitalDocument();

                if (model.Id.HasValue)
                {
                    obj = await _digitalDocumentService.GetAsync(model.Id.Value);

                }

                obj.CareerId = model.CareerId;
                obj.Title = model.Title;
                obj.Year = model.Year;
                obj.Type = model.Type;
                obj.Class = model.Class;
                obj.ResolutionNumber = model.NResolution;
                obj.UserId = userId;
                obj.FileUrl = await file;
                obj.ResolutionUrl = await resolution;
                obj.DependencyId = (await _dependencyService.GetAll()).FirstOrDefault().Id;

                if (!model.Id.HasValue)
                {
                    await _digitalDocumentService.InsertAsync(obj);
                }
                else
                {
                    await _digitalDocumentService.UpdateAsync(obj);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Elimina un documento digital
        /// </summary>
        /// <param name="dgid">Identificador del documento digitail</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar el documento digital.</returns>
        [HttpPost("delete/{dgid}")]
        public async Task<IActionResult> Delete(Guid dgid)
        {
            var result = await _digitalDocumentService.GetAsync(dgid);
            await _digitalDocumentService.DeleteAsync(result);

            return RedirectToAction(nameof(Index));
        }
    }
}
