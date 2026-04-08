using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.CompanyManagementViewModel;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.JOBEXCHANGE.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ConstantHelpers = AKDEMIC.JOBEXCHANGE.Helpers.ConstantHelpers;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.REPOSITORY.Repositories.JobExchange.Templates;
using AKDEMIC.JOBEXCHANGE.Models;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
    [Area("Admin")]
    [Route("admin/gestion-de-empresas")]
    public class CompanyManagementController : BaseController
    {
        private readonly ICompanyService _companyService;
        private readonly ISectorService _sectorService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IAgreementService _agreementService;
        private readonly IJobOfferService _jobOfferService;

        public CompanyManagementController(
            ICompanyService companyService,
            ISectorService sectorService,
            IDataTablesService dataTablesService,
            IAgreementService agreementService,
            IUserService userService,
            UserManager<ApplicationUser> userManager,
            IJobOfferService jobOfferService
        ) : base(userManager, userService)
        {
            _companyService = companyService;
            _sectorService = sectorService;
            _dataTablesService = dataTablesService;
            _agreementService = agreementService;
            _jobOfferService = jobOfferService;
        }

        /// <summary>
        /// Obtiene la vista inicial de gestion de empresas
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene la vista inicial para agregar una empresa
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("agregar")]
        public IActionResult AddViewCompany() => View();

        /// <summary>
        /// Obtiene la vista de edicion para una empresa
        /// </summary>
        /// <param name="id">Identificador de la empresa</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("editar/{id}")]
        public async Task <IActionResult> EditViewCompany(Guid id)
        {
            var company = await _companyService.GetWithIncludes(id);
            var model = new AddEditCompanyViewModel
            {
                Id = company.Id,
                UserId = company.UserId,
                UserName = company.User.UserName,
                Email = company.User.Email,
                OrganizationName = company.User.Name,
                FormationTime = company.FormationTime.ToLocalDateFormat(),
                Description = company.Description,
                CompanyType = company.CompanyTypeId,
                RUC = company.RUC,
                Sector = company.SectorId.Value,
                CompanySize = company.CompanySizeId,
                EconomicActivity = company.EconomicActivityId,
                IsExternalRequest = company.IsExternalRequest,
                Url = company.Url,
                Phone = company.Phone,
                //IsActive = company.User.IsActive,
                Address = company.User.Address,
                AgreementId = company.AgreementId
            };
            return View(model);
        }

        /// <summary>
        /// Obtiene una lista de sectores
        /// </summary>
        /// <returns>Retorna una lista con el formato del select</returns>
        [HttpGet("listar-sectores")]
        public async Task<IActionResult> GetSectors()
        {
            var sectors = await _sectorService.GetAll();
            var result = sectors.Select(x => new
            {
                id = x.Id,
                text = x.Description
            }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// obtiene una lista de empresas que no son de requisito externo
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-empresas")]
        public async Task<IActionResult> GetCompanies(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            bool isExternalRequest = false;
            var result = await _companyService.GetCompaniesDatatable(sentParameters, isExternalRequest, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Agrega una empresa al sistema
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros de la empresa a agregar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("agregar-empresa")]
        public async Task<IActionResult> AddCompany(AddEditCompanyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("No se pudo agregar la empresa");
            }

            if (string.IsNullOrEmpty(model.Password))
                return BadRequest("La contraseña es obligatoria.");
            else if (model.Password != model.ConfirmedPassword)
                return BadRequest("Las contraseñas no coinciden");
            else if (model.Password.Length < 6)
                return BadRequest("La contraseña debe tener 6 caracteres como mínimo.");
            else
            {
                var passwordValidator = new PasswordValidator<ApplicationUser>();
                var passwordIsValid = passwordValidator.ValidateAsync(_userManager, new ApplicationUser(), model.Password).Result.Succeeded;
                if (!passwordIsValid)
                    return BadRequest("La contraseña debe contener al menos 1 letra mayúscula, 1 letra minúscula, 1 dígito y un caracter no alfanumérico.");
            }
            var anyByUsername = await _userService.AnyByUserName(model.UserName);
            if (anyByUsername)
                return BadRequest("El usuario especificado ya se encuentra registrado.");

            var anyByRuc = await _companyService.AnyByRUC(model.RUC);       
            if (anyByRuc)
                return BadRequest("El RUC ya se encuentra registrado.");

            var anyByEmail = await _userService.AnyByEmail(model.Email);
            if (anyByEmail)
                return BadRequest("El correo electrónico especificado ya se encuentra registrado.");

            var newApplicationUser = new ApplicationUser()
            {
                UserName = model.UserName,
                Email = model.Email,               
                Name = model.OrganizationName,
                FullName = model.OrganizationName.ToUpper(),
                IsActive = true,
                Address = model.Address
            };

            var identityResult = await _userManager.CreateAsync(newApplicationUser, model.Password);

            if (!identityResult.Succeeded)
                return BadRequest("Ocurrió un problema al registrar.");

            var Roles  = new List<string>()
            {
                CORE.Helpers.ConstantHelpers.ROLES.ENTERPRISE
            };

            await _userManager.AddToRolesAsync(newApplicationUser, Roles);

            var newCompany = new ENTITIES.Models.JobExchange.Company
            {
                CompanySizeId = model.CompanySize,
                CompanyTypeId = model.CompanyType,
                EconomicActivityId = model.EconomicActivity,
                Description = model.Description,                
                RUC = model.RUC,
                SectorId = model.Sector,
                Url = model.Url,
                UserId = newApplicationUser.Id,
                FormationTime = ConvertHelpers.DatepickerToUtcDateTime(model.FormationTime),
                Phone = model.Phone,
                IsExternalRequest = false               
            };

            if (model.AgreementId != null && model.AgreementId != Guid.Empty)
            {
                newCompany.AgreementId = model.AgreementId;
            }

            await _companyService.Insert(newCompany);
            SuccessToastMessage(ConstantHelpers.MESSAGES.SUCCESS.MESSAGE, ConstantHelpers.MESSAGES.SUCCESS.TITLE);            
            return Ok();
        }

        /// <summary>
        /// Edita una empresa
        /// </summary>
        /// <param name="model">Modelo de la empresa a editar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar-empresa")]
        public async Task<IActionResult> EditCompany(AddEditCompanyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("No se pudo editar");
            }
            var passwordIsValid = false;
            if (!string.IsNullOrEmpty(model.Password))
            {
                if (model.Password.Length < 6)
                    return BadRequest("La contraseña debe tener 6 caracteres como mínimo.");
                else
                {
                    var passwordValidator = new PasswordValidator<ApplicationUser>();
                    passwordIsValid = passwordValidator
                        .ValidateAsync(_userManager, new ApplicationUser(), model.Password).Result.Succeeded;
                    if (!passwordIsValid)
                        return BadRequest("La contraseña debe contener al menos 1 letra mayúscula, 1 letra minúscula, 1 dígito y un caracter no alfanumérico.");
                }
            }
            var anyByEmail = await _userService.AnyByUserName(model.Email,model.UserId);
            if (anyByEmail)
               return BadRequest("El correo electrónico especificado ya se encuentra registrado.");

            var anyByRuc = await _companyService.AnyByRUC(model.RUC , model.Id);
            if (anyByRuc)
                return BadRequest("El RUC ya se encuentra registrado.");
            if (!String.IsNullOrEmpty(model.Password) || !String.IsNullOrEmpty(model.ConfirmedPassword))
            {
                if (model.Password != model.ConfirmedPassword)
                {
                    return BadRequest("Las contraseñas no coinciden");
                }
            }

            var user = await _userService.Get(model.UserId);

            user.Email = model.Email;
            //user.IsActive = model.IsActive;
            user.Address = model.Address;
            var identityResult = await _userManager.UpdateAsync(user);
            if (!identityResult.Succeeded)
                return BadRequest("Ocurrió un error al guardar.");
            if (!String.IsNullOrEmpty(model.Password) && !String.IsNullOrEmpty(model.ConfirmedPassword))
            {
                if (passwordIsValid)
                    user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, model.Password);
            }

            await _userService.Update(user);

            var company = await _companyService.GetWithIncludes(model.Id);
            if (company == null)
                return BadRequest("No se pudo encontrar la empresa");

            company.User.Email = model.Email;
            company.CompanySizeId = model.CompanySize;
            company.CompanyTypeId = model.CompanyType;
            company.EconomicActivityId = model.EconomicActivity;
            company.Description = model.Description;
            company.User.Name = model.OrganizationName;
            company.RUC = model.RUC;
            company.SectorId = model.Sector;
            company.Url = model.Url;
            company.Phone = model.Phone;
            company.FormationTime = ConvertHelpers.DatepickerToUtcDateTime(model.FormationTime);
            if (model.AgreementId != null && model.AgreementId != Guid.Empty)
            {
                company.AgreementId = model.AgreementId;
            }

            await _companyService.Update(company);
            SuccessToastMessage(ConstantHelpers.MESSAGES.SUCCESS.MESSAGE, ConstantHelpers.MESSAGES.SUCCESS.TITLE);
            return Ok();
        }

        /// <summary>
        /// Obtiene los convenios en forma de select
        /// </summary>
        /// <returns>Retorna una lista de convenios para el select</returns>
        [HttpGet("obtener-convenios")]
        public async Task<IActionResult> Agreements()
        {
            var result = await _agreementService.GetAgreementsSelect2();
            return Ok(result);
        }

        /// <summary>
        /// Crea una nueva solicitud de empresa
        /// </summary>
        /// <param name="model">Modelo de la nueva empresa</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [AllowAnonymous]
        [HttpPost("solicitud-empresa")]
        public async Task<IActionResult> SaveCompanyRequest(AddEditCompanyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("No se pudo agregar la empresa");
            }
            if (string.IsNullOrEmpty(model.Password))
                return BadRequest("La contraseña es obligatoria.");
            else if (model.Password != model.ConfirmedPassword)
                return BadRequest("Las contraseñas no coinciden");
            else if (model.Password.Length < 6)
                return BadRequest("La contraseña debe tener 6 caracteres como mínimo.");
            else
            {
                var passwordValidator = new PasswordValidator<ApplicationUser>();
                var passwordIsValid = passwordValidator.ValidateAsync(_userManager, new ApplicationUser(), model.Password).Result.Succeeded;
                if (!passwordIsValid)
                    return BadRequest("La contraseña debe contener al menos 1 letra mayúscula, 1 letra minúscula, 1 dígito y un caracter no alfanumérico.");
            }
            var anyByUserName = await _userService.AnyByUserName(model.UserName);
            if (anyByUserName)
                return BadRequest("El usuario especificado ya se encuentra registrado.");

            var anyByRuc = await _companyService.AnyByRUC(model.RUC);
            if (anyByRuc)
                return BadRequest("El RUC ya se encuentra registrado.");

            var anyByEmail = await _userService.AnyByEmail(model.Email);
            if (anyByEmail)
                return BadRequest("El correo electrónico especificado ya se encuentra registrado.");

            var newApplicationUser = new ApplicationUser()
            {
                UserName = model.UserName,
                Email = model.Email,
                Name = model.OrganizationName,
                FullName = model.OrganizationName.ToUpper(),
                Address = model.Address
            };

            var identityResult = await _userManager.CreateAsync(newApplicationUser, model.Password);

            if (!identityResult.Succeeded)
                return BadRequest("Ocurrió un problema al registrar.");

            var newCompany = new ENTITIES.Models.JobExchange.Company
            {
                CompanySizeId = model.CompanySize,
                CompanyTypeId = model.CompanyType,
                EconomicActivityId = model.EconomicActivity,
                Description = model.Description,
                RUC = model.RUC,
                SectorId = model.Sector,
                Url = model.Url,
                UserId = newApplicationUser.Id,
                FormationTime = ConvertHelpers.DatepickerToUtcDateTime(model.FormationTime),
                Phone = model.Phone,
                IsExternalRequest = true
            };
            await _companyService.Insert(newCompany);
            return Ok();
        }


        [HttpGet("{id}/ofertas-laborales")]
        public async Task<IActionResult> CompanyJobOffers(Guid id)
        {
            var companyQuery = _companyService.GetQueryable();

            var company = await companyQuery
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    x.Id,
                    x.User.Name
                })
                .FirstOrDefaultAsync();

            if (company == null)
            {
                return RedirectToAction("Index");
            }

            ViewBag.CompanyId = company.Id;
            ViewBag.CompanyName = company.Name;


            return View();
        }

        [HttpGet("{id}/ofertas-laborales/get")]
        public async Task<IActionResult> _JobOfferList(int? page, Guid id)
        {
            var pageNumber = page ?? 1;
            var pageSize = 6;

            var query = _jobOfferService.GetAllIQueryable();
            var today = DateTime.UtcNow.ToDefaultTimeZone().Date;
            query = query.Where(x => x.CompanyId == id && x.Status == ConstantHelpers.JobOffer.Status.ACTIVE && x.EndDate.Date >= today);

            var result = query.OrderByDescending(x => x.CreatedAt)
               .Select(x => new JobOfferTemplate
               {
                   Id = x.Id,
                   Position = x.Position,
                   Company = x.Company.User.Name,
                   CompanyImage = string.IsNullOrEmpty(x.Company.User.Picture) ? "/images/demo/company.jpg" : "imagenes/" + x.Company.User.Picture,
                   PublishDate = x.CreatedAt.ToDefaultTimeZone().ToLongDateString(),
                   Salary = x.Salary,
                   Type = ConstantHelpers.JobOffer.Type.VALUES.ContainsKey(x.Type) ? ConstantHelpers.JobOffer.Type.VALUES[x.Type] : "-",
                   WorkType = ConstantHelpers.JobOffer.WorkType.VALUES.ContainsKey(x.WorkType) ?  ConstantHelpers.JobOffer.WorkType.VALUES[x.WorkType] : "-",
                   Functions = x.Functions,
                   EndDate = x.EndDate,
                   StartDate = x.StartDate,
                   Status = x.Status
               }).AsNoTracking();

            return PartialView(await PaginatedList<JobOfferTemplate>.CreateAsync(result, pageNumber, pageSize));
        }

    }
}
