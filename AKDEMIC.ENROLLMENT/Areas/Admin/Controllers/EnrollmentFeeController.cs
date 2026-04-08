// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentFeeViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/cuotas-matricula")]
    public class EnrollmentFeeController : BaseController
    {
        private readonly IEnrollmentFeeService _enrollmentFeeService;
        private readonly IEnrollmentFeeDetailService _enrollmentFeeDetailService;
        private readonly IEnrollmentFeeTermService _enrollmentFeeTermService;
        private readonly ITermService _termService;
        private readonly IEnrollmentFeeDetailTemplateService _enrollmentFeeDetailTemplateService;

        public EnrollmentFeeController(UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IConfigurationService configurationService,
            IEnrollmentFeeService enrollmentFeeService,
            IEnrollmentFeeDetailService enrollmentFeeDetailService,
            ITermService termService,
            IEnrollmentFeeTermService enrollmentFeeTermService,
            IEnrollmentFeeDetailTemplateService enrollmentFeeDetailTemplateService) : base(userManager, dataTablesService, configurationService)
        {
            _enrollmentFeeService = enrollmentFeeService;
            _enrollmentFeeDetailService = enrollmentFeeDetailService;
            _termService = termService;
            _enrollmentFeeTermService = enrollmentFeeTermService;
            _enrollmentFeeDetailTemplateService = enrollmentFeeDetailTemplateService;
        }

        public async Task<IActionResult> Index()
        {
            var enableEnrollmentFees = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.ENABLE_ENROLLMENT_FEES));
            ViewData["enableFee"] = enableEnrollmentFees;

            var enableEnrollmentFeesBatchGeneration = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.ENABLE_ENROLLMENT_FEES));
            ViewData["enableBatch"] = enableEnrollmentFeesBatchGeneration;

            return View();
        }

        [HttpPost("habilitar")]
        public async Task<IActionResult> EnableFee(bool enable)
        {
            await _configurationService.UpdateConfigurationValue(ConstantHelpers.Configuration.Enrollment.ENABLE_ENROLLMENT_FEES, enable.ToString());
            return Ok();
        }

        [HttpPost("habilitar-bloque")]
        public async Task<IActionResult> EnableFeesBatchGeneration(bool enable)
        {
            await _configurationService.UpdateConfigurationValue(ConstantHelpers.Configuration.Enrollment.ENABLE_ENROLLMENT_FEES_BATCH_GENERATION, enable.ToString());
            return Ok();
        }

        #region EnrollmentFeeTerm

        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid campusId, Guid? careerId, Guid termId, string search)
        {
            if (termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null)
                    return BadRequest("No existe periodo activo");

                termId = term.Id;
            }

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _enrollmentFeeTermService.GetDataDatatable(sentParameters, termId, campusId, careerId, search);
            return Ok(result);
        }

        [HttpPost("crear")]
        public async Task<IActionResult> Insert(EnrollmentFeeTermViewModel model)
        {
            var enrollmentFeeTerm = await _enrollmentFeeTermService.GetByScaleAndTerm(model.StudentScaleId, model.TermId, model.CampusId, model.CareerId);
            if (enrollmentFeeTerm != null)
                return BadRequest("Ya existe una gestión de cuotas para la escala en ese periodo");

            enrollmentFeeTerm = new EnrollmentFeeTerm
            {
                StudentScaleId = model.StudentScaleId,
                TermId = model.TermId,
                CampusId = model.CampusId,
                CareerId = model.CareerId,
                ConceptId = model.ConceptId,
                Total = model.Total,
                CreditCost = model.CreditCost,
                CreditCostConceptId = model.CreditCostConceptId
            };

            await _enrollmentFeeTermService.Insert(enrollmentFeeTerm);
            return Ok();
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(EnrollmentFeeTermViewModel model)
        {
            var anyEnrollmentFeeTerm = await _enrollmentFeeTermService.GetByScaleAndTerm(model.StudentScaleId, model.TermId, model.CampusId, model.CareerId);
            if (anyEnrollmentFeeTerm != null && anyEnrollmentFeeTerm.Id != model.Id)
                return BadRequest("Ya existe una gestión de cuotas para la modalidad");

            var enrollmentFeeTerm = await _enrollmentFeeTermService.Get(model.Id);

            enrollmentFeeTerm.StudentScaleId = model.StudentScaleId;
            enrollmentFeeTerm.CampusId = model.CampusId;
            enrollmentFeeTerm.CareerId = model.CareerId;
            enrollmentFeeTerm.ConceptId = model.ConceptId;

            //var currentFees = await _enrollmentFeeDetailService.GetAllByEnrollmentFeeId(model.Id);
            //if (currentFees.Sum(x => x.Amount) > model.Total)
            //    return BadRequest("El monto total no puede ser menor a la suma de las deudas");

            enrollmentFeeTerm.Total = model.Total;
            enrollmentFeeTerm.CreditCost = model.CreditCost;
            enrollmentFeeTerm.CreditCostConceptId = model.CreditCostConceptId;

            await _enrollmentFeeTermService.Update(enrollmentFeeTerm);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var fees = await _enrollmentFeeDetailService.GetAllByEnrollmentFeeTermId(id);
            if (fees.Any(x => x.WasGenerated))
                return BadRequest("La gestión posee cuotas generadas");

            await _enrollmentFeeTermService.DeleteWithAllFees(id);
            return Ok();
        }

        [HttpPost("importar")]
        public async Task<IActionResult> Import(Guid prevTermId, Guid newTermId)
        {
            if (prevTermId == newTermId)
                return BadRequest("No puede importar la información del mismo periodo");

            var enrollmentFeeTerms = await _enrollmentFeeTermService.GetAll();

            var prevEnrollmentFeeTerms = enrollmentFeeTerms.Where(x => x.TermId == prevTermId).ToList();
            if (!prevEnrollmentFeeTerms.Any())
                return BadRequest("No existen gestiones de cuotas en el periodo indicado");

            var newEnrollmentFeeTerms = enrollmentFeeTerms.Where(x => x.TermId == newTermId).ToList();
            if (newEnrollmentFeeTerms.Any())
            {
                foreach (var item in newEnrollmentFeeTerms)
                {
                    await _enrollmentFeeTermService.DeleteWithAllFees(item.Id);
                }
            }

            var newFeeTerms = new List<EnrollmentFeeTerm>();
            foreach (var item in prevEnrollmentFeeTerms)
            {
                newFeeTerms.Add(new EnrollmentFeeTerm
                {
                    StudentScaleId = item.StudentScaleId,
                    TermId = newTermId,
                    CampusId = item.CampusId,
                    CareerId = item.CareerId,
                    ConceptId = item.ConceptId,
                    Total = item.Total,
                    CreditCost = item.CreditCost,
                    CreditCostConceptId = item.CreditCostConceptId
                });
            }
            await _enrollmentFeeTermService.InsertRange(newFeeTerms);

            return Ok();
        }

        [HttpGet("get-periodos-pension")]
        public async Task<IActionResult> GetTermsWithEnrollmentFeeTerm()
        {
            var terms = await _enrollmentFeeTermService.GetTermsWithEnrollmentFeesSelect();
            return Ok(new { items = terms });
        }
        #endregion

        #region EnrollmentFee

        [HttpGet("get-pension-info")]
        public async Task<IActionResult> GetEnrollmentFeeInfo(Guid enrollmentFeeTermId, int feeCount)
        {
            var enrollmentFee = await _enrollmentFeeService.GetByFilter(enrollmentFeeTermId, feeCount);
            if (enrollmentFee == null)
                return Ok(null);

            var term = await _termService.GetActiveTerm();
            var feeDetails = await _enrollmentFeeDetailService.GetAllByEnrollmentFeeAndTerm(enrollmentFee.Id, term.Id);
            if (!feeDetails.Any())
                return Ok(null);

            var result = new
            {
                id = enrollmentFee.Id,
                total = enrollmentFee.Total,
                details = feeDetails
                .Select(x => new
                {
                    id = x.Id,
                    amount = x.Amount,
                    issueDate = x.IssueDate.ToLocalDateFormat(),
                    dueDate = x.DueDate.ToLocalDateFormat(),
                    number = x.FeeNumber
                })
                .ToList()
            };

            return Ok(result);
        }

        [HttpPost("crear-pension-cuotas")]
        public async Task<IActionResult> CreateEnrollmentFee(Guid enrollmentFeeTermId, int feeCount)
        {
            var enrollmentFeeTerm = await _enrollmentFeeTermService.Get(enrollmentFeeTermId);
            if (enrollmentFeeTerm == null)
                return BadRequest("No existe la gestión de pensiones en el periodo");

            if (feeCount <= 0)
                return BadRequest("El número de cuotas debe ser mayor o igual a uno");

            var term = await _termService.GetActiveTerm();

            var enrollmentFee = await _enrollmentFeeService.GetByFilter(enrollmentFeeTermId, feeCount);
            if (enrollmentFee == null)
            {
                enrollmentFee = new EnrollmentFee
                {
                    EnrollmentFeeTermId = enrollmentFeeTermId,
                    Count = feeCount,
                    Total = enrollmentFeeTerm.Total,
                };

                await _enrollmentFeeService.Insert(enrollmentFee);
            }
            else
            {
                var feeDetails = await _enrollmentFeeDetailService.GetAllByEnrollmentFeeAndTerm(enrollmentFee.Id, term.Id);
                if (feeDetails.Any())
                    return BadRequest("Ya existe la pension para el nro. de cuotas indicadas");
            }

            var details = new List<EnrollmentFeeDetail>();
            var templateDetails = await _enrollmentFeeDetailTemplateService.GetByFeeCount(feeCount);

            for (var i = 1; i <= feeCount; i++)
            {
                var template = templateDetails.FirstOrDefault(x => x.FeeNumber == i);

                var detail = new EnrollmentFeeDetail
                {
                    Amount = enrollmentFee.Total / (feeCount * 1.0M),
                    DueDate = template != null ? template.DueDate : DateTime.UtcNow,
                    IssueDate = template != null ? template.IssueDate : DateTime.UtcNow,
                    EnrollmentFee = enrollmentFee,
                    FeeNumber = i,
                    TermId = term.Id
                };
                details.Add(detail);
            }

            await _enrollmentFeeDetailService.InsertRange(details);
            return Ok();
        }

        [HttpPost("actualizar-pension-cuotas")]
        public async Task<IActionResult> UpdateEnrollmentFee(EnrollmentFeeViewModel model)
        {
            var enrollmentFee = await _enrollmentFeeService.Get(model.Id);
            if (enrollmentFee == null)
                return BadRequest("No existe la pension de la escala");

            if (model.Details.Sum(x => x.Amount) != model.Total)
                return BadRequest("Las cuotas deben sumar el total de la deuda");

            enrollmentFee.Total = model.Total;
            var term = await _termService.GetActiveTerm();
            var feeDetails = await _enrollmentFeeDetailService.GetAllByEnrollmentFeeAndTerm(model.Id, term.Id);

            foreach (var item in model.Details)
            {
                var fee = feeDetails.FirstOrDefault(x => x.Id == item.Id);
                if (fee.WasGenerated && (fee.Amount != item.Amount
                                       || fee.IssueDate != ConvertHelpers.DatepickerToUtcDateTime(item.IssueDate)
                                       || fee.DueDate != ConvertHelpers.DatepickerToUtcDateTime(item.DueDate)))
                    return BadRequest("No puede modificar las cuotas ya generadas");

                fee.Amount = item.Amount;
                fee.DueDate = ConvertHelpers.DatepickerToUtcDateTime(item.DueDate);
                fee.IssueDate = ConvertHelpers.DatepickerToUtcDateTime(item.IssueDate);
            }

            await _enrollmentFeeService.Update(enrollmentFee);
            return Ok();
        }

        [HttpPost("eliminar-pension-cuotas")]
        public async Task<IActionResult> DeleteEnrollmentFee(Guid id)
        {
            var term = await _termService.GetActiveTerm();
            var fees = await _enrollmentFeeDetailService.GetAllByEnrollmentFeeAndTerm(id, term.Id);
            if (fees.Any(x => x.WasGenerated))
                return BadRequest("La modalidad posee cuotas generadas");

            await _enrollmentFeeDetailService.DeleteAllByEnrollmentFeeId(id);
            await _enrollmentFeeService.DeleteById(id);
            return Ok();
        }

        #endregion

        #region EnrollmentFeeDetail

        //[HttpPost("actualizar-cuotas")]
        //public async Task<IActionResult> UpdateFeeDetails(EnrollmentFeeViewModel model)
        //{
        //    var enrollmentFee = await _enrollmentFeeService.Get(model.Id);
        //    if (enrollmentFee == null)
        //        return BadRequest("No existe la pension de la escala");

        //    if (model.Details.Sum(x => x.Amount) != enrollmentFee.Total)
        //        return BadRequest("Las cuotas deben sumar el total de la deuda");

        //    var currentFees = await _enrollmentFeeDetailService.GetAllByEnrollmentFeeId(model.Id);

        //    //var toDelete = currentFees.Where(x => !model.Details.Any(y => y.Id == x.Id)).ToList();
        //    //if (toDelete.Any(x => x.WasGenerated))
        //    //    return BadRequest("No puede eliminar las cuotas ya generadas");
        //    //await _enrollmentFeeDetailService.DeleteRange(toDelete);

        //    //var toAdd = new List<EnrollmentFeeDetail>();

        //    foreach (var item in model.Details)
        //    {
        //        var fee = currentFees.FirstOrDefault(x => x.Id == item.Id);
        //        if (fee.WasGenerated && (fee.Amount != item.Amount
        //                               || fee.IssueDate != ConvertHelpers.DatepickerToUtcDateTime(item.IssueDate)
        //                               || fee.DueDate != ConvertHelpers.DatepickerToUtcDateTime(item.DueDate)))
        //            return BadRequest("No puede modificar las cuotas ya generadas");

        //        fee.Amount = item.Amount;
        //        fee.DueDate = ConvertHelpers.DatepickerToUtcDateTime(item.DueDate);
        //        fee.IssueDate = ConvertHelpers.DatepickerToUtcDateTime(item.IssueDate);
        //    }

        //    //await _enrollmentFeeDetailService.InsertRange(toAdd);
        //    return Ok();
        //}

        #endregion

        #region Payments

        //[HttpPost("generar-deuda")]
        //public async Task<IActionResult> GenerateFeePayments(Guid detailId)
        //{
        //    var result = await _enrollmentFeeDetailService.GeneratePayments(detailId);
        //    if (!result.Item1)
        //        return BadRequest(result.Item2);

        //    return Ok();
        //}

        [HttpPost("generar-deudas-fecha")]
        public async Task<IActionResult> GenerateFeePaymentsToDate()
        {
            var result = await _enrollmentFeeDetailService.GenerateFeePayments(allPayments: false);
            if (!result.Item1)
                return BadRequest(result.Item2);

            return Ok();
        }

        [HttpPost("generar-deudas-totales")]
        public async Task<IActionResult> GenerateAllFeePayments()
        {
            var result = await _enrollmentFeeDetailService.GenerateFeePayments(allPayments: true);
            if (!result.Item1)
                return BadRequest(result.Item2);

            return Ok();
        }

        #endregion

    }
}
