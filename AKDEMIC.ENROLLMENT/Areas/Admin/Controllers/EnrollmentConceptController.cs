using System;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentConceptViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using System.Linq;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/conceptos-matricula")]
    public class EnrollmentConceptController : BaseController
    {
        private readonly ITermService _termService;
        private readonly IEnrollmentConceptService _enrollmentConceptService;
        private readonly IPaymentService _paymentService;
        private readonly IConfigurationService _configurationService;

        public EnrollmentConceptController(IDataTablesService dataTablesService,
            IEnrollmentConceptService enrollmentConceptService, ITermService termService, IPaymentService paymentService,
            IConfigurationService configurationService) : base(dataTablesService)
        {
            _enrollmentConceptService = enrollmentConceptService;
            _termService = termService;
            _paymentService = paymentService;
            _configurationService = configurationService;
        }

        public async Task<IActionResult> Index()
        {
            var term = await _termService.GetActiveTerm();
            var enrollmentPaymentMethod = byte.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));

            var model = new IndexViewModel
            {
                ActiveTermExist = term != null,
                ApplyConcepts = term != null ? term.ApplyAdditionalConcepts : false,
                Term = term?.Name ?? "",
                ShowGenerateButton = enrollmentPaymentMethod == 1
            };

            return View(model);
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(byte? type)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _enrollmentConceptService.GetDataDatatable(sentParameters, type);
            return Ok(result);
        }

        [HttpGet("matricula/get")]
        public async Task<IActionResult> GetEnrollmentConcepts()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _enrollmentConceptService.GetEnrolmentDataDatatable(sentParameters);
            return Ok(result);
        }

        [HttpPost("crear")]
        public async Task<IActionResult> Create(EnrollmentConceptViewModel model)
        {
            if (model.Type == ConstantHelpers.EnrollmentConcept.Type.ADMISSION_ADDITIONAL_CONCEPT || model.Type == ConstantHelpers.EnrollmentConcept.Type.REGULAR_ADDITIONAL_CONCEPT)
            {
                var exist = await _enrollmentConceptService.Any(model.Type, model.ConceptId, model.Condition);
                if (exist) return BadRequest("El concepto seleccionado ya fue asignado.");
            }
            else if (model.Type == ConstantHelpers.EnrollmentConcept.Type.ADMISSION_ADDITIONAL_CONCEPT_REPLACEMENT || model.Type == ConstantHelpers.EnrollmentConcept.Type.REGULAR_ADDITIONAL_CONCEPT_REPLACEMENT)
            {
                var exist = await _enrollmentConceptService.AnyConceptToReplace(model.Type, model.ConceptToReplaceId.Value, model.CareerId.Value);
                if (exist) return BadRequest("El concepto seleccionado ya fue asignado.");
            }
            else
            {
                var exist = await _enrollmentConceptService.AnyByCareerAndAdmissionType(model.Type, model.CareerId, model.AdmissionTypeId, model.Condition);
                if (exist) return BadRequest("El concepto seleccionado ya fue asignado.");
            }

            var concept = new EnrollmentConcept
            {
                ConceptId = model.ConceptId,
                Type = model.Type
            };

            if (model.AdmissionTypeId.HasValue && model.AdmissionTypeId != Guid.Empty)
                concept.AdmissionTypeId = model.AdmissionTypeId;

            if (model.CareerId.HasValue && model.CareerId != Guid.Empty)
                concept.CareerId = model.CareerId;

            if (model.Condition.HasValue && model.Condition != 0)
                concept.Condition = model.Condition;

            if (model.ConceptToReplaceId.HasValue && model.ConceptToReplaceId != Guid.Empty)
                concept.ConceptToReplaceId = model.ConceptToReplaceId;

            await _enrollmentConceptService.Insert(concept);

            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _enrollmentConceptService.DeleteById(id);
            return Ok();
        }

        [HttpPost("aplicar-conceptos")]
        public async Task<IActionResult> ApplyConcepts(bool apply)
        {
            var term = await _termService.GetActiveTerm();

            if (term != null)
            {
                term.ApplyAdditionalConcepts = apply;
                await _termService.Update(term);
            }

            return Ok();
        }

        [HttpPost("generar-pagos")]
        public async Task<IActionResult> GenerateEnrollmentPayments()
        {
            await _paymentService.GenerateStudentEnrollmentPayments();
            return Ok();
        }


        [HttpGet("conceptos-tipo/get")]
        public async Task<IActionResult> GetTypeConcepts(byte type)
        {
            byte searchType;
            switch (type)
            {
                case ConstantHelpers.EnrollmentConcept.Type.REGULAR_ADDITIONAL_CONCEPT_REPLACEMENT:
                    searchType = ConstantHelpers.EnrollmentConcept.Type.REGULAR_ADDITIONAL_CONCEPT; break;
                case ConstantHelpers.EnrollmentConcept.Type.ADMISSION_ADDITIONAL_CONCEPT_REPLACEMENT:
                    searchType = ConstantHelpers.EnrollmentConcept.Type.ADMISSION_ADDITIONAL_CONCEPT; break;
                default:
                    searchType = ConstantHelpers.EnrollmentConcept.Type.REGULAR_ADDITIONAL_CONCEPT; break;
            }

            var concepts = await _enrollmentConceptService.GetByTypeIncludeConcept(searchType);

            var result = concepts
                .Select(x => new
                {
                    id = x.ConceptId,
                    text = $"{x.Concept.Code}-{x.Concept.Description}"
                })
                .OrderBy(x => x.text)
                .ToList();

            return Ok(new { items = result });
        }
    }
}
