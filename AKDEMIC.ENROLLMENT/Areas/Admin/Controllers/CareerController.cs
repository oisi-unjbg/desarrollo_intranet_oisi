using System;
using System.Threading.Tasks;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.CareerViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Helpers;
using Microsoft.Extensions.Options;
using AKDEMIC.CORE.Options;
using System.IO;
using System.Linq;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD)]
    [Area("Admin")]
    [Route("admin/carreras")]
    public class CareerController : BaseController
    {
        private readonly ICareerService _careerService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        public CareerController(IDataTablesService dataTablesService, ICareerService careerService, IOptions<CloudStorageCredentials> storageCredentials) : base(dataTablesService)
        {
            _careerService = careerService;
            _storageCredentials = storageCredentials;
        }

        /// <summary>
        /// Retorna la vista inicial de escuelas profesionales
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Retorna la lista completa de escuelas profesionales existentes filtradas
        /// </summary>
        /// <param name="status">Estado de la escuela</param>
        /// <returns>Lista de escuelas</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _careerService.GetDataDatatable(sentParameters, search);
            return Ok(result);
        }

        /// <summary>
        /// Método para crear una nueva escuela profesional según los parámetros
        /// </summary>
        /// <param name="model">Objeto con los datos de la escuela</param>
        /// <returns>Información de la nueva escuela</returns>
        [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
        [HttpPost("crear/post")]
        public async Task<IActionResult> Create(CareerViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();

            var lastCareer = (await _careerService.GetAll())
              .OrderByDescending(x => x.Code.Length)
              .ThenByDescending(x => x.Code)
              .FirstOrDefault();

            var lastCode = 0;
            if (lastCareer != null)
                if (int.TryParse(lastCareer.Code, out int result))
                    lastCode = result;

            var career = new Career
            {
                Code = (lastCode + 1).ToString().PadLeft(2, '0'),
                Name = model.Name,
                FacultyId = model.FacultyId,
                RectoralResolutionNumber = model.RectoralResolution,
                DecanalResolutionNumber = model.DecanalResolution
            };

            if (model.DecanalResolutionFile != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadFile(model.DecanalResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, Path.GetExtension(model.DecanalResolutionFile.FileName));

                career.DecanalResolutionFile = fileUrl;
            }

            if (model.RectoralResolutionFile != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadFile(model.RectoralResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, Path.GetExtension(model.RectoralResolutionFile.FileName));

                career.RectoralResolutionFile = fileUrl;
            }

            await _careerService.Insert(career);
            return Ok(career);
        }

        /// <summary>
        /// Método para actualizar una escuela profesional
        /// </summary>
        /// <param name="model">Objeto con los datos de la escuela</param>
        /// <returns>Información de la escuela editada</returns>
        [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
        [HttpPost("editar/post")]
        public async Task<IActionResult> Update(CareerViewModel model)
        {
            var career = await _careerService.Get(model.Id);

            if (string.IsNullOrEmpty(model.Code))
                return BadRequest("Debe especificar un código de Escuela Profesional");

            var codeTrimmed = model.Code.Trim();

            var alreadyExist = await _careerService.AnyByCode(codeTrimmed, model.Id);
            if (alreadyExist)
                return BadRequest($"El código {codeTrimmed}, ya se encuentrá especificado");

            career.Code = codeTrimmed;
            career.Name = model.Name;
            career.FacultyId = model.FacultyId;
            career.RectoralResolutionNumber = model.RectoralResolution;
            career.DecanalResolutionNumber = model.DecanalResolution;

            if (model.DecanalResolutionFile != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadFile(model.DecanalResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, Path.GetExtension(model.DecanalResolutionFile.FileName));

                career.DecanalResolutionFile = fileUrl;
            }

            if (model.RectoralResolutionFile != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadFile(model.RectoralResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, Path.GetExtension(model.RectoralResolutionFile.FileName));

                career.RectoralResolutionFile = fileUrl;
            }

            await _careerService.Update(career);

            return Ok(career);
        }

        /// <summary>
        /// Método para editar la información adicional de la escuela
        /// </summary>
        /// <param name="model">Objeto con los datos de la escuela</param>
        /// <returns>Información de la escuela editada</returns>
        [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
        [HttpPost("info/post")]
        public async Task<IActionResult> Info(CareerViewModel model)
        {
            var career = await _careerService.Get(model.Id);

            career.GraduateProfile = model.GraduateProfile;
            career.GeneralInformation = model.GeneralInformation;
            career.Comments = model.Comments;

            await _careerService.Update(career);

            return Ok(career);
        }

        /// <summary>
        /// Método para activar/desactivar una escuela
        /// </summary>
        /// <param name="model">Objeto con los datos de la escuela</param>
        /// <returns>Código de estado HTTP</returns>
        [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _careerService.DeleteById(id);
            return Ok();
        }
    }
}
