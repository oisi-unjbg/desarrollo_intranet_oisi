// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.INTRANET.Areas.Admin.Models.DeferredExamStudentCorrectionViewModels;
using AKDEMIC.INTRANET.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INTRANET.Areas.Admin.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.GENERAL_ACADEMIC_DIRECTORATE + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        ConstantHelpers.ROLES.INTRANET_ADMIN)]
    [Area("Admin")]
    [Route("admin/correccion-aplazados")]
    public class DeferredExamStudentCorrectionController : BaseController
    {
        private readonly IDeferredExamStudentCorrectionService _deferredExamStudentCorrectionService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IDeferredExamStudentService _deferredExamStudentService;
        private readonly AkdemicContext _context;

        public DeferredExamStudentCorrectionController(
            IDeferredExamStudentCorrectionService deferredExamStudentCorrectionService,
            IDataTablesService dataTablesService,
            IDeferredExamStudentService deferredExamStudentService,
            AkdemicContext context
            )
        {
            _deferredExamStudentCorrectionService = deferredExamStudentCorrectionService;
            _dataTablesService = dataTablesService;
            _deferredExamStudentService = deferredExamStudentService;
            _context = context;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get-datatable")]
        public async Task<IActionResult> GetDeferredExamStudentCorrectionDataTable(Guid termId, string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _deferredExamStudentCorrectionService.GetDataTable(parameters, termId, searchValue, User);
            return Ok(result);
        }

        [HttpPost("actualizar-estado")]
        public async Task<IActionResult> UpdateStatus(CorrectionViewModel model)
        {
            var entity = await _deferredExamStudentCorrectionService.Get(model.Id);

            if (entity.Status != ConstantHelpers.DEFERRED_EXAM_CORRECTION_STATUS.PENDING)
                return BadRequest("La corrección de aplazado no se encuentra con estado pendiente.");

            if (model.Approved)
            {
                entity.Status = ConstantHelpers.DEFERRED_EXAM_CORRECTION_STATUS.APPROBED;
                var deferredExamStudent = await _deferredExamStudentService.Get(entity.DeferredExamStudentId);

                var deferredExam = await _context.DeferredExams.Where(x => x.Id == deferredExamStudent.DeferredExamId)
                    .Select(x => new
                    {
                        x.Id,
                        x.Section.CourseTerm.CourseId,
                        x.Section.CourseTerm.TermId,
                        x.Section.CourseTerm.Term.MinGrade
                    })
                    .FirstOrDefaultAsync();

                entity.OldGrade = deferredExamStudent.Grade;
                deferredExamStudent.Grade = entity.NewGrade;

                var academicHistory = await _context.AcademicHistories
                    .Where(x => x.StudentId == deferredExamStudent.StudentId && x.CourseId == deferredExam.CourseId && x.TermId == deferredExam.TermId && x.Type == ConstantHelpers.AcademicHistory.Types.DEFERRED)
                    .FirstOrDefaultAsync();

                academicHistory.Grade = entity.NewGrade;
                academicHistory.Approved = entity.NewGrade >= deferredExam.MinGrade;

                await _context.SaveChangesAsync();
            }
            else
            {
                entity.Status = ConstantHelpers.DEFERRED_EXAM_CORRECTION_STATUS.DECLINED;

            }

            return Ok();
        }
    }
}
