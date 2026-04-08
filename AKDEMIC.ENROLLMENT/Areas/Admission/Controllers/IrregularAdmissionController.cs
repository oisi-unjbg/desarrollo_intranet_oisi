using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Admission.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Admission")]
    [Route("admision/no-regular")]
    public class IrregularAdmissionController : BaseController
    {
        private readonly IPostulantService _postulantService;
        private readonly ICareerService _careerService;
        private readonly IAdmissionTypeService _admissionTypeService;
        public IrregularAdmissionController(
            IPostulantService postulantService,
            ICareerService careerService,
            IAdmissionTypeService admissionTypeService,
            IApplicationTermService applicationTermService) : base(applicationTermService)
        {
            _postulantService = postulantService;
            _careerService = careerService;
            _admissionTypeService = admissionTypeService;
        }
        /// <summary>
        /// Vista inicial de la gestión de postulantes irregulares
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de postulantes irregulares según los filtros del usuario
        /// </summary>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="typeId">Tipo de admisión</param>
        /// <returns>Ojbeto con la lista de postulantes</returns>
        [Route("postulantes/get/{careerId}/{typeId}")]
        public async Task<IActionResult> GetPostulants(Guid careerId, Guid typeId)
        {
            var currentApplicationTermId = await GetActiveApplicationTermId();

            if (!currentApplicationTermId.HasValue)
            {
                return Ok();
            }

            var result = await _postulantService.GetIrregularAdmissionDatatableClientSide(currentApplicationTermId.Value, careerId, typeId);
            return Ok(result);
        }
        /// <summary>
        /// Método para actualizar el estado de admisión del postulante. Puede cambiarse a admitido o rechazado
        /// </summary>
        /// <param name="id">Id del postulante</param>
        /// <param name="state">Estado de admitido o rechazado</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("estado")]
        public async Task<IActionResult> ChangeAcceptedStatus(Guid id, bool state)
        {
            var postulant = await _postulantService.GetPostulantById(id);

            if (postulant.Accepted == state) return Ok();

            postulant.AdmissionState = (byte)(state ? 1 : 2);
            await _postulantService.UpdatePostulant(postulant);

            return Ok();
        }
        /// <summary>
        /// Retorna la lista de escuelas profesionales en formato para elementos Select2
        /// </summary>
        /// <returns>Objeto con la lista de escuelas</returns>
        [Route("carreras/get")]
        public async Task<IActionResult> GetCareers()
        {
            var result = (await _careerService.GetAll())
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).OrderBy(x => x.text).ToList();

            result.Insert(0, new { id = new Guid(), text = "Todas" });

            return Ok(new { items = result });
        }
        /// <summary>
        /// Retorna la lista de modalidades de admisión
        /// </summary>
        /// <returns>Objeto con lista de modalidades</returns>
        [Route("modalidades/get")]
        public async Task<IActionResult> GetAdmissionTypes()
        {
            var result = await _admissionTypeService.GetAmissionTypeIrregular();

            return Ok(new { items = result });
        }
    }
}
