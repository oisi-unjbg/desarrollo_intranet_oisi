using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.DigitalResourceViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.CORE.Extensions;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.DEAN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.TEACHERS + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR)]
    [Area("Admin")]
    [Route("admin/recursos-digitales")]
    public class DigitalResourceController : BaseController
    {
        private readonly IDigitalResourceService _digitalResourceService;
        private readonly ICloudStorageService _cloudStorageService;
        private readonly IUserService _userService;
        private readonly ICareerService _careerService;
        private readonly IDataTablesService _dataTablesService;

        public DigitalResourceController(
            IDigitalResourceService digitalResourceService,
            ICloudStorageService cloudStorageService,
            IUserService userService,
            ICareerService careerService,
            IDataTablesService dataTablesService
            )
        {
            _digitalResourceService = digitalResourceService;
            _cloudStorageService = cloudStorageService;
            _userService = userService;
            _careerService = careerService;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index()
            => View();

        /// <summary>
        /// Obtiene el listado de recursos digitales para ser usado en tablas
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un Ok con los datos de los recursos digitales</returns>
        [HttpGet("get-datatable")]
        public async Task<IActionResult> GetDatatable(string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _digitalResourceService.GetDigitalResourceDatatable(parameters, User, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle del recurso digital
        /// </summary>
        /// <param name="id">Identificador del recurso digital</param>
        /// <returns>Retorna un objeto con los datos del recurso digital</returns>
        [HttpGet("get/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var data = await _digitalResourceService.GetAsync(id);
            var careers = await _digitalResourceService.GetDigitalResourceCareers(id);

            var result = new
            {
                data.Id,
                careers = careers.Select(x => new
                {
                    id = x.CareerId,
                    text = x.Career.Name,
                }).ToList(),
                data.FileUrl,
                createdAt = data.CreatedAt.ToLocalDateTimeFormat(),
                data.Sorter,
                type = data.Tipo,
                data.Title
            };

            return Ok(result);
        }

        /// <summary>
        /// Agregar un recurso digital
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del nuevo recurso digital</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no agregar el recurso digital.</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> Add(DigitalResourceViewModel model)
        {
            var user = await _userService.GetUserByClaim(User);

            if (model.File == null)
                return BadRequest("Es necesario adjuntar un archivo.");

            if (model.filter_career == 2 && (model.CareerId == null || !model.CareerId.Any()))
                return BadRequest("Es necesario seleccionar una carrera.");

            string extension = Path.GetExtension(model.File.FileName);
            var fileUrl = await _cloudStorageService.UploadFile(model.File.OpenReadStream(),
                                                    ConstantHelpers.CONTAINER_NAMES.DIGITALRESOURCES,
                                                    extension,
                                                    CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TEACHING_MANAGEMENT);

            var entity = new DigitalResource
            {
                Title = model.Title,
                Tipo = extension,
                Sorter = model.Sorter,
                UserId = user.Id,
                FileUrl = fileUrl
            };

            if (model.filter_career == 2)
            {
                entity.DigitalResourceCareers = model.CareerId.Select(x => new DigitalResourceCareer
                {
                    CareerId = x
                }).ToList();
            }

            await _digitalResourceService.InsertAsync(entity);
            return Ok();
        }

        /// <summary>
        /// Edita un recurso digital
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del recurso digital</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no actualizar el recurso digital.</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(DigitalResourceViewModel model)
        {
            var entity = await _digitalResourceService.GetAsync(model.Id.Value);

            if (model.filter_career == 2 && (model.CareerId == null || !model.CareerId.Any()))
                return BadRequest("Es necesario seleccionar una carrera.");

            await _digitalResourceService.DeleteDigitalResourceCareer(model.Id.Value);

            entity.Title = model.Title;
            entity.Sorter = model.Sorter;

            if (model.File != null)
            {
                string extension = Path.GetExtension(model.File.FileName);
                var fileUrl = await _cloudStorageService.UploadFile(model.File.OpenReadStream(),
                                                        ConstantHelpers.CONTAINER_NAMES.DIGITALRESOURCES,
                                                        extension,
                                                        CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TEACHING_MANAGEMENT);

                await _cloudStorageService.TryDelete(entity.FileUrl, ConstantHelpers.CONTAINER_NAMES.DIGITALRESOURCES);
                entity.Tipo = extension;
                entity.FileUrl = fileUrl;
            }


            if (model.filter_career == 2)
            {
                entity.DigitalResourceCareers = model.CareerId.Select(x => new DigitalResourceCareer
                {
                    CareerId = x
                }).ToList();
            }

            await _digitalResourceService.UpdateAsync(entity);
            return Ok();
        }


        /// <summary>
        /// Eliminar un recurso digital
        /// </summary>
        /// <param name="id">Identificador del recurso digital</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar el recurso digital.</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _digitalResourceService.GetAsync(id);
            await _cloudStorageService.TryDelete(entity.FileUrl, ConstantHelpers.CONTAINER_NAMES.DIGITALRESOURCES);
            await _digitalResourceService.DeleteDigitalResourceCareer(entity.Id);
            await _digitalResourceService.DeleteAsync(entity);
            return Ok();
        }
    }
}
