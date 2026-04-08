using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.JOBEXCHANGE.Areas.Company.ViewModels.AgreementFormatViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.JOBEXCHANGE.Areas.Company.Controllers
{
    [Area("Company")]
    [Route("empresa/formato-convenio")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.ENTERPRISE)]
    public class AgreementFormatController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ICompanyService _companyService;
        private readonly IAgreementFormatService _agreementFormatService;
        private readonly IAgreementTemplateService _agreementTemplateService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        public AgreementFormatController(
            IDataTablesService dataTablesService,
            ICompanyService companyService,
            IAgreementFormatService agreementFormatService,
            IAgreementTemplateService agreementTemplateService,
            UserManager<ApplicationUser> userManager,
            IOptions<CloudStorageCredentials> storageCredentials
        ) : base(userManager)
        {
            _dataTablesService = dataTablesService;
            _agreementFormatService = agreementFormatService;
            _agreementTemplateService = agreementTemplateService;
            _storageCredentials = storageCredentials;
            _companyService = companyService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("templates/datatable/get")]
        public async Task<IActionResult> GetCompanyAgreementTemplateDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _agreementTemplateService.GetAllAgreementTemplateDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        [HttpGet("solicitudes/datatable/get")]
        public async Task<IActionResult> GetCompanyAgreementFormatRequestDatatable(string searchValue)
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _companyService.GetByUserId(user.Id);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _agreementFormatService.GetAllAgreementFormatByCompanyDatatable(sentParameters, company.Id, searchValue);
            return Ok(result);
        }

        [HttpPost("registrar-solicitud")]
        public async Task<IActionResult> AddAgreementFormatRequest(AgreementFormatViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var user = await _userManager.GetUserAsync(User);
            var company = await _companyService.GetByUserId(user.Id);

            if (company == null) return BadRequest("Sucedio un error");

            var filePath = "";
            try
            {
                var storage = new CloudStorageService(_storageCredentials);

                filePath = await storage.UploadFile(viewModel.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.AGREEMENTFORMAT_FILES,
                    Path.GetExtension(viewModel.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }
            catch (Exception e)
            {
                return BadRequest("No se pudo subir el archivo");
            }

            var agreementFormat = new AgreementFormat
            {
                Title = viewModel.Title,
                FilePath = filePath,
                State = ConstantHelpers.AGREEMENTFORMAT.STATES.PENDING,
                CompanyId = company.Id
            };

            await _agreementFormatService.Insert(agreementFormat);

            return Ok();
        }


        [HttpPost("actualizar-solicitud")]
        public async Task<IActionResult> UpdateAgreementFormatRequest(AgreementFormatUpdateViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var user = await _userManager.GetUserAsync(User);
            var company = await _companyService.GetByUserId(user.Id);

            if (company == null) return BadRequest("Sucedio un error");

            var agreementFormat = await _agreementFormatService.Get(viewModel.AgreementFormatId);

            if (agreementFormat == null) return BadRequest("Sucedio un error");

            var filePath = "";
            try
            {
                var storage = new CloudStorageService(_storageCredentials);

                filePath = await storage.UploadFile(viewModel.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.AGREEMENTFORMAT_FILES,
                    Path.GetExtension(viewModel.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);

                agreementFormat.FilePath = filePath;
            }
            catch (Exception e)
            {
                return BadRequest("No se pudo subir el archivo");
            }

            agreementFormat.Title = viewModel.Title;
            agreementFormat.State = ConstantHelpers.AGREEMENTFORMAT.STATES.PENDING;

            await _agreementFormatService.SaveChanges();

            return Ok();
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var agreementFormat = await _agreementFormatService.Get(id);
            var result = new
            {
                id = agreementFormat.Id,
                title = agreementFormat.Title,
                observations = agreementFormat.Observations
            };
            return Ok(result);
        }
    }
}
