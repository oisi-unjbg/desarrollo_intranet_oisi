using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.JOBEXCHANGE.Areas.Company.ViewModels.ProfileViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.JobExchange;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using static AKDEMIC.JOBEXCHANGE.Areas.Company.ViewModels.ProfileViewModels.ChannelTypeViewModel;
using static AKDEMIC.JOBEXCHANGE.Areas.Company.ViewModels.ProfileViewModels.OfficeViewModel;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;

namespace AKDEMIC.JOBEXCHANGE.Areas.Company.Controllers
{
    [Authorize]
    [Area("Company")]
    [Route("empresa/perfil")]
    public class ProfileController : BaseController
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ICompanyService _companyService;
        private readonly ISectorService _sectorService;
        private readonly IChannelContactService _channelContactService;
        private readonly ISedeService _sedeService;
        private readonly IImageCompanyService _imageCompanyService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public ProfileController(UserManager<ApplicationUser> userManager,
            IWebHostEnvironment hostingEnvironment,
            IOptions<CloudStorageCredentials> storageCredentials,
            IUserService userService,
            ICompanyService companyService,
            ISectorService sectorService,
            ISedeService sedeService,
            IChannelContactService channelContactService,
            IImageCompanyService imageCompanyService
        ): base(userManager, userService)
        {
            _hostingEnvironment = hostingEnvironment;
            _storageCredentials = storageCredentials;
            _companyService = companyService;
            _sectorService = sectorService;
            _channelContactService = channelContactService;
            _sedeService = sedeService;
            _imageCompanyService = imageCompanyService;
        }

        /// <summary>
        /// Obtiene la vista del perfil de la empresa 
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userService.Get(userId);
            var enterprise = await _companyService.GetByUserId(userId);
            var model = new CompanyProfileViewModel()
            {
                FullName = (String.IsNullOrEmpty(enterprise.User.Name) ? "" : enterprise.User.Name),
                Description = (String.IsNullOrEmpty(enterprise.Description) ? "Aún no ha agregado ninguna información para esta sección" : enterprise.Description),
                UserId = user.Id,
                RUC = enterprise.RUC,
                FormationTime = enterprise.FormationTime.ToLocalDateFormat(),
                Phone = enterprise.Phone,
                Sector = enterprise.Sector.Description,
                SectorId = enterprise.SectorId.Value,
                EnterpriseSizeId = enterprise.CompanySizeId,
                EnterpriseTypeId = enterprise.CompanyTypeId,
                EnterpriseSize = enterprise.CompanySize.Name,
                EconomicActivity = enterprise.EconomicActivity.Name,
                EnterpriseType = enterprise.CompanyType.Name,
                ImagePath = (String.IsNullOrEmpty(user.Picture) ? $@"\images\demo\company.jpg" : "/imagenes/" + user.Picture)
            };

            return View(model);
        }

        /// <summary>
        /// Obtiene la informacion de la empresa logeada
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-informacion-basica")]
        public async Task<IActionResult> GetCompanyInformation()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userService.Get(userId);
            var enterprise = await _companyService.GetByUserId(userId);
            var model = new CompanyProfileViewModel()
            {
                FullName = (String.IsNullOrEmpty(enterprise.User.Name) ? "" : enterprise.User.Name),
                RUC = enterprise.RUC,
                FormationTime = enterprise.FormationTime.ToLocalDateFormat(),
                Phone = enterprise.Phone,
                SectorId = enterprise.SectorId.Value,
                EnterpriseSizeId = enterprise.CompanySizeId,
                EnterpriseTypeId = enterprise.CompanyTypeId,
                EconomicActivityId = enterprise.EconomicActivityId
            };
            return Ok(model);
        }

        /// <summary>
        /// Obtiene una lista de los distintos tipos de empresas
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("listar-tipos-empresas")]
        public IActionResult GetEnterpriseTypes()
        {
            var result = AKDEMIC.JOBEXCHANGE.Helpers.ConstantHelpers.COMPANIES.TYPES.VALUES.Select(x => new
            {
                id = x.Key,
                text = x.Value
            }).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de los tamaños de empresas
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("listar-tamano-empresas")]
        public IActionResult GetEnterprisesSizes()
        {
            var result = AKDEMIC.JOBEXCHANGE.Helpers.ConstantHelpers.COMPANIES.SIZES.VALUES.Select(x => new
            {
                id = x.Key,
                text = x.Value
            }).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Guarda la informacion del perfil de una empresa
        /// </summary>
        /// <param name="model">Modelo que contiene la informacion del perfil</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar-informacion-basica")]
        public async Task<IActionResult> GetEnterprisesSizes(CompanyProfileViewModel model)
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userService.Get(userId);
            var enterprise = await _companyService.GetByUserId(userId);

            //if (await _context.Companies.Include(x=>x.User).AnyAsync(x => x.Id != enterprise.Id && x.User.Name == model.FullName))
            if(await _companyService.AnyCompanyExistByName(enterprise.Id,model.FullName))
            {
                return BadRequest("El nombre de la empresa ingresado ya está registrado");
            }
            if (model.RUC.Length > 11)
            {
                return BadRequest("RUC inválido");
            }
            if (await _companyService.AnyByRUC(model.RUC , enterprise.Id))
            {
                return BadRequest("El RUC ingresado ya se encuentra registrado");
            }

            try
            {

                user.Name = model.FullName;
                enterprise.RUC = model.RUC;
                enterprise.FormationTime = ConvertHelpers.DatepickerToUtcDateTime(model.FormationTime);
                enterprise.Phone = model.Phone;
                enterprise.CompanySizeId = model.EnterpriseSizeId;
                enterprise.CompanyTypeId = model.EnterpriseTypeId;
                enterprise.EconomicActivityId = model.EconomicActivityId;
                enterprise.SectorId = model.SectorId;
                //await _context.SaveChangesAsync();
                await _companyService.Update(enterprise);
                var enterpriseModified = await _companyService.GetByUserId(user.Id);
                var modelToSend = new CompanyProfileViewModel()
                {
                    FullName = (String.IsNullOrEmpty(enterpriseModified.User.Name) ? "" : enterpriseModified.User.Name),
                    RUC = enterpriseModified.RUC,
                    FormationTime = enterpriseModified.FormationTime.ToLocalDateFormat(),
                    Phone = enterpriseModified.Phone,
                    Sector = enterpriseModified.Sector.Description,
                    EnterpriseSize = enterpriseModified.CompanySize.Name,
                    EnterpriseType = enterpriseModified.CompanyType.Name,
                    EconomicActivity = enterpriseModified.EconomicActivity.Name,

                };
                return Ok(modelToSend);
            }
            catch (Exception)
            {
                return BadRequest("No se pudo guardar la información");

            }

        }
        /// <summary>
        /// Obtiene una lista de sectores, o el sector en caso se especifique en el identificador
        /// </summary>
        /// <param name="sectorId">Identificador del sector</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("listar-sectores/{sectorId?}")]
        public async Task<IActionResult> GetSectors(Guid? sectorId)
        {
            var result = await _sectorService.GetSectorsSelect2(sectorId);

            return Ok(result);
        }

        /// <summary>
        /// Guarda la imagen de perfil de la empresa
        /// </summary>
        /// <param name="model">Modelo que contiene la imagen</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("cambiar-imagen")]
        public async Task<IActionResult> SaveImage(CompanyProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Formato inválido para la subida de archivo");
            }
            if (model.Picture.Length > (ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC * 2 / 20))
            {
                return BadRequest($"El tamaño del archivo '{model.Picture.FileName}' excede el límite de 2MB");
            }      
            var userId = _userManager.GetUserId(User);
            var user = await _userService.Get(userId);
            if (model.Picture != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                if (!string.IsNullOrEmpty(user.Picture))
                    await storage.TryDelete(user.Picture, ConstantHelpers.CONTAINER_NAMES.COMPANY);
                user.Picture = await storage.UploadFile(model.Picture.OpenReadStream(),
                    ConstantHelpers.CONTAINER_NAMES.COMPANY, Path.GetExtension(model.Picture.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
                await _userService.Update(user);
                //await _context.SaveChangesAsync();
                return Ok("/imagenes/"+user.Picture);
            }
            else
            {
                return BadRequest("Ocurrión un problema");
            }


        }

        /// <summary>
        /// Guarda la descripcion de la empresa
        /// </summary>
        /// <param name="model">Modelo que contiene la descripcion de la empresa</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("cambiar-descripcion")]
        public async Task<IActionResult> SaveCompanyDescription(CompanyProfileViewModel model)
        {
            var userId = _userManager.GetUserId(User);
            var company = await _companyService.GetCompanyByUserId(userId);

            if (company == null)
                return BadRequest("Sucedio un error");
            company.Description = model.Description;
            await _companyService.Update(company);
            return Ok(company.Description);
        }

        /// <summary>
        /// Obtiene la descripcion de la empresa
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-descripcion")]
        public async Task<IActionResult> GetCompanyDescription()
        {
            var userId = _userManager.GetUserId(User);
            var company = await _companyService.GetCompanyByUserId(userId);
            if (company == null)
                return BadRequest("Sucedio un error");
            return Ok(company.Description);
        }

        /// <summary>
        /// Obtiene la lista de canales de informacion de la empresa
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-lista-canales-informacion")]
        public async Task<IActionResult> GetTypeChannels()
        {
            var userId = _userManager.GetUserId(User);
            var company = await _companyService.GetCompanyByUserId(userId);
            if (company == null)
                return BadRequest("Sucedio un error");
            var result = await _channelContactService.GetSelect2TypeChannels(company.Id);
            return Ok(result);

        }

        /// <summary>
        /// Guarda la informacion de la lista de canales
        /// </summary>
        /// <param name="model">Modelo que contiene los tipos de canales</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar-lista-canales-informacion")]
        public async Task<IActionResult> SaveTypeChannels(TypeChannelViewModel model)
        {
            var userId = _userManager.GetUserId(User);
            var company = await _companyService.GetCompanyByUserId(userId);
            if (company == null)
                return BadRequest("Sucedio un error");
            var LstToAddChannelContacts = new List<ChannelContact>();

            var lstCompanyChannelContacts = await _channelContactService.GetTypeChannelsByCompany(company.Id);
            if (lstCompanyChannelContacts.Count() > 0)
            {
                await _channelContactService.DeleteRange(lstCompanyChannelContacts);
            }

            if (model.ListRendered != null)
            {
                try
                {
                    foreach (var item in model.ListRendered)
                    {
                        var channelTypeInformation = new ChannelContact();
                        channelTypeInformation.Channel = item.Channel;
                        channelTypeInformation.Description = item.Description;
                        channelTypeInformation.CompanyId = company.Id;
                        LstToAddChannelContacts.Add(channelTypeInformation);
                        //await _context.ChannelContacts.AddAsync(channelTypeInformation);
                    }

                    //await _context.SaveChangesAsync();
                    await _channelContactService.InsertRange(LstToAddChannelContacts);
                    var lstPostRequest = await _channelContactService.GetSelect2TypeChannels(company.Id);
                    return Ok(lstPostRequest);
                }
                catch (Exception e)
                {
                    return BadRequest(e.Message);
                }
            }
            else
            {
                return Ok();
            }

        }

        /// <summary>
        /// Obtiene una lista de sedes
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-lista-sedes")]
        public async Task<IActionResult> GetTOffices()
        {
            var userId = _userManager.GetUserId(User);
            var result = await _sedeService.GetSedesByUser(userId);
            return Ok(result);
        }

        /// <summary>
        /// Guarda las sedes/oficinas
        /// </summary>
        /// <param name="model">Modelo que contiene la lista de sedes</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar-sedes")]
        public async Task<IActionResult> SaveOffices(LstOfficeViewModel model)
        {
            var userId = _userManager.GetUserId(User);
            var company = await _companyService.GetCompanyByUserId(userId);

            if (company == null)
                return BadRequest("Sucedio un error");

            var LstToSedes = new List<Sede>();

            var lstCompanyOffices = await _sedeService.GetListSedesByCompany(company.Id);

            if (lstCompanyOffices.Count() > 0)
            {
                await _sedeService.DeleteRange(lstCompanyOffices);
            }

            if (model.ListRendered != null)
            {
                try
                {
                    foreach (var item in model.ListRendered)
                    {
                        var officeInformation = new Sede();
                        officeInformation.Name = item.Description;
                        officeInformation.Description = item.Address;
                        officeInformation.DistrictId = item.DistrictId;
                        officeInformation.CompanyId = company.Id;
                        LstToSedes.Add(officeInformation);
                    }
                    await _sedeService.InsertRange(LstToSedes);
                    var lstPostRequest = await _sedeService.GetSedesByCompany(company.Id);
                    return Ok(lstPostRequest);
                }
                catch (Exception e)
                {
                    return BadRequest(e.Message);
                }
            }
            else
            {
                return Ok();
            }

        }

        /// <summary>
        /// Guarda las imagenes de la empresa
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar-imagenes-empresa")]
        public async Task<IActionResult> SaveCompanyImages()
        {
            var storage = new CloudStorageService(_storageCredentials);
            var userId = _userManager.GetUserId(User);
            var company = await _companyService.GetCompanyByUserId(userId);

            if (company == null)
                return BadRequest("Sucedio un error");
            var lstImageCompaniesToAdd = new List<ImageCompany>();


            IFormFileCollection files = Request.Form.Files;
            try
            {

                for (int i = 0; i < files.Count; i++)
                {
                    string extension = Path.GetExtension(files[i].FileName);
                    string filename = $"{Guid.NewGuid().ToString()}{extension}";
                    var entity = new ImageCompany();
                    entity.CompanyId = company.Id;
                    entity.Picture = await storage.UploadFile(files[i].OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.COMPANY_IMAGES, filename, ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
                    lstImageCompaniesToAdd.Add(entity);
                    //await _context.ImageCompanies.AddAsync(entity);
                }
                await _imageCompanyService.InsertRange(lstImageCompaniesToAdd);

                var result = await _imageCompanyService.GetImageCompanies(company.Id);
                return Ok(result);
            }
            catch (Exception e)
            {

                return BadRequest("Sucedio un error");
            }
        }

        /// <summary>
        /// Obtiene una lista de imagenes de una empresa
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-lista-imagenes-empresa")]
        public async Task<IActionResult> GetCompanyImages()
        {
            var userId = _userManager.GetUserId(User);
            var company = await _companyService.GetCompanyByUserId(userId);
            if (company == null)
                return BadRequest("Sucedio un error");
            var result = await _imageCompanyService.GetImageCompanies(company.Id);
            return Ok(result);

        }

        /// <summary>
        /// Elimina la imagen de una empresa
        /// </summary>
        /// <param name="id">Identificador de la imagen</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar-imagen-empresa/{id}")]
        public async Task<IActionResult> DeleteCompanyImage(Guid id) {

            var companyimage = await _imageCompanyService.GetFirstOrDefaultById(id);
            if (companyimage == null)
            {
                return BadRequest("No se pudo borrar la imagen");
            }
            await _imageCompanyService.Delete(companyimage);
            return Ok();
        }

        /// <summary>
        /// Edita la contraseña de una empresa
        /// </summary>
        /// <param name="model">Contiene el modelo de la contraseña a editar del usuario</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar-contrasena")]
        public async Task<IActionResult> EditPassword(PassEditViewModel model)
        {
            if (String.IsNullOrEmpty(model.Password) || String.IsNullOrEmpty(model.NewPassword) || String.IsNullOrEmpty(model.ConfirmedPassword))
            {
                return BadRequest("Todos los campos son requeridos");
            }

            var userId = _userManager.GetUserId(User);
            var user = await _userService.Get(userId);
            if (await _userManager.CheckPasswordAsync(user, model.Password))
            {

                if (model.Password == model.NewPassword)
                {
                    return BadRequest("La nueva contraseña no puede ser igual a la anterior");
                }
                else
                {
                    if (string.IsNullOrEmpty(model.NewPassword))
                        return BadRequest("La contraseña es obligatoria");
                    else if (model.NewPassword.Length < 6)
                        return BadRequest("La contraseña debe tener 6 caracteres como mínimo.");
                    else
                    {
                        var passwordValidator = new PasswordValidator<ApplicationUser>();
                        var passwordIsValid = passwordValidator.ValidateAsync(_userManager, new ApplicationUser(), model.NewPassword).Result.Succeeded;
                        if (!passwordIsValid)
                        {
                            return BadRequest("La contraseña debe contener al menos 1 letra mayúscula, 1 letra minúscula, 1 dígito y un caracter no alfanumérico.");
                        }
                        if (model.NewPassword != model.ConfirmedPassword)
                        {
                            return BadRequest("La nueva contraseña no coincide con la confirmación de la misma");
                        }
                        else
                        {
                            if (passwordIsValid)
                                user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, model.NewPassword);
                            //await _context.SaveChangesAsync()
                            await _userService.Update(user);
                            return Ok();

                        }
                    }
                }
            }
            else
            {
                return BadRequest("La contraseña ingresada es incorrecta");
            }
        }
    }
}
