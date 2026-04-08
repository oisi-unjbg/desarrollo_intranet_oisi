using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.CampusViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/campus")]
    public class CampusController : BaseController
    {
        private readonly ICampusService _campusService;
        private readonly IBuildingService _buildingService;
        private readonly ICampusCareerService _campusCareerService;

        public CampusController(IDataTablesService dataTablesService, ICampusService campusService, IBuildingService buildingService, ICampusCareerService campusCareerService) : base(dataTablesService)
        {
            _campusService = campusService;
            _buildingService = buildingService;
            _campusCareerService = campusCareerService;
        }
        /// <summary>
        /// Vista inicial de la gestión de sedes
        /// </summary>
        /// <returns>Index del controlador</returns>
        public ActionResult Index() => View();

        #region --- Campuses ---
        /// <summary>
        /// Obtiene la lista de sedes de la universidad
        /// </summary>
        /// <param name="search">Texto a filtrar en la lista</param>
        /// <returns>Lista de sedes</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetCampuses(string search) => Ok(await _campusService.GetDataDatatable(_dataTablesService.GetSentParameters(), search));

        /// <summary>
        /// Obtiene la información detallada de una sede
        /// </summary>
        /// <param name="id">Id del campus</param>
        /// <returns>Información de una sede</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> GetCampus(Guid id) => Ok(await _campusService.GetCampus(id));

        /// <summary>
        /// Vista de creación de una nueva sede
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Vista de creación</returns>
        [HttpGet("agregar")]
        public ActionResult CreateCampus(Guid id)
        {
            ViewBag.Id = id;
            return View();
        }

        /// <summary>
        /// Método de creación de la nueva sede con los parámetros enviados por el usuario
        /// </summary>
        /// <param name="model">Objeto con los datos de la nueva sede</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreateCampus(CampusViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (model.IsPrincipal)
                await _campusService.ClearPrincipal();
            await _campusService.Insert(new Campus
            {
                Name = model.Name,
                Code = model.Code,
                INEI = model.INEI,
                RENIEC = model.RENIEC,
                Address = model.Address,
                IsValid = model.IsValid,
                Capacity = model.Capacity,
                Comments = model.Comments,
                BuiltArea = model.BuiltArea,
                Telephone = model.Telephone,
                Reference = model.Reference,
                DistrictId = model.DistrictId,
                GroundArea = model.GroundArea,
                IsPrincipal = model.IsPrincipal,
                ServiceType = model.ServiceType,
                AuthorizationType = model.AuthorizationType,
                StartAuthorization = ConvertHelpers.DatepickerToDatetime(model.StartAuthorization),
                OtherServiceType = model.ServiceType == ConstantHelpers.CAMPUS.SERVICE_TYPE.OTHER ? model.OtherServiceType : null,
                EndAuthorization = !string.IsNullOrEmpty(model.EndAuthorization) ? ConvertHelpers.DatepickerToDatetime(model.EndAuthorization) : (DateTime?)null,
            });
            return Ok();
        }

        /// <summary>
        /// Vista de edición de una sede
        /// </summary>
        /// <param name="id">Id de la sede a editar</param>
        /// <returns>Vista de edición de una sede</returns>
        [HttpGet("editar/{id}")]
        public ActionResult EditCampus(Guid id)
        {
            ViewBag.Id = id;
            return View();
        }

        /// <summary>
        /// Método de actualización de los parámetros de la sede
        /// </summary>
        /// <param name="model">Objeto con los datos actualizados de la sede</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> EditCampus(CampusViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (model.IsPrincipal)
                await _campusService.ClearPrincipal();

            var campus = await _campusService.Get(model.Id.Value);
            campus.Name = model.Name;
            campus.Code = model.Code;
            campus.INEI = model.INEI;
            campus.RENIEC = model.RENIEC;
            campus.IsValid = model.IsValid;
            campus.Address = model.Address;
            campus.Capacity = model.Capacity;
            campus.Comments = model.Comments;
            campus.BuiltArea = model.BuiltArea;
            campus.Telephone = model.Telephone;
            campus.Reference = model.Reference;
            campus.DistrictId = model.DistrictId;
            campus.GroundArea = model.GroundArea;
            campus.IsPrincipal = model.IsPrincipal;
            campus.ServiceType = model.ServiceType;
            campus.AuthorizationType = model.AuthorizationType;
            campus.StartAuthorization = CORE.Helpers.ConvertHelpers.DatepickerToDatetime(model.StartAuthorization);
            campus.OtherServiceType = model.ServiceType == ConstantHelpers.CAMPUS.SERVICE_TYPE.OTHER ? model.OtherServiceType : null;
            campus.EndAuthorization = !string.IsNullOrEmpty(model.EndAuthorization) ? CORE.Helpers.ConvertHelpers.DatepickerToDatetime(model.EndAuthorization) : (DateTime?)null;
            await _campusService.Update(campus);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar una sede completamente
        /// </summary>
        /// <param name="id">Id de la sede a eliminar</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> DeleteCampus(Guid id)
        {
            await _campusService.DeleteById(id);

            if (await _campusService.AnyClassroom(id))
                return BadRequest("Se encontraron aulas asignadas al la sede");

            return Ok();
        }
        #endregion

        #region --- Buildings ---
        /// <summary>
        /// Obtiene la lista de pabellones asociados a una sede
        /// </summary>
        /// <param name="campus">Id de la sede</param>
        /// <returns>Lista de pabellones</returns>
        [HttpGet("pabellones/get")]
        public async Task<IActionResult> GetBuildings(Guid campus) => Ok(await _buildingService.GetDataByCampusDatatable(_dataTablesService.GetSentParameters(), null, campus));
        /// <summary>
        /// Método de creación de un nuevo pabellón
        /// </summary>
        /// <param name="model">Objeto con los valores del nuevo pabellón</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{id}/pabellones/crear/post")]
        public async Task<IActionResult> CreateBuilding([Bind(Prefix = "Add")] BuildingViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            await _buildingService.Insert(new Building
            {
                Name = model.Name,
                CampusId = model.CampusId
            });
            return Ok();
        }
        /// <summary>
        /// Método para actualizar los datos de un pabellón
        /// </summary>
        /// <param name="model">Objeto con los valores actualizados del pabellón</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{id}/pabellones/editar/post")]
        public async Task<IActionResult> EditBuilding([Bind(Prefix = "Edit")] BuildingViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            Building building = await _buildingService.Get(model.Id.Value);
            building.Name = model.Name;
            building.CampusId = model.CampusId;
            await _buildingService.Update(building);
            return Ok();
        }
        /// <summary>
        /// Método para eliminar un pabellón
        /// </summary>
        /// <param name="id">Id del pabellón a eliminar</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{id}/pabellones/eliminar/post")]
        public async Task<IActionResult> DeleteBuilding(Guid id)
        {
            await _buildingService.DeleteById(id);
            return Ok();
        }
        #endregion

        #region --- Careers ---
        /// <summary>
        /// Retorna la lista de escuelas relacionadas a la sede
        /// </summary>
        /// <param name="campus"></param>
        /// <returns>Lista de escuelas</returns>
        [HttpGet("carreras/get")]
        public async Task<IActionResult> GetCareers(Guid campus) => Ok(await _campusCareerService.GetDataByCampusDatatable(_dataTablesService.GetSentParameters(), null, campus));

        /// <summary>
        /// Asigna una nueva escuela a la sede indicada
        /// </summary>
        /// <param name="id">Id de la sede</param>
        /// <param name="CareerId">Id de la escuela</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{id}/carreras/crear/post")]
        public async Task<IActionResult> CreateCampusCareer(Guid id, Guid CareerId)
        {
            CampusCareer validateCampusCareer = await _campusCareerService.Get(id, CareerId);
            if (validateCampusCareer != null)
                return BadRequest("La escuela indicada ya esta asignada a la sede.");

            await _campusCareerService.Insert(new CampusCareer
            {
                CareerId = CareerId,
                CampusId = id
            });
            return Ok();
        }
        /// <summary>
        /// Elimina la relación de una escuela con la sede
        /// </summary>
        /// <param name="id">Id de la sede</param>
        /// <param name="CareerId">Id de la escuela</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{id}/carreras/eliminar/post")]
        public async Task<IActionResult> DeleteCampusCareer(Guid id, Guid CareerId)
        {
            await _campusCareerService.DeleteById(id, CareerId);
            return Ok();
        }
        #endregion
    }
}
