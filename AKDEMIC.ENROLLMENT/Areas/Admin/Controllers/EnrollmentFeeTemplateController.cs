// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using System;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;
using System.Linq;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentFeeViewModels;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System.Collections.Generic;
using AKDEMIC.CORE.Extensions;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/plantilla-cuotas")]
    public class EnrollmentFeeTemplateController : BaseController
    {
        private readonly IEnrollmentFeeTemplateService _enrollmentFeeTemplateService;
        private readonly IEnrollmentFeeDetailTemplateService _enrollmentFeeDetailTemplateService;
        private readonly IEnrollmentFeeDetailService _enrollmentFeeDetailService;
        private readonly IEnrollmentFeeTermService _enrollmentFeeTermService;
        private readonly ITermService _termService;
        private readonly IEnrollmentFeeService _enrollmentFeeService;

        public EnrollmentFeeTemplateController(IDataTablesService dataTablesService,
            IEnrollmentFeeTemplateService enrollmentFeeTemplateService,
            IEnrollmentFeeDetailTemplateService enrollmentFeeDetailTemplateService,
            IEnrollmentFeeTermService enrollmentFeeTermService,
            ITermService termService,
            IEnrollmentFeeService enrollmentFeeService,
            IEnrollmentFeeDetailService enrollmentFeeDetailService) : base(dataTablesService)
        {
            _enrollmentFeeTemplateService = enrollmentFeeTemplateService;
            _enrollmentFeeDetailTemplateService = enrollmentFeeDetailTemplateService;
            _enrollmentFeeTermService = enrollmentFeeTermService;
            _termService = termService;
            _enrollmentFeeService = enrollmentFeeService;
            _enrollmentFeeDetailService = enrollmentFeeDetailService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get-template")]
        public async Task<IActionResult> GetFeeTemplate(int feeCount)
        {
            //var fee = await _enrollmentFeeTemplateService.GetByFeeCount(feeCount);
            //if (fee == null)
            //    return Ok(null);

            var details = new List<EnrollmentFeeDetailViewModel>();

            var feeDetails = await _enrollmentFeeDetailTemplateService.GetByFeeCount(feeCount);
            if (!feeDetails.Any())
            {
                for (var i = 1; i <= feeCount; i++)
                {
                    var detail = new EnrollmentFeeDetailViewModel
                    {
                        DueDate = string.Empty,
                        IssueDate = string.Empty,
                        Id = Guid.Empty,
                        Number = i,
                    };
                    details.Add(detail);
                }
            }
            else
            {
                details = feeDetails
                    .Select(x => new EnrollmentFeeDetailViewModel
                    {
                        DueDate = x.DueDate.ToLocalDateFormat(),
                        IssueDate = x.IssueDate.ToLocalDateFormat(),
                        Id = x.Id,
                        Number = x.FeeNumber
                    })
                    .ToList();
            }

            var result = new
            {
                feeCount = feeCount,
                details = details
            };

            return Ok(result);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateFeeTemplate(EnrollmentFeeViewModel model)
        {
            var fee = await _enrollmentFeeTemplateService.GetByFeeCount(model.FeeCount);
            if (fee == null)
            {
                fee = new EnrollmentFeeTemplate
                {
                    Count = model.FeeCount
                };
                await _enrollmentFeeTemplateService.Insert(fee);
            }

            var feeDetails = await _enrollmentFeeDetailTemplateService.GetByFeeCount(model.FeeCount);
            if (!feeDetails.Any())
            {
                feeDetails = new List<EnrollmentFeeDetailTemplate>();
                foreach (var item in model.Details)
                {
                    feeDetails.Add(new EnrollmentFeeDetailTemplate
                    {
                        DueDate = ConvertHelpers.DatepickerToUtcDateTime(item.DueDate),
                        IssueDate = ConvertHelpers.DatepickerToUtcDateTime(item.IssueDate),
                        EnrollmentFeeTemplateId = fee.Id,
                        FeeNumber = item.Number
                    });
                }
                await _enrollmentFeeDetailTemplateService.InsertRange(feeDetails);
            }
            else
            {
                foreach (var item in model.Details)
                {
                    var detail = feeDetails.FirstOrDefault(x => x.Id == item.Id);
                    detail.DueDate = ConvertHelpers.DatepickerToUtcDateTime(item.DueDate);
                    detail.IssueDate = ConvertHelpers.DatepickerToUtcDateTime(item.IssueDate);
                }
                await _enrollmentFeeDetailTemplateService.UpdateRange(feeDetails);
            }

            return Ok();
        }

        [HttpPost("publicar")]
        public async Task<IActionResult> PublishFeeTemplate(int feeCount)
        {
            var feeDetailTemplates = await _enrollmentFeeDetailTemplateService.GetByFeeCount(feeCount);
            if (!feeDetailTemplates.Any())
                return BadRequest("Debe realizar la configuración del cronograma primero");

            var term = await _termService.GetActiveTerm();
            var feeTerms = await _enrollmentFeeTermService.GetAll();

            var details = new List<EnrollmentFeeDetail>();
            foreach (var feeTerm in feeTerms)
            {
                var enrollmentFee = await _enrollmentFeeService.GetByFilter(feeTerm.Id, feeCount);
                if (enrollmentFee == null)
                {
                    enrollmentFee = new EnrollmentFee
                    {
                        EnrollmentFeeTermId = feeTerm.Id,
                        Count = feeCount,
                        Total = feeTerm.Total,
                    };

                    await _enrollmentFeeService.Insert(enrollmentFee);
                }
                else
                {
                    var feeDetails = await _enrollmentFeeDetailService.GetAllByEnrollmentFeeAndTerm(enrollmentFee.Id, term.Id);
                    if (feeDetails.Any())
                        continue;
                }

                for (var i = 1; i <= feeCount; i++)
                {
                    var template = feeDetailTemplates.FirstOrDefault(x => x.FeeNumber == i);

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
            }

            await _enrollmentFeeDetailService.InsertRange(details);

            return Ok();
        }
    }
}
