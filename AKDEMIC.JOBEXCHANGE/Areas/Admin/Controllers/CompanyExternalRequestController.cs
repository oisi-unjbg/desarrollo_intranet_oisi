using System;
using System.Threading.Tasks;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.CompanyManagementViewModel;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
    [Area("Admin")]
    [Route("admin/solicitudes-externas")]
    public class CompanyExternalRequestController : BaseController
    {
        private Services.Email.IEmailSender _emailSender;
        private readonly IDataTablesService _dataTablesService;
        private readonly ICompanyService _companyService;

        public CompanyExternalRequestController(
            IDataTablesService dataTablesService,
            ICompanyService companyService,
            IUserService userService,

            UserManager<ApplicationUser> userManager,
            Services.Email.IEmailSender emailSender
        ) : base(userManager, userService)
        {
            _emailSender = emailSender;
            _dataTablesService = dataTablesService;
            _companyService = companyService;
        }

        /// <summary>
        /// Obtiene la vista inicial de solicitudes externas
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene una lista de las solicitudes de empresa
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-solicitudes-empresa")]
        public async Task<IActionResult> GetCompanyRequests(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            bool isExternalRequest = true;
            var result = await _companyService.GetCompaniesDatatable(sentParameters, isExternalRequest, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Acepta la solicitud de una empresa para el registro en el sistema
        /// </summary>
        /// <param name="id">Identificador de la empresa</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("aceptar-solicitud/{id}")]
        public async Task<IActionResult> ChangeStateCompanyRequest(Guid id)
        {

            var company = await _companyService.Get(id);

            if (company == null)
            {
                return BadRequest("No se encontró la empresa seleccionada");
            }

            var user = await _userService.Get(company.UserId);

            if (user == null)
            {
                return BadRequest("No se encontró el usuario para la empresa");
            }

            var isEnterprise = await _userManager.IsInRoleAsync(user, CORE.Helpers.ConstantHelpers.ROLES.ENTERPRISE);

            //Si el usuario ya tiene rol empresa, entonces ya ha tenido que recibir un correo de confirmación,
            //por lo tanto no hacemos nada mas que cambiar el externalquest
            if (!isEnterprise)
            {
                try
                {
                    await _userManager.AddToRoleAsync(user, CORE.Helpers.ConstantHelpers.ROLES.ENTERPRISE);

                    var url = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";
                    await _emailSender.SendEmailCompanyConfirmationAsync(user.Email, url);
                }
                catch (Exception e)
                {
                    return BadRequest("No se ha podido enviar el correo de confirmación");
                }

            }

            company.IsExternalRequest = false;

            await _userService.Update(user);

            return Ok();
        }

        /// <summary>
        /// Cambia el estado de una empresa a "OBSERVADO"
        /// </summary>
        /// <param name="observations">Texto de observacion</param>
        /// <param name="id">Identificador de la empresa</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("cambiar-estado")]
        public async Task<IActionResult> ChangeStateExternalCompanyRequest(string observations, Guid id)
        {
            var company = await _companyService.Get(id);
            if (company == null)
                return BadRequest("Sucedio un error");

            company.State = CORE.Helpers.ConstantHelpers.EXTERNAL_REQUEST_STATES.OBSERVED;
            company.Observations = observations;

            await _companyService.Update(company);

            return Ok();
        }

        /// <summary>
        /// Obtiene el texto de observacion de una empresa
        /// </summary>
        /// <param name="id">Identificador de empresa</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-observaciones/{id}")]
        public async Task<IActionResult> GetObservations(Guid id)
        {
            var company = await _companyService.Get(id);
            return Ok(company.Observations);
        }

        /// <summary>
        /// Obtiene la vista de detalle de la empresa
        /// </summary>
        /// <param name="id">Identificador de la empresa</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Details(Guid id)
        {
            var company = await _companyService.Get(id);
            var user = await _userService.Get(company.UserId);

            var model = new AddEditCompanyViewModel()
            {
                //IsActive = user.IsActive,
                UserName = user.UserName,
                Email = user.Email,
                OrganizationName = user.Name,
                FormationTime = company.FormationTime.ToLocalDateFormat(),
                Description = company.Description,
                CompanyType = company.CompanyTypeId,
                RUC = company.RUC,
                Sector = company.SectorId.Value,
                Url = company.Url,
                CompanySize = company.CompanySizeId,
                EconomicActivity = company.EconomicActivityId,
                Phone = company.Phone
            };

            return View(model);
        }
    }

}
