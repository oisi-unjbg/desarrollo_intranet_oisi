using AKDEMIC.ADMISSION.Areas.Admission.ViewModels.TieBreakViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Configurations;
using AKDEMIC.CORE.Structs;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admission.Controllers
{
    [Area("Admission")]
    [Route("admision/aprobacion-manual")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    public class TiebreakController : BaseController
    {
        private readonly IApplicationTermService _applicationTermService;
        private readonly ICareerService _careerService;
        private readonly IAdmissionTypeService _admissionTypeService;
        private readonly IPostulantService _postulantService;
        private readonly AkdemicContext _context;

        public TiebreakController(AkdemicContext context, IApplicationTermService applicationTermService, 
            ICareerService careerService, IAdmissionTypeService admissionTypeService, IPostulantService postulantService)
        {
            _context = context;
            _applicationTermService = applicationTermService;
            _careerService = careerService;
            _admissionTypeService = admissionTypeService;
        }

        /// <summary>
        /// Obtiene la vista de la aprobación manual
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Obtiene la lista de postulantes cuyo estado de admisión es aprobación manual
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo académico</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid applicationTermId)
        {
            var postulants = await _context.Postulants
                .Where(x => x.ApplicationTermId == applicationTermId
                && x.AdmissionState == ProjectConfiguration.Admission.Postulant.AdmissionState.MANUAL_APPROVAL)
                .Select(x => new
                {
                    applicationTermId = x.ApplicationTermId,
                    applicationTerm = x.ApplicationTerm.Name,
                    careerId = x.CareerId,
                    career = x.Career.Name,
                    admissionTypeId = x.AdmissionTypeId,
                    admissionType = x.AdmissionType.Name
                }).ToListAsync();

            var data = postulants
                .GroupBy(x => new { x.applicationTermId, x.careerId, x.admissionTypeId })
                .Select(x => new
                {
                    x.Key.applicationTermId,
                    x.Key.careerId,
                    x.Key.admissionTypeId,

                    x.FirstOrDefault().applicationTerm,
                    x.FirstOrDefault().career,
                    x.FirstOrDefault().admissionType,

                    postulants = x.Count()
                }).ToList();

            var result = new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = 0,
                RecordsFiltered = data.Count,
                RecordsTotal = data.Count
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene del detalle de la información para el tipo de admisión, escuela profesional y periodo de aplicación
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="admissionTypeId">Identificador del tipo de admisión</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("detalle/{applicationTermId}/{careerId}/{admissionTypeId}")]
        public async Task<IActionResult> Detail(Guid applicationTermId, Guid careerId, Guid admissionTypeId)
        {
            var applicationTerm = await _applicationTermService.GetWithTerm(applicationTermId);
            var admissionType = await _admissionTypeService.GetAdmissionTypeById(admissionTypeId);
            var career = await _careerService.Get(careerId);

            var model = new DetailViewModel
            {
                AdmissionType = admissionType.Name,
                AdmissionTypeId = admissionType.Id,
                ApplicationTerm = applicationTerm.Name,
                ApplicationTermId = applicationTerm.Id,
                Career = career.Name,
                CareerId = career.Id
            };

            return View(model);
        }


        /// <summary>
        /// Obtiene el detallela lista de postulantes cuyo estado de admisión es aprobación manual
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <param name="careerId">Identificador dela escuela profesional</param>
        /// <param name="admissionTypeId">Identificador del tipo de admisión</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("detalle/get")]
        public async Task<IActionResult> GetPostulants(Guid applicationTermId, Guid careerId, Guid admissionTypeId)
        {
            var result = await _context.Postulants
               .Where(x => x.ApplicationTermId == applicationTermId
               && x.CareerId == careerId && x.AdmissionTypeId == admissionTypeId
               && x.AdmissionState == ProjectConfiguration.Admission.Postulant.AdmissionState.MANUAL_APPROVAL)
               .Select(x => new
               {
                   code = x.Code,
                   name = x.FullName,
                   score = x.FinalScore,
                   id = x.Id,
                   careerId = x.CareerId,
                   career = x.Career.Name
               }).ToListAsync();

            return Ok(result);
        }

        /// <summary>
        /// Aprueba la postulacion del postulante
        /// </summary>
        /// <param name="postulantId">Identificador del postulante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("detalle/admitir")]
        public async Task<IActionResult> ApprovePostulant(Guid postulantId)
        {
            var postulant = await _context.Postulants.FindAsync(postulantId);
            var changePage = false;

            var vacants = await _context.Vacants
                .Where(x => x.CareerApplicationTerm.CareerId == postulant.CareerId
                && x.CareerApplicationTerm.ApplicationTermId == postulant.ApplicationTermId
                && x.AdmissionTypeId == postulant.AdmissionTypeId)
                .FirstOrDefaultAsync();

            var usedVacants = await _context.Postulants
                .Where(x => x.ApplicationTermId == postulant.ApplicationTermId 
                && x.CareerId == postulant.CareerId 
                && x.AdmissionTypeId == postulant.AdmissionTypeId
                && x.AdmissionState == ConstantHelpers.Admission.Postulant.AdmissionState.ADMITTED)
                .CountAsync();

            var availableVacants = vacants.Number - usedVacants;
            if (availableVacants <= 0) return BadRequest();

            postulant.AdmissionState = ConstantHelpers.Admission.Postulant.AdmissionState.ADMITTED;

            if (availableVacants == 1)
            {
                var postulants = await _context.Postulants
                .Where(x => x.ApplicationTermId == postulant.ApplicationTermId
                && x.CareerId == postulant.CareerId
                && x.AdmissionTypeId == postulant.AdmissionTypeId
                && x.AdmissionState == ConstantHelpers.Admission.Postulant.AdmissionState.MANUAL_APPROVAL
                && x.Id != postulant.Id)
                .ToListAsync();

                foreach (var item in postulants)
                {
                    item.AdmissionState = ConstantHelpers.Admission.Postulant.AdmissionState.NOT_ADMITTED;
                }

                changePage = true;
            }

            await _context.SaveChangesAsync();

            return Ok(changePage);
        }
    }
}
