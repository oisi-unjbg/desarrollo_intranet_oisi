// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.AbilityManagementViewModels;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.JobOfferManagementViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
    [Area("Admin")]
    [Route("admin/ofertas-laborales")]
    public class JobOfferManagementController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IJobOfferService _jobOfferService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IAbilityService _abilityService;
        private readonly ICompanyService _companyService;
        private readonly IJobOfferAbilityService _jobOfferAbilityService;
        private readonly IJobOfferCareerService _jobOfferCareerService;
        private readonly IJobOfferLanguageService _jobOfferLanguageService;

        public JobOfferManagementController(
            UserManager<ApplicationUser> userManager,
            IJobOfferService jobOfferService,
            IDataTablesService dataTablesService,
            IAbilityService abilityService,
            IOptions<CloudStorageCredentials> storageCredentials,
            ICompanyService companyService,
            IJobOfferAbilityService jobOfferAbilityService,
            IJobOfferCareerService jobOfferCareerService,
            IJobOfferLanguageService jobOfferLanguageService
        ) : base(userManager)
        {
            _jobOfferService = jobOfferService;
            _dataTablesService = dataTablesService;
            _abilityService = abilityService;
            _storageCredentials = storageCredentials;
            _companyService = companyService;
            _jobOfferAbilityService = jobOfferAbilityService;
            _jobOfferCareerService = jobOfferCareerService;
            _jobOfferLanguageService = jobOfferLanguageService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string searchValue = null)
        {
            var user = await _userManager.GetUserAsync(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _jobOfferService.GetJobsOffersCreatedByDatatable(sentParameters, user.UserName, searchValue);
            return Ok(result);
        }

        [HttpGet("crear")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost("guardar")]
        public async Task<IActionResult> Save(JobOfferCreateViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _companyService.Get(model.CompanyId);

            if (company == null)
                return BadRequest("Sucedio un error");

            var endDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
            endDate = endDate.AddHours(23).AddMinutes(59);

            var storage = new CloudStorageService(_storageCredentials);
            var joboffer = new JobOffer
            {
                CompanyId = company.Id,
                Position = model.Position,
                Area = model.Area,
                StartDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.StartDate),
                EndDate = endDate,
                Benefits = model.Benefits,
                Functions = model.Functions,
                JobOfferAbilities = model.Abilities.Select(x => new JobOfferAbility { AbilityId = Guid.Parse(x.Substring(0, x.IndexOf("|"))), Level = byte.Parse(x.Substring(x.IndexOf("|") + 1)) }).ToList(),
                JobOfferCareers = model.Careers.Select(x => new JobOfferCareer { CareerId = x }).ToList(),
                JobOfferLanguages = model.Languages.Select(x => new JobOfferLanguage { LanguageId = Guid.Parse(x.Substring(0, x.IndexOf("|"))), Level = byte.Parse(x.Substring(x.IndexOf("|") + 1)) }).ToList(),
                Requirements = model.Requirements,
                Salary = model.Salary,
                Status = 1,
                Type = model.Type,
                MinimumFormationRequired = model.MinimumFormationRequired,
                Vacancies = model.Vacancies,
                WorkType = model.WorkType,
                Location = model.Location
            };
            if (model.DocumentFile != null)
            {
                if (model.DocumentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 2)
                {
                    return BadRequest($"El tamaño del archivo '{model.DocumentFile.FileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024 / 2}MB");
                }

                if (!model.DocumentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
                {
                    return BadRequest($"El contenido del archivo '{model.DocumentFile.FileName}' es inválido");
                }
                joboffer.Document = await storage.UploadFile(model.DocumentFile.OpenReadStream(),
                ConstantHelpers.CONTAINER_NAMES.JOB_OFFERS, Path.GetExtension(model.DocumentFile.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }
            await _jobOfferService.Insert(joboffer);
            return RedirectToAction("Index");
        }

        [HttpGet("{id}/editar")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var query = _jobOfferService.GetAllIQueryable();
            var jobOffer = await query.Where(x => x.Id == id).FirstOrDefaultAsync();
            var model = new JobOfferEditViewModel
            {
                Id = jobOffer.Id,
                CompanyId = jobOffer.CompanyId,
                CompanyName = jobOffer.Company.User.Name,
                Area = jobOffer.Area,
                Benefits = jobOffer.Benefits,
                Functions = jobOffer.Functions,
                Position = jobOffer.Position,
                Requirements = jobOffer.Requirements,
                Salary = jobOffer.Salary,
                StartDate = jobOffer.StartDate.ToLocalDateFormat(),
                EndDate = jobOffer.EndDate.ToLocalDateFormat(),
                WorkType = jobOffer.WorkType,
                MinimumFormationRequired = jobOffer.MinimumFormationRequired,
                HasDocument = String.IsNullOrEmpty(jobOffer.Document),
                Location = jobOffer.Location,

                Abilities = jobOffer.JobOfferAbilities.Select(y => $"{y.Ability.Id}|{y.Level}").ToList(),
                AbilitiesLabels = jobOffer.JobOfferAbilities
                    .Select(y => new
                    {
                        param1 = $"s{y.AbilityId}",
                        param2 = $"{y.Ability.Description} | {Helpers.ConstantHelpers.AbilityLevel.VALUES[y.Level]}"
                    }).ToDictionary(y => y.param1, y => y.param2),

                Type = jobOffer.Type,
                Vacancies = jobOffer.Vacancies,

                Careers = jobOffer.JobOfferCareers.Select(y => y.CareerId).ToList(),
                CareerSelectItems = jobOffer.JobOfferCareers.Select(y => new SelectListItem { Value = y.CareerId.ToString(), Text = y.Career.Name, Selected = true }).ToList(),

                Languages = jobOffer.JobOfferLanguages.Select(y => $"{y.LanguageId}|{y.Level}").ToList(),

                LaguageLabels = jobOffer.JobOfferLanguages.Select(y => new
                {
                    param1 = $"s{y.LanguageId}",
                    param2 = $"{y.Language.Name} | {Helpers.ConstantHelpers.LanguageLevel.VALUES[y.Level]}"
                }).ToDictionary(y => y.param1, y => y.param2)
            };


            model.WorkTypes = ConstantHelpers.JobOffer.WorkType.VALUES
             .Select(x => new SelectListItem
             {
                 Value = x.Key.ToString(),
                 Text = x.Value
             }).ToList();

            model.Types = ConstantHelpers.JobOffer.Type.VALUES
              .Select(x => new SelectListItem
              {
                  Value = x.Key.ToString(),
                  Text = x.Value
              }).ToList();

            model.MinimumFormationRequireds = ConstantHelpers.JobOffer.MinimumFormationRequired.VALUES
              .Select(x => new SelectListItem
              {
                  Value = x.Key.ToString(),
                  Text = x.Value
              }).ToList();

            return View(model);
        }

        [HttpPost("{id}/actualizar")]
        public async Task<IActionResult> Update(Guid id, JobOfferEditViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _companyService.Get(model.CompanyId);
            var joboffer = await _jobOfferService.Get(id);
            var storage = new CloudStorageService(_storageCredentials);

            if (joboffer.CreatedBy != user.UserName || company == null)
            {
                ErrorToastMessage();
                return RedirectToAction("Index");
            }

            joboffer.Position = model.Position;

            joboffer.Area = model.Area;
            joboffer.Location = model.Location;

            joboffer.StartDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);

            var endDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
            endDate = endDate.AddHours(23).AddMinutes(59);

            joboffer.EndDate = endDate;

            joboffer.Benefits = model.Benefits;

            joboffer.Functions = model.Functions;
            joboffer.CompanyId = company.Id;

            var prevAbilities = await _jobOfferAbilityService.GetAllByJobOfferId(joboffer.Id);
            await _jobOfferAbilityService.DeleteRange(prevAbilities);

            joboffer.JobOfferAbilities = model.Abilities
                .Select(x => new JobOfferAbility
                {
                    AbilityId = Guid.Parse(x.Substring(0, x.IndexOf("|"))),
                    Level = byte.Parse(x.Substring(x.IndexOf("|") + 1))
                })
                .ToList();

            var prevCareers = await _jobOfferCareerService.GetAllByJobOfferId(joboffer.Id);
            await _jobOfferCareerService.DeleteRange(prevCareers);

            joboffer.JobOfferCareers = model.Careers
                .Select(x => new JobOfferCareer
                {
                    CareerId = x
                })
                .ToList();

            var prevLanguages = await _jobOfferLanguageService.GetAllByJobOfferId(joboffer.Id);
            await _jobOfferLanguageService.DeleteRange(prevLanguages);

            joboffer.JobOfferLanguages = model.Languages
              .Select(x => new JobOfferLanguage
              {
                  LanguageId = Guid.Parse(x.Substring(0, x.IndexOf("|"))),
                  Level = byte.Parse(x.Substring(x.IndexOf("|") + 1))
              })
              .ToList();

            joboffer.Requirements = model.Requirements;

            joboffer.Salary = model.Salary;

            joboffer.Status = 1;

            joboffer.Type = model.Type;

            joboffer.MinimumFormationRequired = model.MinimumFormationRequired;

            joboffer.Vacancies = model.Vacancies;

            joboffer.WorkType = model.WorkType;

            if (model.DocumentFile != null)
            {
                if (model.DocumentFile.Length > (ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 20) * 2)
                {
                    return BadRequest($"El tamaño del archivo '{model.DocumentFile.FileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024 / 20}MB");
                }

                if (!model.DocumentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
                {
                    return BadRequest($"El contenido del archivo '{model.DocumentFile.FileName}' es inválido");
                }
                joboffer.Document = await storage.UploadFile(model.DocumentFile.OpenReadStream(),
                ConstantHelpers.CONTAINER_NAMES.JOB_OFFERS, Path.GetExtension(model.DocumentFile.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }

            await _jobOfferService.Update(joboffer);

            SuccessToastMessage();
            return RedirectToAction("Index");
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteJobOffer(Guid id)
        {
            var user = await _userManager.GetUserAsync(User);
            var jobOffer = await _jobOfferService.Get(id);

            if (jobOffer == null || user == null)
            {
                return BadRequest("Sucedio un error");
            }

            if (jobOffer.CreatedBy != user.UserName)
            {
                return BadRequest("No tienes permiso para eliminar esta oferta");
            }

            await _jobOfferService.Delete(jobOffer);
            return Ok();
        }


        [HttpPost("guardar-habilidad")]
        public async Task<IActionResult> SaveAbility(AbilityViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest("Hubo un problema al momento de agregar la habilidad");
            }

            var newAbility = new Ability
            {
                Description = model.Description,
                Status = ConstantHelpers.ABILITY_REQUESTS.ACTIVE
            };
            await _abilityService.Insert(newAbility);
            return Ok();
        }
    }
}
