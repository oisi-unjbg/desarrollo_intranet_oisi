using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admission.Controllers
{
    [Area("Admission")]
    [Route("admision/no-ordinaria")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    public class NonOrdinaryAdmissionController : BaseController
    {
        private readonly IApplicationTermService _applicationTermService;
        private readonly IPostulantService _postulantService;
        private readonly ICareerService _careerService;
        private readonly IAdmissionTypeService _admissionTypeService;
        public NonOrdinaryAdmissionController(
            IPostulantService postulantService,
            IApplicationTermService applicationTermService,
            ICareerService careerService,
            IAdmissionTypeService admissionTypeService,
            IDataTablesService dataTablesService
            )
            : base(dataTablesService)
        {
            _applicationTermService = applicationTermService;
            _postulantService = postulantService;
            _careerService = careerService;
            _admissionTypeService = admissionTypeService;
        }

        /// <summary>
        /// Obtiene la vista inicial de admisión no ordinaria
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la lista de los postulantes según los filtros
        /// </summary>
        /// <param name="applicationTermId">Identificador del perido de aplicación</param>
        /// <param name="careerId">Identificador de la Escuela profesional</param>
        /// <param name="typeId">Identificador del tipo de admisión</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("postulantes/get")]
        public async Task<IActionResult> GetPostulants(Guid applicationTermId, Guid careerId, Guid typeId, string search)
        {
            if (applicationTermId == Guid.Empty)
            {
                var applicationTerm = await _applicationTermService.GetActiveTerm();
                if (applicationTerm != null) applicationTermId = applicationTerm.Id;
            }

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _postulantService.GetNonOrdinaryAdmissionDatatable(sentParameters, applicationTermId, careerId, typeId, search);

            return Ok(result);
        }

        /// <summary>
        /// Cambia el estado del postulante
        /// </summary>
        /// <param name="id">Identificador del postulante</param>
        /// <param name="state">Indicador del estado</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("estado")]
        public async Task<IActionResult> ChangeAcceptedStatus(Guid id, bool state)
        {
            var postulant = await _postulantService.GetPostulantById(id);
            if (postulant.StudentId.HasValue)
            {
                return BadRequest("El estado del postulante no se puede cambiar");
            }
            if (postulant.Accepted == state) return Ok();

            postulant.AdmissionState = state ? CORE.Helpers.ConstantHelpers.Admission.Postulant.AdmissionState.ADMITTED 
                : CORE.Helpers.ConstantHelpers.Admission.Postulant.AdmissionState.NOT_ADMITTED;
            await _postulantService.UpdatePostulant(postulant);
            return Ok();
        }

        /// <summary>
        /// obtiene las escuelas Profesionales
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("carreras/get")]
        public async Task<IActionResult> GetCareers()
        {
            var result = await _careerService.GetAllAsSelect2ClientSide(includeTitle: true);

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene las modalidades de admisión
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("modalidades/get")]
        public async Task<IActionResult> GetAdmissionTypes()
        {
            var result = await _admissionTypeService.GetAdmissionTypesSelect2ClientSide(true);
            return Ok(new { items = result });
        }
    }
}
