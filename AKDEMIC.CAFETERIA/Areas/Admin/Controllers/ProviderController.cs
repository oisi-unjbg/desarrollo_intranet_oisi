using AKDEMIC.CAFETERIA.Areas.Admin.Models.Provider;
using AKDEMIC.CAFETERIA.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Management.Automation.Runspaces;
using System.Threading.Tasks;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.CAFETERIA_ADMIN)]
    [Area("Admin")]
    [Route("admin/proveedores")]
    public class ProviderController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IUserService _userService;
        private readonly IProviderService _providerService;
        private readonly IProviderSupplyService _providerSupplyService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly ICareerService _careerService;
        private readonly ISupplyService _supplyService;
        private readonly ISelect2Service _select2Service;
        //private readonly RoleManager<ApplicationRole> _roleManager;

        public ProviderController(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IDataTablesService dataTablesService,
            ISelect2Service select2Service,
            IUserService userService,
            IProviderService providerService,
            IProviderSupplyService providerSupplyService,
            IDepartmentService departmentService,
            IProvinceService provinceService,
            IDistrictService districtService,
            ISupplyService supplyService,
            ICareerService careerService
            ) : base(userManager, roleManager)
        {
            _select2Service = select2Service;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _dataTablesService = dataTablesService;
            _userService = userService;
            _careerService = careerService;
            _providerSupplyService = providerSupplyService;
            _providerService = providerService;
            _supplyService = supplyService;
        }
        [HttpGet]
        public IActionResult Index()
        {

            return View();
        }

        [Route("get")]
        public async Task<IActionResult> GetProviders(string search = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _providerService.GetProvidersDatatable(sentParameters, search);
            return Ok(result);
        }

        [HttpGet("registrar")]
        public IActionResult Add()
        {
            var model = new ProviderViewModel();
            return View(model);
        }

        [HttpPost("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id, ProviderViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var passwordIsValid = false;

            if (!string.IsNullOrEmpty(model.Password))
            {
                if (model.Password.Length < 6)
                    ModelState.AddModelError(nameof(model.Password), "La contraseña debe tener 6 caracteres como mínimo.");
                else
                {
                    var passwordValidator = new PasswordValidator<ApplicationUser>();
                    passwordIsValid = passwordValidator
                        .ValidateAsync(_userManager, new ApplicationUser(), model.Password).Result.Succeeded;
                    if (!passwordIsValid)
                        ModelState.AddModelError(nameof(model.Password),
                        "La contraseña debe contener al menos 1 letra mayúscula, 1 letra minúscula, 1 dígito y un caracter no alfanumérico.");
                }
            }
            if (model.Password != null)
            {
                if (model.ConfirmedPassword != null)
                {
                    if (model.ConfirmedPassword != model.Password)
                    {
                        return BadRequest("Confirmación de contraseña incorrecta");
                    }
                }
                else
                {
                    return BadRequest("Revisar la confirmación de contraseña");
                }
            }

            var provider = await _providerService.Get(id);
            var user = await _userService.Get(provider.UserId);

            var studentUsername = await _userService.GetByUserName(model.UserName);
            if (studentUsername != null && studentUsername.Id != user.Id)
                ModelState.AddModelError(nameof(model.UserName), "El usuario especificado ya se encuentra registrado.");

            if (await _providerService.ValidateProviderCode(provider.Id, model.Code.Trim()))
            {
                return BadRequest("El código del proveedor ya existe");
            }

            if (!ModelState.IsValid)
                return View(model);
            //return BadRequest(ModelState);

            FillApplicationUser(ref user, model);
            await _userService.Update(user);

            provider.Code = model.Code;
            provider.ScholarshipType = model.ScholarshipType;
            provider.Cost = model.Cost;
            provider.Group = model.Group;
            provider.CareerId = model.CareerId;
            provider.ContactName = model.ContactName;
            provider.PhoneContact = model.PhoneNumber;

            //provider. = model.PhoneNumber;
            //provider.Address = model.Address;

            await _providerService.Update(provider);

            if (passwordIsValid)
                user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, model.Password);

            SuccessToastMessage();
            return Ok();
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Add(ProviderViewModel model)
        {
            //role
            //await _roleManager.CreateAsync(new ApplicationRole { Name = ConstantHelpers.ROLES.CAFETERIA_PROVIDER });
            //await _roleManager.CreateAsync(new ApplicationRole { Name = ConstantHelpers.ROLES.CAFETERIA_WAREHOUSE });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrEmpty(model.Password))
                return BadRequest("La contraseña es obligatoria.");
            else if (model.Password.Length < 6)
                return BadRequest("La contraseña debe tener 6 caracteres como mínimo.");
            else
            {
                var passwordValidator = new PasswordValidator<ApplicationUser>();
                var passwordIsValid = passwordValidator.ValidateAsync(_userManager, new ApplicationUser(), model.Password).Result.Succeeded;
                if (!passwordIsValid)
                    return BadRequest("La contraseña debe contener al menos 1 letra mayúscula, 1 letra minúscula, 1 dígito y un caracter no alfanumérico.");
            }

            var studentUsername = await _userService.GetByUserName(model.UserName);
            if (studentUsername != null)
                return BadRequest("El usuario especificado ya se encuentra registrado.");
            if (await _providerService.ValidateProviderCode(null, model.Code.Trim()))
            {
                return BadRequest("El código del proveedor ya existe");
            }

            var user = new ApplicationUser();
            FillApplicationUser(ref user, model);
            await _userManager.CreateAsync(user, model.Password);

            await _roleManager.CreateAsync(new ApplicationRole { Name = ConstantHelpers.ROLES.CAFETERIA_PROVIDER });
            // Update user roles
            if (!await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.CAFETERIA_PROVIDER))
                await _userService.AddToRole(user, ConstantHelpers.ROLES.CAFETERIA_PROVIDER);

            await _providerService.Insert(new ENTITIES.Models.Cafeteria.Provider
            {
                UserId = user.Id,
                //User = user,
                //CareerId = model.CareerId,
                Code = model.Code,
                //Cost = model.Cost,
                //Group = model.Group,
                //ScholarshipType = model.ScholarshipType,
                ContactName = model.ContactName,
                PhoneContact = model.ContactPhoneNumber
            });

            SuccessToastMessage();
            return Ok();
        }
        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var provider = await _providerService.Get(id);
            var user = provider.User;

            var model = new ProviderViewModel();
            model.Id = provider.Id;
            model.Code = provider.Code;
            model.BusinessName = user.Name;
            model.Sex = user.Sex;
            model.Birthday = user.BirthDateString;
            model.CivilStatus = user.CivilStatus;
            model.DocumentType = user.DocumentType;
            model.Document = user.Document;
            model.Email = user.Email;
            model.DepartmentId = user.DepartmentId ?? user.DepartmentId;
            model.ProvinceId = user.ProvinceId ?? user.ProvinceId;
            model.DistrictId = user.DistrictId ?? user.DistrictId;
            model.PhoneNumber = user.PhoneNumber;
            model.ContactPhoneNumber = provider.PhoneContact;
            model.ContactName = provider.ContactName;

            //if (provider.CareerId.HasValue)
            //{
            //    model.CareerId = provider.CareerId;
            //}

            //model.ScholarshipType = provider.ScholarshipType;
            model.Address = user.Address;
            //model.Cost = provider.Cost;
            //model.Group = provider.Group;
            model.UserName = user.UserName;
            return View(model);
        }

        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var provider = await _providerService.Get(id);
            var user = provider.User;
            var rolesToRemove = await _userService.GetRoles(user);
            await _userService.RemoveFromRoles(user, rolesToRemove);

            await _userService.Delete(user);
            await _providerService.DeleteById(id);

            return Ok();
        }
        private void FillApplicationUser(ref ApplicationUser user, ProviderViewModel model)
        {
            user.UserName = model.UserName;
            if (model.DepartmentId.HasValue)
            {
                user.DepartmentId = model.DepartmentId.Value;
            }
            if (model.ProvinceId.HasValue)
            {
                user.ProvinceId = model.ProvinceId.Value;
            }
            if (model.DistrictId.HasValue)
            {
                user.DistrictId = model.DistrictId.Value;
            }
            user.FullName = model.BusinessName;
            user.Name = model.BusinessName;
            user.PaternalSurname = "";
            user.MaternalSurname = "";
            user.Sex = model.Sex;
            user.DocumentType = ConstantHelpers.DOCUMENT_TYPES.RUC;
            if (model.Birthday != null)
            {
                user.BirthDate = ConvertHelpers.DatepickerToUtcDateTime(model.Birthday);
            }

            user.CivilStatus = model.CivilStatus;
            user.DocumentType = model.DocumentType;
            user.Document = model.Document;
            user.Email = model.Email;
            user.Address = model.Address;
            user.PhoneNumber = model.PhoneNumber;
        }

        [HttpGet("insumos/{id}")]
        public IActionResult ProviderSupplies(Guid id)
        {
            ViewBag.ProviderId = id;
            return View();
        }

        [HttpGet("insumos/{id}/get")]
        public async Task<IActionResult> GetProviderSupplies(Guid id, string search = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _providerSupplyService.GetProviderSupplyDatatable(sentParameters, id, search);
            return Ok(result);
        }
        [HttpPost("insumos/delete/{providersupplyid}")]
        public async Task<IActionResult> DeleteProviderSuppy(Guid providersupplyid)
        {
            await _providerSupplyService.DeleteById(providersupplyid);
            return Ok();
        }
        [HttpGet("insumos/getall")]
        public async Task<IActionResult> GetAllSupplies(string q)
        {
            var parameters = _select2Service.GetRequestParameters();
            var result = await _supplyService.GetSuppliesSelect2(parameters, q);
            return Json(result);
        }
        [HttpPost("insumos/{id}/agregar/{supplyId}")]
        public async Task<IActionResult> AddProviderSupply(Guid id, Guid supplyId)
        {
            var providerSupply = new ProviderSupply()
            {
                SupplyId = supplyId,
                ProviderId = id,
            };

            if (await _providerSupplyService.Exists(providerSupply))
                return BadRequest("Ya existe este insumo para este proveedor");

            await _providerSupplyService.Insert(providerSupply);
            return Ok();
        }

        [HttpGet("obtener-departamentos")]
        public async Task<IActionResult> GetDepartments()
        {
            var result = await _departmentService.GetDepartmenstJson(null, null);
            return Ok(result);
        }

        [HttpGet("obtener-provincias/{departmentId}")]
        public async Task<IActionResult> GetProvince(Guid departmentId)
        {
            var result = await _provinceService.GetProvincesJson(departmentId, null);
            return Ok(result);
        }

        [HttpGet("obtener-distritos/{provinceId}")]
        public async Task<IActionResult> GetDistricts(Guid provinceId)
        {
            var result = await _districtService.GetDistrictsJson(provinceId, null);
            return Ok(result);
        }

        [HttpGet("obtener-carreras")]
        public async Task<IActionResult> GetCareers()
        {
            var result = await _careerService.GetCareersJson(null);
            return Ok(result);
        }
    }
}
