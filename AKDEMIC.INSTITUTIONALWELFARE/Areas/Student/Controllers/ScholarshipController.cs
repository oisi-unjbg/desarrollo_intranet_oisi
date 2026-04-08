using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.InstitutionalWelfare;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Student.Models.ScholarshipViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Student.Controllers
{
    [Authorize(Roles =
     ConstantHelpers.ROLES.STUDENTS
     )]
    [Area("Student")]
    [Route("estudiante/becas")]
    public class ScholarshipController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IUserService _userService;
        private readonly IStudentService _studentService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IScholarshipStudentService _scholarshipStudentService;
        private readonly IInstitutionalWelfareScholarshipTypeService _institutionalWelfareScholarshipTypeService;
        private readonly IInstitutionalWelfareScholarshipService _institutionalWelfareScholarshipService;
        private readonly IInstitutionalWelfareScholarshipRequirementService _institutionalWelfareScholarshipRequirementService;
        private readonly IInstitutionalWelfareScholarshipFormatService _institutionalWelfareScholarshipFormatService;

        public ScholarshipController(
            IDataTablesService dataTablesService,
            IUserService userService,
            IStudentService studentService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IScholarshipStudentService scholarshipStudentService,
            IInstitutionalWelfareScholarshipTypeService institutionalWelfareScholarshipTypeService,
            IInstitutionalWelfareScholarshipService institutionalWelfareScholarshipService,
            IInstitutionalWelfareScholarshipRequirementService institutionalWelfareScholarshipRequirementService,
            IInstitutionalWelfareScholarshipFormatService institutionalWelfareScholarshipFormatService
            )
        {
            _dataTablesService = dataTablesService;
            _userService = userService;
            _studentService = studentService;
            _storageCredentials = storageCredentials;
            _scholarshipStudentService = scholarshipStudentService;
            _institutionalWelfareScholarshipTypeService = institutionalWelfareScholarshipTypeService;
            _institutionalWelfareScholarshipService = institutionalWelfareScholarshipService;
            _institutionalWelfareScholarshipRequirementService = institutionalWelfareScholarshipRequirementService;
            _institutionalWelfareScholarshipFormatService = institutionalWelfareScholarshipFormatService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get")]
        public async Task<IActionResult> GetDatatable(Guid? scholarshipTypeId, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _institutionalWelfareScholarshipService.GetScholarshipDatatable(parameters, scholarshipTypeId, search, User);
            return Ok(result);
        }

        [HttpGet("detalle/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var scholarship = await _institutionalWelfareScholarshipService.Get(id);
            var scholarshipType = await _institutionalWelfareScholarshipTypeService.Get(scholarship.InstitutionalWelfareScholarshipTypeId);
            var requirements = await _institutionalWelfareScholarshipRequirementService.GetAllByScholarship(id);
            var formats = await _institutionalWelfareScholarshipFormatService.GetAllByScholarship(id);

            var model = new ScholarshipViewModel
            {
                ApplicationStartDateFormat = scholarship.ApplicationStartDate.ToDateFormat(),
                ApplicationEndDateFormat = scholarship.ApplicationEndDate.ToDateFormat(),
                ApplicationStartDate = scholarship.ApplicationStartDate.Date,
                ApplicationEndDate = scholarship.ApplicationEndDate.Date,
                Description = scholarship.Description,
                Id = scholarship.Id,
                Name = scholarship.Name,
                Formats = formats.Select(y => new FormatViewModel
                {
                    Name = y.Name,
                    Description = y.Description,
                    Id = y.Id,
                    FilePath = y.FilePath
                }).ToList(),
                Requirements = requirements.Select(y => new RequirementViewModel
                {
                    Description = y.Description,
                    RequirementId = y.Id,
                    Name = y.Name
                }).ToList(),
                ScholarshipType = scholarshipType.Name,
            };

            var user = await _userService.GetUserByClaim(User);
            var student = await _studentService.GetStudentByUser(user.Id);
            var studentApplicant = await _scholarshipStudentService.GetScholarshipStudent(student.Id, scholarship.Id);

            if (studentApplicant != null)
            {

                var studentRequirements = await _scholarshipStudentService.GetScholarshipStudentRequirements(studentApplicant.Id);

                model.Student = new ScholarshipStudentViewModel
                {
                    Id = studentApplicant.Id,
                    Status = ConstantHelpers.INSTITUTIONAL_WELFARE_SCHOLARSHIP.STUDENT_STATUS.VALUES[studentApplicant.Status],
                    ApplicationDateTime = studentApplicant.CreatedAt.ToLocalDateTimeFormat(),
                    Requirements = studentRequirements.Select(y => new RequirementViewModel
                    {
                        RequirementId = y.InstitutionalWelfareScholarshipRequirementId,
                        StudentRequirementFilePath = y.FilePath
                    }).ToList()
                };
            }

            return View(model);
        }

        [HttpPost("postular")]
        public async Task<IActionResult> Postulate(ScholarshipViewModel model)
        {
            var storage = new CloudStorageService(_storageCredentials);
            var user = await _userService.GetUserByClaim(User);
            var student = await _studentService.GetStudentByUser(user.Id);
            var requirements = await _institutionalWelfareScholarshipRequirementService.GetAllByScholarship(model.Id);
            var scholarship = await _institutionalWelfareScholarshipService.Get(model.Id);

            if (await _scholarshipStudentService.IsApplicant(student.Id, model.Id))
                return BadRequest("Se encontró una solicitud a la beca seleccionada.");


            if (model.Student != null && requirements.Count() != model.Student.Requirements.Count())
                return BadRequest("Es necesario ingresar todos los requerimientos.");

            if (scholarship.ApplicationEndDate.Date < DateTime.UtcNow.ToDefaultTimeZone().Date)
                return BadRequest("El periodo de postulaciones ha finalizado.");

            var entity = new ScholarshipStudent
            {
                InstitutionalWelfareScholarshipId = model.Id,
                StudentId = student.Id,
                Status = ConstantHelpers.INSTITUTIONAL_WELFARE_SCHOLARSHIP.STUDENT_STATUS.UNANSWERED,
                ScholarshipStudentRequirements = new List<ScholarshipStudentRequirement>()
            };

            if(model.Student != null)
            {
                foreach (var requirement in model.Student.Requirements)
                {
                    if (requirement.StudentRequirementFile is null)
                    {
                        var requirementEntity = requirements.Where(x => x.Id == requirement.RequirementId).FirstOrDefault();
                        return BadRequest($"No se encontró un archivo adjunto para el requerimiento '{requirementEntity.Name}'.");
                    }

                    var studentRequirement = new ScholarshipStudentRequirement
                    {
                        InstitutionalWelfareScholarshipRequirementId = requirement.RequirementId.Value,
                        FilePath = await storage.UploadFile(
                                requirement.StudentRequirementFile.OpenReadStream(),
                                ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_WELFARE_SCHOLARSHIP_STUDENT,
                                Path.GetExtension(requirement.StudentRequirementFile.FileName),
                                ConstantHelpers.FileStorage.SystemFolder.INSTITUTIONALWELFARE
                                ),
                    };


                    entity.ScholarshipStudentRequirements.Add(studentRequirement);
                }
            }

            await _scholarshipStudentService.Insert(entity);

            return Ok();
        }
    }
}
