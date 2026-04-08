using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENROLLMENT.Areas.Admission.Models.PostulantViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Enrollment;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using AKDEMIC.CORE.Options;
using Microsoft.AspNetCore.Identity;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;

namespace AKDEMIC.ENROLLMENT.Areas.Admission.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Admission")]
    [Route("admision/postulantes")]
    public class PostulantController : BaseController
    {
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IPostulantService _postulantService;
        private readonly ICampusCareerService _campusCareerService;
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly ICareerService _careerService;
        private readonly IAdmissionTypeService _admissionTypeService;
        public PostulantController(UserManager<ApplicationUser> userManager, IConverter dinkConverter, IViewRenderService viewRenderService,
            IWebHostEnvironment environment, IOptions<CloudStorageCredentials> storageCredentials,
            IDataTablesService dataTablesService,
            IPostulantService postulantService,
            ICampusCareerService campusCareerService,
            IApplicationTermService applicationTermService,
            ICountryService countryService,
            IDepartmentService departmentService,
            IProvinceService provinceService,
            IDistrictService districtService,
            ICareerService careerService,
            IAdmissionTypeService admissionTypeService,
            ITermService termService) : base(userManager, termService, dataTablesService, applicationTermService)
        {
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _hostingEnvironment = environment;
            _storageCredentials = storageCredentials;
            _postulantService = postulantService;
            _campusCareerService = campusCareerService;
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _careerService = careerService;
            _admissionTypeService = admissionTypeService;
        }
        /// <summary>
        /// Retorna la vista inicial de la gestión
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista completa de postulantes de un periodo de admisión y según los filtros del usuario
        /// </summary>
        /// <param name="term">Id del proceso de admisión</param>
        /// <param name="search">Término a filtrar en postulantes</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <returns>Objeto con lista de postulantes</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid term, string search, Guid faculty, Guid career)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _postulantService.GetPostulantDatatable(sentParameters, term, faculty, career, search);

            return Ok(result);
        }
        /// <summary>
        /// Retorna la vista de acceso público para la inscripción de un nuevo postulante
        /// </summary>
        /// <returns>Vista del formulario de inscripción</returns>
        [AllowAnonymous]
        [HttpGet("inscripcion")]
        public async Task<IActionResult> Inscription()
        {
            var currentTerm = await GetActiveApplicationTerm();

            if (currentTerm == null || DateTime.UtcNow.Date < currentTerm.InscriptionStartDate.Date || currentTerm.InscriptionEndDate.Date <= DateTime.UtcNow.Date)
            {
                return View("InscriptionError", "No se encuentro dentro del rango de fechas para las inscripciones de admisión");
            }

            var model = new InscriptionViewModel()
            {
                ApplicationTerm = currentTerm.Term.Name
            };

            return View(model);
        }
        /// <summary>
        /// Método para registrar un postulante con toda su información.
        /// </summary>
        /// <param name="model">Objeto con los datos del Postulante</param>
        /// <returns>Vista de inscripción satisfactoria</returns>
        [AllowAnonymous]
        [HttpPost("inscripcion")]
        public async Task<IActionResult> Inscription(InscriptionViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                var applicationTermId = await GetActiveApplicationTermId();
                if (!applicationTermId.HasValue)
                {
                    ModelState.AddModelError(nameof(model.ApplicationTerm), "No existe periodo de admisión activo");
                    return View(model);
                }
                if (model.CampusId == Guid.Empty)
                {
                    ModelState.AddModelError(nameof(model.CareerId), "Id de Sede inválida");
                    return View(model);
                }
                if (model.CareerId == Guid.Empty)
                {
                    ModelState.AddModelError(nameof(model.CareerId), "Id de Escuela inválida");
                    return View(model);
                }
                var campusCareer = await _campusCareerService.GetCampusByIdAndCareer(model.CareerId, model.CampusId);
                if (campusCareer == null)
                {
                    ModelState.AddModelError(nameof(model.CareerId), "No existe la escuela en la sede seleccionada");
                    return View(model);
                }
                var postulant = new Postulant();

                var applicationTerm = await _applicationTermService.GetWithTerm(applicationTermId.Value);

                var userCodePrefix = $"P{applicationTerm.Term.Year}{applicationTerm.Term.Number}";
                var usersWithCodeExist = await _postulantService.GetUserWithCodeExist(userCodePrefix);
                var userCodeSufix = usersWithCodeExist == null ? 1 : int.Parse(usersWithCodeExist.Substring(usersWithCodeExist.Length - 5)) + 1;
                postulant.Code = userCodePrefix + userCodeSufix.ToString().PadLeft(5, '0');
                //await _postulantService.InsertPostulant(postulant);
                await InsertPostulant(postulant, model);
                return View("SuccessInscription", model);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// Retorna la vista de administrador para editar la información de un postulante
        /// </summary>
        /// <param name="id">Id del postulante</param>
        /// <returns>Vista de edición de postulante</returns>
        [HttpGet("{id}/editar")]
        public async Task<IActionResult> EditPostulant(Guid id)
        {
            var postulant = await _postulantService.GetWithData(id);

            var model = new InscriptionViewModel
            {
                Id = postulant.Id,
                Name = postulant.Name,
                PaternalLastName = postulant.PaternalSurname,
                MaternalLastName = postulant.MaternalSurname,
                DNI = postulant.Document,
                NationalityCountryCode = postulant.NationalityCountry.Code,
                MaritalStatus = postulant.MaritalStatus,
                BirthDate = postulant.BirthDate.ToLocalDateFormat(),
                Sex = postulant.Sex,
                Childrens = postulant.Childrens,
                BirthCountryCode = postulant.BirthCountry.Code,
                BirthDepartmentId = postulant.BirthDepartmentId,
                BirthProvinceId = postulant.BirthProvinceId,
                BirthDistrictId = postulant.BirthDistrictId,
                DepartmentId = postulant.DepartmentId,
                ProvinceId = postulant.ProvinceId,
                DistrictId = postulant.DistrictId,
                Address = postulant.Address,
                Email = postulant.Email,
                Phone1 = postulant.Phone1,
                Phone2 = postulant.Phone2,
                WorkingCurrently = postulant.WorkingCurrently,
                Occupation = postulant.Occupation,
                Business = postulant.Business,
                EmploymentStatus = postulant.EmploymentStatus,
                Representative = postulant.Representative,
                RepresentativeName = postulant.RepresentativeName,
                RepresentativeOccupation = postulant.RepresentativeOcupation,
                RepresentativePhone = postulant.RepresentativePhone,
                RepresentativeEmail = postulant.RepresentativeEmail,
                RepresentativeBusiness = postulant.RepresentativeBusiness,
                RepresentativeRelation = postulant.RepresentativeRelation,
                SecondaryEducationType = postulant.SecondaryEducationType,
                SecondaryEducationTypeOther = postulant.SecondaryEducationTypeOther,
                SecondaryEducationFinished = postulant.SecondaryEducationFinished,
                SecondaryEducationFinishedOther = postulant.SecondaryEducationFinishedOther,
                SecondaryEducationName = postulant.SecondaryEducationName,
                SecondaryEducationAddress = postulant.SecondaryEducationAddress,
                SecondaryEducationDepartmentId = postulant.SecondaryEducationDepartmentId,
                SecondaryEducationProvinceId = postulant.SecondaryEducationProvinceId,
                SecondaryEducationDistrictId = postulant.SecondaryEducationDistrictId,
                SecondaryEducationStarts = postulant.SecondaryEducationStarts.ToLocalDateFormat(),
                SecondaryEducationEnds = (postulant.SecondaryEducationEnds != null) ? postulant.SecondaryEducationEnds.Value.ToLocalDateFormat() : "",
                HasOtherSuperiorEducation = postulant.HasOtherSuperiorEducation,
                SuperiorEducationInstitution1 = postulant.SuperiorEducationInstitution1,
                SuperiorEducationCareer1 = postulant.SuperiorEducationCareer1,
                SuperiorEducationFinished1 = postulant.SuperiorEducationFinished1,
                SuperiorEducationStarts1 = postulant.SuperiorEducationStarts1.ToLocalDateFormat(),
                SuperiorEducationEnds1 = (postulant.SuperiorEducationEnds1 != null) ? postulant.SuperiorEducationEnds1.Value.ToLocalDateFormat() : "",
                SuperiorEducationObtainedDegree1 = postulant.SuperiorEducationObtainedDegree1,
                HasTwoSuperiorEducations = postulant.HasTwoSuperiorEducations,
                SuperiorEducationInstitution2 = postulant.SuperiorEducationInstitution1,
                SuperiorEducationCareer2 = postulant.SuperiorEducationCareer1,
                SuperiorEducationFinished2 = postulant.SuperiorEducationFinished1,
                SuperiorEducationStarts2 = postulant.SuperiorEducationStarts1.ToLocalDateFormat(),
                SuperiorEducationEnds2 = (postulant.SuperiorEducationEnds2 != null) ? postulant.SuperiorEducationEnds2.Value.ToLocalDateFormat() : "",
                SuperiorEducationObtainedDegree2 = postulant.SuperiorEducationObtainedDegree1,
                BroadcastMedium = postulant.BroadcastMedium,
                BroadcastMediumOther = postulant.BroadcastMediumOther,
                CampusId = postulant.CampusId,
                CareerId = postulant.CareerId,
                PostulationTypeId = postulant.AdmissionTypeId,
                PictureUrl = postulant.Picture
            };

            return View(model);
        }
        /// <summary>
        /// Método para confirmar la edición de un postulante con los nuevos datos del usuario
        /// </summary>
        /// <param name="id">Id del postulante</param>
        /// <param name="model">Parámetros actualizados del postulante</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{id}/editar")]
        public async Task<IActionResult> EditPostulant(Guid id, InscriptionViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var applicationTermId = await GetActiveApplicationTermId();
                if (!applicationTermId.HasValue)
                {
                    ModelState.AddModelError(nameof(model.ApplicationTerm), "No existe periodo de admisión activo.");
                    return View(ModelState);
                }
                if (model.CampusId == Guid.Empty)
                {
                    ModelState.AddModelError(nameof(model.CareerId), "Id de Sede inválida");
                    return View(model);
                }
                if (model.CareerId == Guid.Empty)
                {
                    ModelState.AddModelError(nameof(model.CareerId), "Id de Escuela inválida");
                    return View(model);
                }
                var campusCareer = await _campusCareerService.GetCampusByIdAndCareer(model.CareerId, model.CampusId);
                if (campusCareer == null)
                {
                    ModelState.AddModelError(nameof(model.CareerId), "No existe la escuela en la sede seleccionada");
                    return View(model);
                }
                var postulant = await _postulantService.GetPostulantById(id);
                await SavePostulant(postulant, model);
                return Ok();
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// Método privado para la inserción de un nuevo postulante en la base de datos
        /// </summary>
        /// <param name="postulant">Nueva entidad postulante</param>
        /// <param name="model">Objeto con la información del postulante</param>
        private async Task InsertPostulant(Postulant postulant, InscriptionViewModel model)
        {
            /* General Information */
            postulant.Name = model.Name;
            postulant.PaternalSurname = model.PaternalLastName;
            postulant.MaternalSurname = model.MaternalLastName;
            postulant.Document = model.DNI;
            postulant.Sex = model.Sex;
            postulant.NationalityCountryId = await _countryService.GetGuidByCode(model.NationalityCountryCode);
            postulant.MaritalStatus = model.MaritalStatus;
            postulant.BirthDate = ConvertHelpers.DatepickerToUtcDateTime(model.BirthDate);
            postulant.Childrens = model.Childrens;

            /* Birth Place */
            postulant.BirthCountryId = await _countryService.GetGuidByCode(model.BirthCountryCode);
            if (model.BirthCountryCode.Equals("PE"))
            {
                postulant.BirthDepartmentId = model.BirthDepartmentId;
                postulant.BirthProvinceId = model.BirthProvinceId;
                postulant.BirthDistrictId = model.BirthDistrictId;
            }

            /* Address */
            postulant.DepartmentId = model.DepartmentId;
            postulant.ProvinceId = model.ProvinceId;
            postulant.DistrictId = model.DistrictId;
            postulant.Address = model.Address;

            /* Contact Information */
            postulant.Email = model.Email;
            postulant.Phone1 = model.Phone1;
            postulant.Phone2 = model.Phone2;

            /* Job */
            postulant.WorkingCurrently = model.WorkingCurrently;
            if (model.WorkingCurrently)
            {
                postulant.Occupation = model.Occupation;
                postulant.EmploymentStatus = model.EmploymentStatus;
                postulant.Business = model.Business;
            }

            /* Representative */
            postulant.Representative = model.Representative;
            if (postulant.Representative != ConstantHelpers.REPRESENTATIVE_TYPE.NONE)
            {
                postulant.RepresentativeName = model.RepresentativeName;
                postulant.RepresentativeOcupation = model.RepresentativeOccupation;
                postulant.RepresentativePhone = model.RepresentativePhone;
                postulant.RepresentativeEmail = model.RepresentativeEmail;
                postulant.RepresentativeBusiness = model.RepresentativeBusiness;
                postulant.RepresentativeRelation = (postulant.Representative == ConstantHelpers.REPRESENTATIVE_TYPE.OTHER) ? model.RepresentativeRelation
                    : EnumHelpers.GetDescription((ConstantHelpers.RepresentativeType)postulant.Representative);
            }

            /* Secondary Education */
            postulant.SecondaryEducationType = model.SecondaryEducationType;
            postulant.SecondaryEducationTypeOther = (model.SecondaryEducationType == ConstantHelpers.SECONDARY_EDUCATION_TYPE.OTHER) ? "" : model.SecondaryEducationTypeOther;
            postulant.SecondaryEducationFinished = model.SecondaryEducationFinished;
            postulant.SecondaryEducationFinishedOther = (model.SecondaryEducationFinished == ConstantHelpers.FINISHED_SECONDARY_EDUCATION.ANOTHER_CASE) ? "" : model.SecondaryEducationFinishedOther;
            postulant.SecondaryEducationName = model.SecondaryEducationName;
            postulant.SecondaryEducationAddress = model.SecondaryEducationAddress;
            postulant.SecondaryEducationDepartmentId = model.SecondaryEducationDepartmentId;
            postulant.SecondaryEducationProvinceId = model.SecondaryEducationProvinceId;
            postulant.SecondaryEducationDistrictId = model.SecondaryEducationDistrictId;
            postulant.SecondaryEducationStarts = ConvertHelpers.DatepickerToUtcDateTime(model.SecondaryEducationStarts);
            if (postulant.SecondaryEducationFinished == ConstantHelpers.FINISHED_SECONDARY_EDUCATION.YES)
                postulant.SecondaryEducationEnds = ConvertHelpers.DatepickerToUtcDateTime(model.SecondaryEducationEnds);

            /* Studies */
            postulant.HasOtherSuperiorEducation = model.HasOtherSuperiorEducation;
            if (model.HasOtherSuperiorEducation)
            {
                postulant.SuperiorEducationInstitution1 = model.SuperiorEducationInstitution1;
                postulant.SuperiorEducationCareer1 = model.SuperiorEducationCareer1;
                postulant.SuperiorEducationFinished1 = model.SuperiorEducationFinished1;
                postulant.SuperiorEducationStarts1 = ConvertHelpers.DatepickerToUtcDateTime(model.SuperiorEducationStarts1);
                postulant.SuperiorEducationObtainedDegree1 = model.SuperiorEducationObtainedDegree1;
                if (model.SuperiorEducationFinished1)
                    postulant.SuperiorEducationEnds1 = ConvertHelpers.DatepickerToUtcDateTime(model.SuperiorEducationEnds1);

                if (model.HasTwoSuperiorEducations)
                {
                    postulant.SuperiorEducationInstitution2 = model.SuperiorEducationInstitution2;
                    postulant.SuperiorEducationCareer2 = model.SuperiorEducationCareer2;
                    postulant.SuperiorEducationFinished2 = model.SuperiorEducationFinished2;
                    postulant.SuperiorEducationStarts2 = ConvertHelpers.DatepickerToUtcDateTime(model.SuperiorEducationStarts2);
                    postulant.SuperiorEducationObtainedDegree2 = model.SuperiorEducationObtainedDegree2;
                    if (model.SuperiorEducationFinished2)
                        postulant.SuperiorEducationEnds2 = ConvertHelpers.DatepickerToUtcDateTime(model.SuperiorEducationEnds2);
                }
            }

            /* Admission */
            postulant.BroadcastMedium = model.BroadcastMedium;
            postulant.BroadcastMediumOther = (model.BroadcastMedium == ConstantHelpers.BROADCAST_MEDIUM.OTHER) ? "" : model.BroadcastMediumOther;
            postulant.CampusId = model.CampusId;
            postulant.CareerId = model.CareerId;
            postulant.AdmissionTypeId = model.PostulationTypeId;
            postulant.ApplicationTermId = (await GetActiveApplicationTermId()).Value;
            postulant.RegisterDate = DateTime.UtcNow;

            // Upload Picture
            if (model.Picture != null)
            {
                var storage = new CloudStorageService(_storageCredentials);

                if (!string.IsNullOrEmpty(postulant.Picture))
                    await storage.TryDelete(postulant.Picture, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE);

                postulant.Picture = await storage.UploadFile(model.Picture.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE,
                    Path.GetExtension(model.Picture.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ENROLLMENT);
            }

            await _postulantService.InsertPostulant(postulant);
        }
        /// <summary>
        /// Métoodo privado para guardar los datos actualizados de un postulante
        /// </summary>
        /// <param name="postulant">Entidad del postulante</param>
        /// <param name="model">Objeto los parámetros del postulante actualizados</param>
        private async Task SavePostulant(Postulant postulant, InscriptionViewModel model)
        {
            /* General Information */
            postulant.Name = model.Name;
            postulant.PaternalSurname = model.PaternalLastName;
            postulant.MaternalSurname = model.MaternalLastName;
            postulant.Document = model.DNI;
            postulant.Sex = model.Sex;
            postulant.NationalityCountryId = await _countryService.GetGuidByCode(model.NationalityCountryCode);
            postulant.MaritalStatus = model.MaritalStatus;
            postulant.BirthDate = ConvertHelpers.DatepickerToUtcDateTime(model.BirthDate);
            postulant.Childrens = model.Childrens;

            /* Birth Place */
            postulant.BirthCountryId = await _countryService.GetGuidByCode(model.BirthCountryCode);
            if (model.BirthCountryCode.Equals("PE"))
            {
                postulant.BirthDepartmentId = model.BirthDepartmentId;
                postulant.BirthProvinceId = model.BirthProvinceId;
                postulant.BirthDistrictId = model.BirthDistrictId;
            }

            /* Address */
            postulant.DepartmentId = model.DepartmentId;
            postulant.ProvinceId = model.ProvinceId;
            postulant.DistrictId = model.DistrictId;
            postulant.Address = model.Address;

            /* Contact Information */
            postulant.Email = model.Email;
            postulant.Phone1 = model.Phone1;
            postulant.Phone2 = model.Phone2;

            /* Job */
            postulant.WorkingCurrently = model.WorkingCurrently;
            if (model.WorkingCurrently)
            {
                postulant.Occupation = model.Occupation;
                postulant.EmploymentStatus = model.EmploymentStatus;
                postulant.Business = model.Business;
            }

            /* Representative */
            postulant.Representative = model.Representative;
            if (postulant.Representative != ConstantHelpers.REPRESENTATIVE_TYPE.NONE)
            {
                postulant.RepresentativeName = model.RepresentativeName;
                postulant.RepresentativeOcupation = model.RepresentativeOccupation;
                postulant.RepresentativePhone = model.RepresentativePhone;
                postulant.RepresentativeEmail = model.RepresentativeEmail;
                postulant.RepresentativeBusiness = model.RepresentativeBusiness;
                postulant.RepresentativeRelation = (postulant.Representative == ConstantHelpers.REPRESENTATIVE_TYPE.OTHER) ? model.RepresentativeRelation
                    : EnumHelpers.GetDescription((ConstantHelpers.RepresentativeType)postulant.Representative);
            }

            /* Secondary Education */
            postulant.SecondaryEducationType = model.SecondaryEducationType;
            postulant.SecondaryEducationTypeOther = (model.SecondaryEducationType == ConstantHelpers.SECONDARY_EDUCATION_TYPE.OTHER) ? "" : model.SecondaryEducationTypeOther;
            postulant.SecondaryEducationFinished = model.SecondaryEducationFinished;
            postulant.SecondaryEducationFinishedOther = (model.SecondaryEducationFinished == ConstantHelpers.FINISHED_SECONDARY_EDUCATION.ANOTHER_CASE) ? "" : model.SecondaryEducationFinishedOther;
            postulant.SecondaryEducationName = model.SecondaryEducationName;
            postulant.SecondaryEducationAddress = model.SecondaryEducationAddress;
            postulant.SecondaryEducationDepartmentId = model.SecondaryEducationDepartmentId;
            postulant.SecondaryEducationProvinceId = model.SecondaryEducationProvinceId;
            postulant.SecondaryEducationDistrictId = model.SecondaryEducationDistrictId;
            postulant.SecondaryEducationStarts = ConvertHelpers.DatepickerToUtcDateTime(model.SecondaryEducationStarts);
            if (postulant.SecondaryEducationFinished == ConstantHelpers.FINISHED_SECONDARY_EDUCATION.YES)
                postulant.SecondaryEducationEnds = ConvertHelpers.DatepickerToUtcDateTime(model.SecondaryEducationEnds);

            /* Studies */
            postulant.HasOtherSuperiorEducation = model.HasOtherSuperiorEducation;
            if (model.HasOtherSuperiorEducation)
            {
                postulant.SuperiorEducationInstitution1 = model.SuperiorEducationInstitution1;
                postulant.SuperiorEducationCareer1 = model.SuperiorEducationCareer1;
                postulant.SuperiorEducationFinished1 = model.SuperiorEducationFinished1;
                postulant.SuperiorEducationStarts1 = ConvertHelpers.DatepickerToUtcDateTime(model.SuperiorEducationStarts1);
                postulant.SuperiorEducationObtainedDegree1 = model.SuperiorEducationObtainedDegree1;
                if (model.SuperiorEducationFinished1)
                    postulant.SuperiorEducationEnds1 = ConvertHelpers.DatepickerToUtcDateTime(model.SuperiorEducationEnds1);

                if (model.HasTwoSuperiorEducations)
                {
                    postulant.SuperiorEducationInstitution2 = model.SuperiorEducationInstitution2;
                    postulant.SuperiorEducationCareer2 = model.SuperiorEducationCareer2;
                    postulant.SuperiorEducationFinished2 = model.SuperiorEducationFinished2;
                    postulant.SuperiorEducationStarts2 = ConvertHelpers.DatepickerToUtcDateTime(model.SuperiorEducationStarts2);
                    postulant.SuperiorEducationObtainedDegree2 = model.SuperiorEducationObtainedDegree2;
                    if (model.SuperiorEducationFinished2)
                        postulant.SuperiorEducationEnds2 = ConvertHelpers.DatepickerToUtcDateTime(model.SuperiorEducationEnds2);
                }
            }

            /* Admission */
            postulant.BroadcastMedium = model.BroadcastMedium;
            postulant.BroadcastMediumOther = (model.BroadcastMedium == ConstantHelpers.BROADCAST_MEDIUM.OTHER) ? "" : model.BroadcastMediumOther;
            postulant.CampusId = model.CampusId;
            postulant.CareerId = model.CareerId;
            postulant.AdmissionTypeId = model.PostulationTypeId;
            postulant.ApplicationTermId = (await GetActiveApplicationTermId()).Value;
            postulant.RegisterDate = DateTime.UtcNow;

            // Upload Picture
            if (model.Picture != null)
            {
                var storage = new CloudStorageService(_storageCredentials);

                if (!string.IsNullOrEmpty(postulant.Picture))
                    await storage.TryDelete(postulant.Picture, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE);

                postulant.Picture = await storage.UploadFile(model.Picture.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE,
                    Path.GetExtension(model.Picture.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ENROLLMENT);
            }

            await _postulantService.UpdatePostulant(postulant);
        }
        /// <summary>
        /// Método para eliminar un postulante
        /// </summary>
        /// <param name="id">Id del postulante</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> DeletePostulant(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se pudo encontrar el postulante con el id {id}");
            var postulant = await _postulantService.GetPostulantById(id);
            await _postulantService.DeletePostulant(postulant);
            return Ok();
        }
        /// <summary>
        /// Método de uso administrativo para la generación de postulantes de prueba
        /// </summary>
        /// <returns>Código de estado HTTP</returns>
        [AllowAnonymous]
        [HttpGet("agregar")]
        public async Task<IActionResult> AddPostulant()
        {
            var nombres = new string[] { "Miguel", "Daniel", "Roberto", "Alejandro", "Yanira", "Carlos", "Renato", "Andrea", "Pablo" };
            var apellidos = new string[] { "Rojas", "Peña", "Soriano", "Salazar", "Coronado", "Castro", "Valle", "Perez", "Hurtado", "Contreras", "Maldonado", "Torres", "Davila", "Mamani", "Herrera", "Ponce", "Gonzales" };
            var dni = "";
            for (int i = 0; i < 8; ++i)
                dni += ((new Random()).Next(0, 9)).ToString();

            /* General Information */
            Postulant postulant = new Postulant
            {
                Name = nombres.ElementAt((new Random()).Next(0, nombres.Count())),
                PaternalSurname = apellidos.ElementAt((new Random()).Next(0, apellidos.Count())),
                MaternalSurname = apellidos.ElementAt((new Random()).Next(0, apellidos.Count())),
                Document = dni,
                Sex = 1,
                NationalityCountryId = (await _countryService.GetAll()).First(x => x.Code.Equals("PE")).Id,
                MaritalStatus = ConstantHelpers.MARITAL_STATUS.SINGLE,
                BirthDate = DateTime.UtcNow.AddYears(-20),
                Childrens = 0,

                /* Birth Place */
                BirthCountryId = await _countryService.GetGuidByCode("PE"),
                BirthDepartmentId = await _departmentService.GetGuiByName("Lima"),
                BirthProvinceId = await _provinceService.GetGuidByName("Lima"),
                BirthDistrictId = await _districtService.GetGuidByName("Lima"),

                /* Address */
                DepartmentId = await _departmentService.GetGuiByName("Lima"),
                ProvinceId = await _provinceService.GetGuidByName("Lima"),
                DistrictId = await _districtService.GetGuidByName("Lima"),
                Address = "Avenida Brasil 3300"
            };

            /* Contact Information */
            postulant.Email = postulant.Name + postulant.PaternalSurname + "@pruebaemail.com";
            postulant.Phone1 = "999999999";
            //postulant.Phone2 = model.Phone2;

            /* Job */
            postulant.WorkingCurrently = false;
            //if (false)
            //{
            //    postulant.Occupation = model.Occupation;
            //    postulant.EmploymentStatus = model.EmploymentStatus;
            //    postulant.Business = model.Business;
            //}

            /* Representative */
            postulant.Representative = ConstantHelpers.REPRESENTATIVE_TYPE.NONE;
            //if (postulant.Representative != ConstantHelpers.REPRESENTATIVE_TYPE.NONE)
            //{
            //    postulant.RepresentativeName = model.RepresentativeName;
            //    postulant.RepresentativeOcupation = model.RepresentativeOccupation;
            //    postulant.RepresentativePhone = model.RepresentativePhone;
            //    postulant.RepresentativeEmail = model.RepresentativeEmail;
            //    postulant.RepresentativeBusiness = model.RepresentativeBusiness;
            //    postulant.RepresentativeRelation = (postulant.Representative == ConstantHelpers.REPRESENTATIVE_TYPE.OTHER) ? model.RepresentativeRelation
            //        : EnumHelpers.GetDescription((ConstantHelpers.RepresentativeType)postulant.Representative);
            //}

            /* Secondary Education */
            postulant.SecondaryEducationType = ConstantHelpers.SECONDARY_EDUCATION_TYPE.PUBLIC;
            //postulant.SecondaryEducationTypeOther = (model.SecondaryEducationType == ConstantHelpers.SECONDARY_EDUCATION_TYPE.OTHER) ? "" : model.SecondaryEducationTypeOther;
            postulant.SecondaryEducationFinished = ConstantHelpers.FINISHED_SECONDARY_EDUCATION.YES;
            //postulant.SecondaryEducationFinishedOther = (model.SecondaryEducationFinished == ConstantHelpers.FINISHED_SECONDARY_EDUCATION.ANOTHER_CASE) ? "" : model.SecondaryEducationFinishedOther;
            postulant.SecondaryEducationName = "Colegio Manuel Elías Bonnemaison";
            postulant.SecondaryEducationAddress = "Avenida Los Lirios 450";
            postulant.SecondaryEducationDepartmentId = await _departmentService.GetGuiByName("Lima");
            postulant.SecondaryEducationProvinceId = await _provinceService.GetGuidByName("Lima");
            postulant.SecondaryEducationDistrictId = await _districtService.GetGuidByName("Lima");
            postulant.SecondaryEducationStarts = DateTime.UtcNow.AddYears(-5).AddMonths(-1);
            postulant.SecondaryEducationEnds = DateTime.UtcNow.AddMonths(-1);

            /* Studies */
            postulant.HasOtherSuperiorEducation = false;
            //if (model.HasOtherSuperiorEducation)
            //{
            //    postulant.SuperiorEducationInstitution1 = model.SuperiorEducationInstitution1;
            //    postulant.SuperiorEducationCareer1 = model.SuperiorEducationCareer1;
            //    postulant.SuperiorEducationFinished1 = model.SuperiorEducationFinished1;
            //    postulant.SuperiorEducationStarts1 = ConvertHelpers.DatepickerToUtcDateTime(model.SuperiorEducationStarts1);
            //    postulant.SuperiorEducationObtainedDegree1 = model.SuperiorEducationObtainedDegree1;
            //    if (model.SuperiorEducationFinished1)
            //        postulant.SuperiorEducationEnds1 = ConvertHelpers.DatepickerToUtcDateTime(model.SuperiorEducationEnds1);

            //    if (model.HasTwoSuperiorEducations)
            //    {
            //        postulant.SuperiorEducationInstitution2 = model.SuperiorEducationInstitution2;
            //        postulant.SuperiorEducationCareer2 = model.SuperiorEducationCareer2;
            //        postulant.SuperiorEducationFinished2 = model.SuperiorEducationFinished2;
            //        postulant.SuperiorEducationStarts2 = ConvertHelpers.DatepickerToUtcDateTime(model.SuperiorEducationStarts2);
            //        postulant.SuperiorEducationObtainedDegree2 = model.SuperiorEducationObtainedDegree2;
            //        if (model.SuperiorEducationFinished2)
            //            postulant.SuperiorEducationEnds2 = ConvertHelpers.DatepickerToUtcDateTime(model.SuperiorEducationEnds2);
            //    }
            //}

            /* Admission */
            postulant.BroadcastMedium = (new Random()).Next(1, 3);
            //postulant.BroadcastMediumOther = (model.BroadcastMedium == ConstantHelpers.BROADCAST_MEDIUM.OTHER) ? "" : model.BroadcastMediumOther;
            postulant.CareerId = await _careerService.GetGuidFirst();
            postulant.AdmissionTypeId = await _admissionTypeService.GetGuidFirst();

            var applicationTermId = await GetActiveApplicationTermId();
            if (!applicationTermId.HasValue)
            {
                return BadRequest("No presenta periodo de admisión activo");
            }

            postulant.ApplicationTermId = applicationTermId.Value;
            postulant.RegisterDate = DateTime.UtcNow;

            await _postulantService.InsertPostulant(postulant);

            return Ok();
        }
        /// <summary>
        /// Genera el reporte de postulantes inscritos en un proceso de admisión específico en formato PDF
        /// </summary>
        /// <param name="id">Id del proceso de admisión</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("consolidado")]
        [HttpGet("consolidado/{id}")]
        public async Task<IActionResult> Report(Guid id)
        {
            var applicationTerm = new ApplicationTerm();

            if (id != Guid.Empty) applicationTerm = await _applicationTermService.GetApplicationTermById(id);
            else applicationTerm = await GetActiveApplicationTerm();

            var term = await _termService.Get(applicationTerm.TermId);

            var postulantsAsync = (await _postulantService.GetPostulantApplicationTermId(applicationTerm.Id))
                .Select(p => new PostulantViewModel
                {
                    Dni = p.Document,
                    Fullname = p.FullName,
                    Career = p.Career.Name,
                    Faculty = p.Career.Faculty.Name,
                    Modality = p.AdmissionType.Name
                }).OrderBy(x => x.Faculty).ThenBy(x => x.Career).ThenBy(x => x.Fullname).ToList();

            var postulants = postulantsAsync;
            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            var model = new ReportViewModel
            {
                Term = term.Name,
                Logo = img,
                Postulants = postulants
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Grayscale,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 5, Right = 5 },
                DocumentTitle = $"Consolidado de Ingresantes {model.Term}"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admission/Views/Postulant/Report.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                //HeaderSettings = { FontName = "Arial", FontSize = 9, Right = "Page [page] of [toPage]", Line = true },
                FooterSettings = { FontName = "Arial", FontSize = 9, Line = true, Right = "Pag. [page] de [toPage]" }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            var filename = $"{globalSettings.DocumentTitle}.pdf";

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"{filename}\"";

            return File(fileByte, "application/pdf");




            //HttpContext.JsReportFeature().Recipe(Recipe.PhantomPdf).Configure(r => r.Template.Phantom = 
            //        new Phantom
            //        {
            //            FooterHeight = "100px",
            //            Footer = $"<table style='width: 100%;border: 2px solid #3a3a3a;font-family:Arial, Helvetica, sans-serif;font-weight:bold;font-size:12px; color:#3a3a3a'><tbody><tr style='height: 35px;'><td align='center'>{GeneralHelpers.GetInstitutionAbbreviation()}</td><td align='center'>PÁGINA: {{#pageNum}}</td><td align='center'>FECHA: {DateTime.UtcNow:dd/MM/yyyy}</td><td align='center'>HORA: {DateTime.Now:T}</td></tr></tbody></table>"
            //        })

            //    .OnAfterRender((r) => HttpContext.Response.Headers["Content-Disposition"] = "attachment; filename=\"resultados.pdf\"");

            //return View(model);
        }
        /// <summary>
        /// Método para imprimir el carné de postulante del postulante seleccionado
        /// </summary>
        /// <param name="id">Id del postulante</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("generar-carne/{id}")]
        public async Task<IActionResult> DownloadEntryCard(Guid id)
        {
            var img = Path.Combine(_hostingEnvironment.WebRootPath, @"images\demo\user.png");

            var postulant = await _postulantService.GetWithData(id);

            var model = new EntryCardViewModel
            {
                Name = postulant.Name,
                LastName = $"{postulant.PaternalSurname} {postulant.MaternalSurname}",
                Career = postulant.Career.Name,
                Faculty = postulant.Career.Faculty.Name,
                Dni = postulant.Document,
                Photo = postulant.Picture != null ? postulant.Picture : img
            };

            //return View("EntryCardReport", model);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 0, Bottom = 0, Left = 0, Right = 0 },
                DocumentTitle = $"Carne Postulante {model.Dni}"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admission/Views/Postulant/EntryCardReport.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                //HeaderSettings = { FontName = "Arial", FontSize = 9, Right = "Page [page] of [toPage]", Line = true },
                //FooterSettings = { FontName = "Arial", FontSize = 9, Line = true, Right = "Pag. [page] de [toPage]" }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            var filename = $"{globalSettings.DocumentTitle}.pdf";

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"{filename}\"";

            return File(fileByte, "application/pdf");
        }
    }
}
