using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ADMISSION.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Report")]
    [Route("reporte/asistencia-examen")]
    public class AssistanceController : BaseController
    {
        private readonly IAdmissionExamClassroomService _admissionExamClassroomService;
        private readonly IAdmissionExamService _admissionExamService;

        public AssistanceController(
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager,
            IAdmissionExamService admissionExamService,
            IAdmissionExamClassroomService admissionExamClassroomService
            ) : base(userManager, dataTablesService)
        {
            _admissionExamService = admissionExamService;
            _admissionExamClassroomService = admissionExamClassroomService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("examenes/get")]
        public async Task<IActionResult> GetExamsSelect2()
        {
            var data = await _admissionExamService.GetAll();

            var result = data
                .OrderByDescending(x => x.DateEvaluation)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name,
                    date = x.DateEvaluation.ToLocalDateFormat()
                }).ToList();

            return Ok(result);
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid examId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _admissionExamClassroomService.GetAssistanceDatatable(sentParameters, examId);
            return Ok(result);
        }

        [HttpGet("por-aula/{classroomId}")]
        public IActionResult ClassroomDetail(Guid classroomId)
        {
            return View(classroomId);
        }

        [HttpGet("por-aula/{classroomId}/get")]
        public async Task<IActionResult> GetClassroomAssistance(Guid classroomId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _admissionExamClassroomService.GetClassroomAssistanceDatatable(sentParameters, classroomId);
            return Ok(result);
        }

        [HttpGet("por-examen")]
        public IActionResult ExamReport()
        {
            return View();
        }

        [HttpGet("por-examen/get")]
        public async Task<IActionResult> GetExamPostulants(Guid examId, byte status)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _admissionExamService.GetPostulantAssistanceReportDatatable(sentParameters, examId, status);
            return Ok(result);
        }
    }
}
