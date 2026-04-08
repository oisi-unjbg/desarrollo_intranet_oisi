using AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.Scholarship;
using AKDEMIC.ACADEMICEXCHANGE.Controllers;
using AKDEMIC.ACADEMICEXCHANGE.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.AcademicExchange;
using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin/becas")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_EXCHANGE_ADMIN)]
    public class ScholarshipController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IScholarshipService _scholarshipService;
        private readonly ICareerService _careerService;
        private readonly IScholarshipFileService _scholarshipFileService;
        private readonly IQuestionnaireService _questionnaireService;
        private readonly IQuestionnaireSectionService _questionnaireSectionService;
        private readonly IQuestionnaireQuestionService _questionnaireQuestionService;
        private readonly IGalleryService _galleryService;
        private readonly ITermService _termService;

        public ScholarshipController(IDataTablesService dataTablesService, IScholarshipService scholarshipService,
            ICareerService careerService,
            ICloudStorageService cloudStorageService, IScholarshipFileService scholarshipFileService, IQuestionnaireService questionnaireService,
            IQuestionnaireSectionService questionnaireSectionService, IQuestionnaireQuestionService questionnaireQuestionService,
            IGalleryService galleryService, ITermService termService) : base(cloudStorageService)
        {
            _dataTablesService = dataTablesService;
            _scholarshipService = scholarshipService;
            _careerService = careerService;
            _scholarshipFileService = scholarshipFileService;
            _questionnaireService = questionnaireService;
            _questionnaireSectionService = questionnaireSectionService;
            _questionnaireQuestionService = questionnaireQuestionService;
            _galleryService = galleryService;
            _termService = termService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(byte? program, string date, byte? status, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _scholarshipService.GetScholarshipDatatable(parameters, User, program, date, status, search);
            return Ok(result);
        }

        [HttpGet("agregar")]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(ScholarshipViewModel model)
        {
            var files = new List<ScholarshipFile>();

            if (model.Files != null)
            {
                foreach (var file in model.Files)
                {
                    int MaxContentLength = 1024 * 1024 * 10; //Max 10 MB file
                    if (model.Banner.Length > MaxContentLength)
                        return BadRequest("El tamaño del archivo no puede ser mayor a 10MB.");

                    var extension = Path.GetExtension(file.File.FileWrapper.FileName).ToLower();
                    var url = await _cloudStorageService.UploadFile(file.File.FileWrapper.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.SCHOLARSHIPS_FILES, 
                        extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ACADEMIC_EXCHANGE);
                    files.Add(new ScholarshipFile
                    {
                        Name = file.Name,
                        UrlFile = url
                    });
                }
            }

            var entity = new Scholarship
            {
                Name = model.Name,
                Program =model.Programs,
                Requirements = model.Requirements,
                StartDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.StartDate),
                EndDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EndDate),
                ScholarshipFiles = files,
                Target = model.Target,
                TermId = model.TermId,
                CareerId = model.CareerId
            };

            if (model.Banner != null)
            {
                int MaxContentLength = 1024 * 1024 * 10; //Max 10 MB file
                if (model.Banner.Length > MaxContentLength)
                    return BadRequest("El tamaño del archivo no puede ser mayor a 10MB.");

                var extension = Path.GetExtension(model.Banner.FileName).ToLower();
                var url = await _cloudStorageService.UploadFile(model.Banner.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.SCHOLARSHIPS_FILES, 
                    extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ACADEMIC_EXCHANGE);
                entity.BannerUrl = url;
            }

            await _scholarshipService.Insert(entity);

            var questionnaire = QuestionnaireHelper.BuildQuestionnaireByTarget(model.Target);
            questionnaire.ScholarshipId = entity.Id;

            await _questionnaireService.Insert(questionnaire);

            return Ok();
        }

        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var entity = await _scholarshipService.Get(id);

            var model = new ScholarshipViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Programs = entity.Program,
                Requirements = entity.Requirements,
                StartDate = entity.StartDate.ToLocalDateFormat(),
                EndDate = entity.EndDate.ToLocalDateFormat(),
                BannerUrl = entity.BannerUrl,
                Target = entity.Target,
                EditBanner = true,
                TermId = entity.TermId,
                Status = entity.Status,
                CareerId = entity.CareerId,
            };

            if (entity.CareerId.HasValue)
            {
                var career = await _careerService.Get(entity.CareerId.Value);
                model.FacultyId = career.FacultyId;
            }


            return View(model);
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(ScholarshipViewModel model)
        {
            var entity = await _scholarshipService.Get(model.Id.Value);
            entity.Name = model.Name;
            entity.Program = model.Programs;
            entity.Requirements = model.Requirements;
            entity.TermId = model.TermId;
            entity.EndDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
            entity.CareerId = model.CareerId;

            if (model.Files != null)
            {
                foreach (var file in model.Files)
                {
                    switch (file.ToDo)
                    {
                        case 1:
                            int MaxContentLength = 1024 * 1024 * 10; //Max 10 MB file
                            if (file.File.FileWrapper.Length > MaxContentLength)
                                return BadRequest("El tamaño del archivo no puede ser mayor a 10MB.");

                            var extension = Path.GetExtension(file.File.FileWrapper.FileName).ToLower();
                            var url = await _cloudStorageService.UploadFile(file.File.FileWrapper.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.SCHOLARSHIPS_FILES, 
                                extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ACADEMIC_EXCHANGE);

                            await _scholarshipFileService.Insert(new ScholarshipFile
                            {
                                Name = file.Name,
                                ScholarshipId = model.Id.Value,
                                UrlFile = url
                            });
                            break;

                        case 3:
                            var fileToDelete = await _scholarshipFileService.Get(file.Id.Value);
                            await _scholarshipFileService.Delete(fileToDelete);
                            break;

                    }
                }
            }

            await _scholarshipService.Update(entity);

            return Ok();
        }

        [HttpPost("editar-banner")]
        public async Task<IActionResult> EditBanner(ScholarshipViewModel model)
        {
            var entity = await _scholarshipService.Get(model.Id.Value);

            if (entity is null) return BadRequest("No se encontró la beca.");

            if (model.Banner != null)
            {
                int MaxContentLength = 1024 * 1024 * 10; //Max 10 MB file
                if (model.Banner.Length > MaxContentLength)
                    return BadRequest("El tamaño del archivo no puede ser mayor a 10MB.");

                var extension = Path.GetExtension(model.Banner.FileName).ToLower();
                var url = await _cloudStorageService.UploadFile(model.Banner.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.SCHOLARSHIPS_FILES,
                    extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ACADEMIC_EXCHANGE);
                entity.BannerUrl = url;
                await _scholarshipService.Update(entity);
            }

            return Ok(entity.BannerUrl);
        }

        [HttpGet("detalles/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var entity = await _scholarshipService.Get(id);
            var term = await _termService.Get(entity.TermId);
            var model = new ScholarshipViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Programs = entity.Program,
                TermName = term.Name,
                Requirements = entity.Requirements,
                StartDate = entity.StartDate.ToLocalDateFormat(),
                EndDate = entity.EndDate.ToLocalDateFormat(),
                BannerUrl = entity.BannerUrl,
                EditBanner = false,
                Target = entity.Target
            };

            return View(model);
        }

        [HttpPost("eliminar/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                if (await _scholarshipService.HasPostulations(id))
                    return BadRequest("La beca seleccionada tiene postulaciones asociadas.");

                var questionnaire = await _questionnaireService.GetByScholarshipId(id);
                var questionnaireSections = await _questionnaireSectionService.GetQuestionnaireSectionsByQuestionnaireId(questionnaire.Id);
                var questionnaireQuestions = await _questionnaireQuestionService.GetAllByQuestionnaireId(questionnaire.Id);
                var scholarshipFiles = await _scholarshipFileService.GetAllByScholarshipId(id);
                var scholarship = await _scholarshipService.Get(id);
                var galleries = await _galleryService.GetAllByScholarshipId(id);

                await _questionnaireQuestionService.DeleteRange(questionnaireQuestions);
                await _questionnaireSectionService.DeleteRange(questionnaireSections);
                await _scholarshipFileService.DeleteRange(scholarshipFiles);
                await _questionnaireService.Delete(questionnaire);
                await _galleryService.DeleteRange(galleries);
                await _scholarshipService.Delete(scholarship);

                return Ok();
            }
            catch (Exception)
            {
                return BadRequest("La beca seleccionada tiene datos asociados.");
            }
        }

        [HttpGet("get-archivos/{scholarshipId}")]
        public async Task<IActionResult> GetFiles(Guid scholarshipId)
        {
            var files = await _scholarshipFileService.GetAllByScholarshipId(scholarshipId);
            return Ok(files);
        }
    }
}
