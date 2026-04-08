using AKDEMIC.ADMISSION.Areas.Admin.ViewModels.VacantViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Admin")]
    [Route("admin/vacantes")]
    public class VacantController : BaseController
    {
        private readonly IApplicationTermService _applicationTermService;
        private readonly ITermService _termService;
        private readonly ICareerTermService _careerTermService;
        private readonly ICareerService _careerService;
        private readonly IVacantService _vacantService;
        private readonly IAdmissionTypeService _admissionTypeService;
        private readonly IApplicationTermAdmissionTypeService _applicationTermAdmissionTypeService;

        public VacantController(
            UserManager<ApplicationUser> userManager,
            IApplicationTermService applicationTermService,
            ITermService termService,
            ICareerTermService careerTermService,
            ICareerService careerService,
            IVacantService vacantService,
            IAdmissionTypeService admissionTypeService,
            IApplicationTermAdmissionTypeService applicationTermAdmissionTypeService
            )
            : base(userManager)
        {
            _applicationTermService = applicationTermService;
            _termService = termService;
            _careerTermService = careerTermService;
            _careerService = careerService;
            _vacantService = vacantService;
            _admissionTypeService = admissionTypeService;
            _applicationTermAdmissionTypeService = applicationTermAdmissionTypeService;
        }

        /// <summary>
        /// Obtiene la vista inicial de las vacantes de admisión
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            var applicationTermId = await _applicationTermService.GetActiveTerm();

            if (applicationTermId == null)
            {
                return View("_ErrorMessage", "No presenta un periodo de admisión activo");
            }

            var model = new IndexViewModel
            {
                ApplicationTermId = applicationTermId.Id
            };
            return View(model);
        }

        /// <summary>
        /// Obtiene las escuelas profesionales por periodo de aplicación
        /// </summary>
        /// <param name="id">Identificador del periodo de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("carreras/get")]
        public async Task<IActionResult> GetCareersByTerm(Guid id, Guid campus)
        {
            var careers = await _careerTermService.GetCareersByTermInclude(id, campus);
            var result = careers
                .Select(x => new
                {
                    id = x.Id,
                    code = x.Career.Code,
                    career = x.Career.Name,
                    total = x.VacantsTotal,
                    editable = x.ApplicationTerm.Status != ConstantHelpers.TERM_STATES.FINISHED
                }).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Elimina la escuela profesional por  periodo de aplicación
        /// </summary>
        /// <param name="id">Identificador del  periodo de aplicación- escuela profesional</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("{id}/eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _careerTermService.DeleteCareerTermById(id);
            return Ok();
        }

        /// <summary>
        /// Obtiene las escuelas profesionales por  periodo de aplicación
        /// </summary>
        /// <param name="id">Identificador del  periodo de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/carreras-restantes/get")]
        public async Task<IActionResult> GetCareersToAdd(Guid id, Guid campusId)
        {
            if (id == Guid.Empty) id = await _termService.GetIdFirst();
            var careers = await _careerTermService.GetCareersToAdd(id, campusId);
            return Ok(careers);
        }

        /// <summary>
        /// Agrega una escuela a un periodo de aplicación
        /// </summary>
        /// <param name="model">Lista de escuelas por periodo de aplicación</param>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("agregar-carreras")]
        public async Task<IActionResult> AddCareer(List<CareersByTermViewModel> model, Guid applicationTermId, Guid? campusId)
        {
            foreach (var item in model)
            {
                var careerTerm = new CareerApplicationTerm
                {
                    ApplicationTermId = applicationTermId,
                    CareerId = item.Id,
                    CampusId = campusId.HasValue && campusId != Guid.Empty ? campusId : null
                };
                await _careerTermService.InsertCareerTerm(careerTerm);
            }
            return Ok();
        }

        /// <summary>
        /// Obtiene la vista para agregar vacantes a un escuela profesional por periodo de aplicación
        /// </summary>
        /// <param name="id">Identificador de escuela profesional por periodo de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("agregar-vacantes/{id}")]
        public async Task<IActionResult> Add(Guid id)
        {
            var careerTerm = await _careerTermService.GetCareerTermById(id);

            var model = new AddVacantViewModel
            {
                CareerApplicationTermId = id,
                CareerId = careerTerm.CareerId,
                ApplicationTerm = careerTerm.ApplicationTerm.Name,
                Career = careerTerm.Career.Name,
                Campus = careerTerm.CampusId.HasValue ? careerTerm.Campus.Name : "--"
            };

            return View(model);
        }

        [HttpGet("agregar-vacantes/{id}/get")]
        public async Task<IActionResult> GetAdmissionTypeVacants(Guid id, Guid? academicProgramId)
        {
            var careerTerm = await _careerTermService.GetCareerTermById(id);
            var careerVacants = await _vacantService.GetAllVacantsWithData(id, academicProgramId);

            var admissionTypes = (await _applicationTermAdmissionTypeService.GetAllByApplicationTermId(careerTerm.ApplicationTermId))
                .Select(x => new AdmissionViewModel
                {
                    Id = careerVacants.Any(y => y.AdmissionTypeId == x.AdmissionTypeId) ? careerVacants.FirstOrDefault(y => y.AdmissionTypeId == x.AdmissionTypeId).Id : Guid.Empty,
                    AdmissionTypeId = x.AdmissionTypeId,
                    Name = x.AdmissionType.Name,
                    Number = careerVacants.Any(y => y.AdmissionTypeId == x.AdmissionTypeId) ? careerVacants.FirstOrDefault(y => y.AdmissionTypeId == x.AdmissionTypeId).Number : 0
                }).OrderBy(x => x.Name).ToList();

            return Ok(admissionTypes);
        }

        /// <summary>
        /// Agrega una vacante
        /// </summary>
        /// <param name="model">Lista de modelo de admisión</param>
        /// <param name="careerTermId">Identificador de escuela por periodo de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("registrar-vacantes")]
        public async Task<IActionResult> AddVacant(List<AdmissionViewModel> model, Guid careerTermId, Guid? academicProgramId)
        {
            if (model.Any(x => x.Number < 0))
                return BadRequest("No puede registrar campos menores a cero.");

            var allVacants = await _vacantService.GetVacantByIdList(careerTermId);
            var vacantsToDelete = new List<Vacant>();
            if (academicProgramId.HasValue && academicProgramId != Guid.Empty)
            {
                vacantsToDelete = allVacants.Where(x => !x.AcademicProgramId.HasValue || x.AcademicProgramId == academicProgramId).ToList();
                await _vacantService.DeleteRange(vacantsToDelete);
            }
            else
            {
                vacantsToDelete = allVacants.ToList();
                await _vacantService.DeleteRange(vacantsToDelete);
            }

            var total = 0;

            var vacants = new List<Vacant>();

            foreach (var item in model)
            {
                total += item.Number;

                //if (item.Id == Guid.Empty)
                //{
                if (item.Number == 0) continue;

                var vacant = new Vacant
                {
                    CareerApplicationTermId = careerTermId,
                    AdmissionTypeId = item.AdmissionTypeId,
                    Number = item.Number,
                    AcademicProgramId = academicProgramId.HasValue && academicProgramId != Guid.Empty ? academicProgramId : null
                };

                vacants.Add(vacant);

                //}
                //else
                //{
                //    var vacant = await _vacantService.GetVacantById(item.Id);
                //    vacant.Number = item.Number;
                //}
            }
            await _vacantService.InsertRange(vacants);

            var careerTerm = await _careerTermService.GetCareerTermById(careerTermId);
            careerTerm.VacantsTotal = total + allVacants.Where(x => !vacantsToDelete.Any(y => y.Id == x.Id)).Sum(x => x.Number);
            await _careerTermService.UpdateCareerTerm(careerTerm);

            return Ok();
        }

        /// <summary>
        /// Obtiene las lista de vacantes por periodo de aplicación
        /// </summary>
        /// <param name="id">Identificador del periodo de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("getvacants")]
        public async Task<IActionResult> GetVacants(Guid id)
        {
            var result = (await _vacantService.GetVacantByIdList(id))
                .Select(x => new AdmissionViewModel
                {
                    Id = x.Id,
                    AdmissionTypeId = x.AdmissionTypeId,
                    Number = x.Number
                }).ToList();
            return Ok(result);
        }
    }
}
