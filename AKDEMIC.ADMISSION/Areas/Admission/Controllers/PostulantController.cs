using AKDEMIC.ADMISSION.Areas.Admission.ViewModels.PostulantViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Models;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admission.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ADMISSION_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.VALIDATE_ADMISSION + "," + CORE.Helpers.ConstantHelpers.ROLES.CHECKER_ADMISSION + "," + CORE.Helpers.ConstantHelpers.ROLES.ADMISSION_PRINCIPAL_OFFICE)]
    [Area("Admission")]
    [Route("admision/postulantes")]
    public class PostulantController : BaseController
    {
        private readonly IPostulantCardSectionService _postulantCardSectionService;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IPostulantService _postulantService;
        private readonly IApplicationTermService _applicationTermService;
        private readonly ICampusCareerService _campusCareerService;

        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;

        private readonly ITermService _termService;
        private readonly ICareerService _careerService;
        private readonly IAdmissionTypeService _admissionTypeService;
        private readonly IAcademicProgramService _academicProgramService;
        private readonly IAdmissionRequirementService _admissionRequirementService;
        private readonly IPostulantAdmissionRequirementService _postulantAdmissionRequirementService;

        private readonly IConceptService _conceptService;
        private readonly IPaymentService _paymentService;
        private readonly ICampusService _campusService;
        private readonly ISchoolService _schoolService;
        private readonly IVacantService _vacantService;

        private readonly IPostulantOriginalLanguageService _postulantOriginalLanguageService;
        private readonly IEmailSender _emailSender;

        private readonly IStudentService _studentService;
        private readonly IAdmissionExamService _admissionExamService;
        private readonly IAdmissionExamClassroomPostulantService _admissionExamClassroomPostulantService;

        private readonly AkdemicContext _context;
        public PostulantController(
            IConfigurationService configurationService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment environment,
            IOptions<CloudStorageCredentials> storageCredentials,
            IPostulantService postulantService,
            IApplicationTermService applicationTermService,
            ICampusCareerService campusCareerService,
            IProvinceService provinceService,
            IDistrictService districtService,
            ICountryService countryService,
            IDepartmentService departmentService,
            ITermService termService,
            ICareerService careerService,
            IAdmissionTypeService admissionTypeService,
            IAcademicProgramService academicProgramService,
            IDataTablesService dataTablesService,
            IAdmissionRequirementService admissionRequirementService,
            IPostulantAdmissionRequirementService postulantAdmissionRequirementService,
            IPostulantCardSectionService postulantCardSectionService,
            IConceptService conceptService,
            IPaymentService paymentService,
            ICampusService campusService,
            ISchoolService schoolService,
            IVacantService vacantService,
            IPostulantOriginalLanguageService postulantOriginalLanguageService,
            UserManager<ApplicationUser> userManager,
            AkdemicContext context,
            IEmailSender emailSender,
            IStudentService studentService,
            IAdmissionExamClassroomPostulantService admissionExamClassroomPostulantService,
            IAdmissionExamService admissionExamService
            ) : base(userManager, configurationService, dataTablesService)
        {
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _hostingEnvironment = environment;
            _storageCredentials = storageCredentials;
            _postulantService = postulantService;
            _applicationTermService = applicationTermService;
            _campusCareerService = campusCareerService;
            _countryService = countryService;
            _departmentService = departmentService;
            _districtService = districtService;
            _provinceService = provinceService;
            _termService = termService;
            _careerService = careerService;
            _admissionTypeService = admissionTypeService;
            _academicProgramService = academicProgramService;
            _admissionRequirementService = admissionRequirementService;
            _postulantAdmissionRequirementService = postulantAdmissionRequirementService;
            _postulantCardSectionService = postulantCardSectionService;
            _conceptService = conceptService;
            _paymentService = paymentService;
            _campusService = campusService;
            _schoolService = schoolService;
            _postulantOriginalLanguageService = postulantOriginalLanguageService;
            _vacantService = vacantService;
            _context = context;
            _emailSender = emailSender;
            _studentService = studentService;
            _admissionExamClassroomPostulantService = admissionExamClassroomPostulantService;
            _admissionExamService = admissionExamService;
        }

        /// <summary>
        /// Obtiene la vista de postulantes
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene los postulantes según los filtros
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <param name="discapacity">Indicador de Con o Sin Discapacidad</param>
        /// <param name="photo">Indicador de Con o Sin Foto</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetPostulants(Guid applicationTermId, Guid? admissionTypeId, Guid? careerId, int? discapacity, int? photo, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var hasDiscapacity = (bool?)null;

            if (discapacity.HasValue)
            {
                switch (discapacity)
                {
                    case ConstantHelpers.DiscapacityFilter.WITH:
                        hasDiscapacity = true;
                        break;
                    case ConstantHelpers.DiscapacityFilter.WITHOUT:
                        hasDiscapacity = false;
                        break;
                    default:
                        break;
                }
            }

            var hasPhoto = (bool?)null;

            if (photo.HasValue)
            {
                switch (photo)
                {
                    case ConstantHelpers.PhotoFilter.WITH:
                        hasPhoto = true;
                        break;
                    case ConstantHelpers.PhotoFilter.WITHOUT:
                        hasPhoto = false;
                        break;
                    default:
                        break;
                }
            }
            var result = await _postulantService.GetPostulantsDatatable(sentParameters, applicationTermId, careerId, admissionTypeId, hasDiscapacity, hasPhoto, search);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle del postulante
        /// </summary>
        /// <param name="id">Identificador del postulante</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{id}/editar")]
        public async Task<IActionResult> EditPostulant(Guid id)
        {
            var folderForUserImages = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES);
            var folderForUserImagesPath = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES_PATH);
            var folderForUserImagesExtension = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES_EXTENSION);
            var imageWidth = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_INSCRIPTION_IMAGE_WIDTH));
            var imageHeight = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_INSCRIPTION_IMAGE_HEIGHT));

            var x = await _postulantService.GetWithData(id);
            var lstPostulantSections = await _postulantCardSectionService.GetConfiguration(x.AdmissionTypeId);
            var model = new InscriptionViewModel
            {
                Id = x.Id,
                Name = x.Name,
                PaternalLastName = x.PaternalSurname,
                MaternalLastName = x.MaternalSurname,
                DNI = x.Document,
                NationalityCountryCode = x.NationalityCountryId,
                MaritalStatus = x.MaritalStatus,
                BirthDate = x.BirthDate.ToLocalDateFormat(),
                Sex = x.Sex,
                Childrens = x.Childrens,
                BirthCountryCode = x.BirthCountryId,
                BirthDepartmentId = x.BirthDepartmentId.HasValue ? x.BirthDepartmentId : Guid.Empty,
                BirthProvinceId = x.BirthProvinceId.HasValue ? x.BirthProvinceId : Guid.Empty,
                BirthDistrictId = x.BirthDistrictId.HasValue ? x.BirthDistrictId : Guid.Empty,
                DepartmentId = x.DepartmentId,
                ProvinceId = x.ProvinceId,
                DistrictId = x.DistrictId,
                Address = x.Address,
                Email = x.Email,
                Phone1 = x.Phone1,
                Phone2 = x.Phone2,
                WorkingCurrently = x.WorkingCurrently,
                Occupation = x.Occupation,
                Business = x.Business,
                EmploymentStatus = x.EmploymentStatus,
                Representative = x.Representative,
                RepresentativeName = x.RepresentativeName,
                RepresentativeOccupation = x.RepresentativeOcupation,
                RepresentativePhone = x.RepresentativePhone,
                RepresentativeEmail = x.RepresentativeEmail,
                RepresentativeBusiness = x.RepresentativeBusiness,
                RepresentativeRelation = x.RepresentativeRelation,
                SecondaryEducationSchoolId = x.SecondaryEducationSchoolId,
                SecondaryEducationType = x.SecondaryEducationType,
                SecondaryEducationTypeOther = x.SecondaryEducationTypeOther,
                SecondaryEducationFinished = x.SecondaryEducationFinished,
                SecondaryEducationFinishedOther = x.SecondaryEducationFinishedOther,
                SecondaryEducationName = x.SecondaryEducationName,
                SecondaryEducationAddress = x.SecondaryEducationAddress,
                SecondaryEducationDepartmentId = x.SecondaryEducationDepartmentId,
                SecondaryEducationProvinceId = x.SecondaryEducationProvinceId,
                //SecondaryEducationDistrictId = x.SecondaryEducationDistrictId,
                SecondaryEducationStarts = x.SecondaryEducationStarts.ToDefaultTimeZone().Year.ToString(),
                SecondaryEducationEnds = x.SecondaryEducationEnds.HasValue ? x.SecondaryEducationEnds.Value.ToDefaultTimeZone().Year.ToString() : "",
                HasOtherSuperiorEducation = x.HasOtherSuperiorEducation,
                SuperiorEducationInstitution1 = x.SuperiorEducationInstitution1,
                SuperiorEducationCareer1 = x.SuperiorEducationCareer1,
                SuperiorEducationFinished1 = x.SuperiorEducationFinished1,
                SuperiorEducationStarts1 = x.HasOtherSuperiorEducation ? x.SuperiorEducationStarts1.ToDefaultTimeZone().Year.ToString() : "",
                SuperiorEducationEnds1 = (x.SuperiorEducationEnds1 != null) ? x.SuperiorEducationEnds1.Value.ToDefaultTimeZone().Year.ToString() : "",
                SuperiorEducationObtainedDegree1 = x.SuperiorEducationObtainedDegree1,
                HasTwoSuperiorEducations = x.HasTwoSuperiorEducations,
                SuperiorEducationInstitution2 = x.SuperiorEducationInstitution2,
                SuperiorEducationCareer2 = x.SuperiorEducationCareer2,
                SuperiorEducationFinished2 = x.SuperiorEducationFinished2,
                SuperiorEducationStarts2 = x.HasTwoSuperiorEducations ? x.SuperiorEducationStarts2.ToDefaultTimeZone().Year.ToString() : "",
                SuperiorEducationEnds2 = (x.SuperiorEducationEnds2 != null) ? x.SuperiorEducationEnds2.Value.ToDefaultTimeZone().Year.ToString() : "",
                SuperiorEducationObtainedDegree2 = x.SuperiorEducationObtainedDegree2,
                BroadcastMedium = x.BroadcastMedium,
                BroadcastMediumOther = x.BroadcastMediumOther,
                ExamCampusId = x.ExamCampusId,
                CampusId = x.CampusId,
                CareerId = x.CareerId,
                PostulationTypeId = x.AdmissionTypeId,
                PictureUrl = bool.Parse(folderForUserImages) && string.IsNullOrEmpty(x.Picture) ? Path.Combine($"/imagenes/{folderForUserImagesPath}", $"{x.Document}{folderForUserImagesExtension}") : string.IsNullOrEmpty(x.Picture) ? "/images/demo/user.png" : $"/imagenes/{x.Picture}",
                AdmissionState = x.AdmissionState,
                AcademicProgramId = x.AcademicProgramId.HasValue ? x.AcademicProgramId.Value : Guid.Empty,
                postulantCardSections = lstPostulantSections,
                ApplicationTermId = x.ApplicationTermId,
                ImageHeight = imageHeight,
                ImageWidth = imageWidth,
                ChannelId = x.ChannelId,

                OriginalPeople = x.OriginalPeople,
                IsAfroperuvian = x.IsAfroperuvian,
                IsAsianDescendant = x.IsAsianDescendant,
                RacialIdentity = x.RacialIdentity,

                LastEnrolledTermExternal = x.LastEnrolledTermExternal,
                LastEnrolledYear = x.LastEnrolledYear,
                ApprovedCredits = x.ApprovedCredits,
                OriginUniversity = x.OriginUniversity,
                OriginAcademicProgam = x.OriginAcademicProgam,

                Sport = x.Sport,
                GraduationUniversity = x.GraduationUniversity,
                GraduationAcademicProgam = x.GraduationAcademicProgam,
                BachelorOrGraduate = x.BachelorOrGraduate,
                StudyTerm = x.StudyTerm
            };

            if (model.RacialIdentity == ConstantHelpers.Student.RacialIdentity.NATIVE && ConstantHelpers.OriginalLanguage.VALUES.Any(x => x.Value == model.OriginalPeople))
                model.RacialIdentityCommunity = ConstantHelpers.OriginalLanguage.VALUES.FirstOrDefault(x => x.Value == model.OriginalPeople).Key;

            model.IsChannelsEnabled = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_CHANNEL_POSTULANT_INSCRIPTION));
            model.RequireAcademicProgramId = bool.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.AdmissionManagement.INSCRIPTION_REQUIRE_ACADEMIC_PROGRAM));

            var languages = await _postulantOriginalLanguageService.GetAllByPostulant(model.Id);

            model.LanguageOrigins = languages
                .GroupBy(x => x.Language)
                .Select(x => new Postulant.ViewModels.InscriptionViewModels.LanguageOriginViewModel
                {
                    LanguageOriginKey = x.Key
                }).ToList();

            model.LanguageOriginLevels = languages
                .Select(x => new Postulant.ViewModels.InscriptionViewModels.LanguageOriginLevelViewModel
                {
                    LanguageOriginKey = x.Language,
                    LanguageOriginLevelKey = x.Level
                }).ToList();

            return View(model);
        }

        /// <summary>
        /// Edita el detalle del postulante
        /// </summary>
        /// <param name="id">Identificador del postulante</param>
        /// <param name="model">Modelo que contiene los parametros a editar de la inscripción del postulante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("{id}/editar")]
        public async Task<IActionResult> EditPostulant(Guid id, InscriptionViewModel model)
        {
            try
            {
                var isChannelsEnabled = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_CHANNEL_POSTULANT_INSCRIPTION));

                if (model.CampusId == Guid.Empty && !isChannelsEnabled)
                {
                    ModelState.AddModelError(nameof(model.CampusId), "Id de Sede inválida");
                    return BadRequest(ModelState);
                }

                if (model.CareerId == Guid.Empty)
                {
                    ModelState.AddModelError(nameof(model.CareerId), "Id de Escuela Profesional inválida");
                    return BadRequest(ModelState);
                }

                var careerAvailable = await _vacantService.IsCareerAvailableInCampus(model.CampusId, model.CareerId, model.AcademicProgramId);
                if (!careerAvailable && !isChannelsEnabled)
                {
                    ModelState.AddModelError(nameof(model.CareerId), "No existe la escuela profesional en la sede seleccionada");
                    return BadRequest(ModelState);
                }

                var studentsWithDni = await _studentService.GetByDni(model.DNI);
                if (studentsWithDni.Any(x => x.CareerId == model.CareerId && x.Status == ConstantHelpers.Student.States.EXPELLED))
                {
                    return BadRequest("El alumno ha sido expulsado de la escuela profesional anteriormente. No puede postular a la misma escuela de nuevo.");
                }

                var applicationTermId = await _applicationTermService.GetActiveTerm();
                if (applicationTermId == null)
                {
                    ModelState.AddModelError(nameof(model.ApplicationTerm), "No existe periodo de admisión activo.");
                    return BadRequest(ModelState);
                }

                var postulant = await _postulantService.GetPostulantById(id);
                await SavePostulant(postulant, model);
                return Ok();
            }
            catch (Exception e)
            {

                ModelState.AddModelError(nameof(model.Name), "Ocurrió un problema en el servidor");
                return BadRequest(ModelState);
                //throw e;
            }
        }

        /// <summary>
        /// Guarda los campos del postulante
        /// </summary>
        /// <param name="postulant">Entidad del postulante a editar</param>
        /// <param name="model">Modelo que contiene los cambios al postulante</param>
        private async Task SavePostulant(ENTITIES.Models.Admission.Postulant postulant, InscriptionViewModel model)
        {
            /* General Information */
            postulant.Name = model.Name;
            postulant.PaternalSurname = model.PaternalLastName;
            postulant.MaternalSurname = model.MaternalLastName;
            postulant.Document = model.DNI;
            postulant.Sex = model.Sex;
            postulant.NationalityCountryId = model.NationalityCountryCode;
            postulant.MaritalStatus = model.MaritalStatus;
            postulant.BirthDate = AKDEMIC.CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.BirthDate);
            postulant.Childrens = model.Childrens;
            postulant.OriginalPeople = model.OriginalPeople;
            postulant.IsAfroperuvian = model.IsAfroperuvian;
            postulant.IsAsianDescendant = model.IsAsianDescendant;

            postulant.RacialIdentity = model.RacialIdentity <= 0 ? ConstantHelpers.Student.RacialIdentity.OTHER : model.RacialIdentity;
            if (model.RacialIdentity == ConstantHelpers.Student.RacialIdentity.NATIVE && ConstantHelpers.OriginalLanguage.VALUES.ContainsKey(model.RacialIdentityCommunity))
                postulant.OriginalPeople = ConstantHelpers.OriginalLanguage.VALUES[model.RacialIdentityCommunity];

            /* Birth Place */
            postulant.BirthCountryId = model.BirthCountryCode;
            //if (model.BirthCountryCode.Equals("PE"))
            //{
            postulant.BirthDepartmentId = model.BirthDepartmentId;
            postulant.BirthProvinceId = model.BirthProvinceId;
            postulant.BirthDistrictId = model.BirthDistrictId;
            //}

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
            if (postulant.Representative != AKDEMIC.ADMISSION.Helpers.ConstantHelpers.REPRESENTATIVE_TYPE.NONE)
            {
                postulant.RepresentativeName = model.RepresentativeName;
                postulant.RepresentativeOcupation = model.RepresentativeOccupation;
                postulant.RepresentativePhone = model.RepresentativePhone;
                postulant.RepresentativeEmail = model.RepresentativeEmail;
                postulant.RepresentativeBusiness = model.RepresentativeBusiness;
                postulant.RepresentativeRelation = (postulant.Representative == AKDEMIC.ADMISSION.Helpers.ConstantHelpers.REPRESENTATIVE_TYPE.OTHER) ? model.RepresentativeRelation
                    : AKDEMIC.CORE.Helpers.EnumHelpers.GetDescription((AKDEMIC.ADMISSION.Helpers.ConstantHelpers.RepresentativeType)postulant.Representative);
            }

            /* Secondary Education */
            if (model.SecondaryEducationType == ConstantHelpers.SECONDARY_EDUCATION_TYPE.FOREIGN)
            {
                postulant.SecondaryEducationSchoolId = null;
                postulant.SecondaryEducationType = model.SecondaryEducationType;
                postulant.SecondaryEducationTypeOther = "";
                postulant.SecondaryEducationFinished = model.SecondaryEducationFinished;
                postulant.SecondaryEducationFinishedOther = (model.SecondaryEducationFinished != ConstantHelpers.FINISHED_SECONDARY_EDUCATION.ANOTHER_CASE) ? "" : model.SecondaryEducationFinishedOther;
                postulant.SecondaryEducationName = string.IsNullOrEmpty(model.SecondaryEducationName) ? string.Empty : model.SecondaryEducationName;
                postulant.SecondaryEducationAddress = model.SecondaryEducationAddress;
                postulant.SecondaryEducationDepartmentId = null;
                postulant.SecondaryEducationProvinceId = null;
                postulant.SecondaryEducationDistrictId = null;
                postulant.SecondaryEducationStarts = !string.IsNullOrEmpty(model.SecondaryEducationStarts) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationStarts}")
                    : !string.IsNullOrEmpty(model.SuperiorEducationStarts1) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationStarts1}") : DateTime.UtcNow;
                if (postulant.SecondaryEducationFinished == ConstantHelpers.FINISHED_SECONDARY_EDUCATION.YES)
                    postulant.SecondaryEducationEnds = !string.IsNullOrEmpty(model.SecondaryEducationEnds) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationEnds}")
                        : !string.IsNullOrEmpty(model.SuperiorEducationEnds1) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationEnds1}") : (DateTime?)null;
                else postulant.SecondaryEducationEnds = null;
            }
            else
            {
                if (!model.SecondaryEducationSchoolId.HasValue)
                {
                    postulant.SecondaryEducationSchoolId = null;
                    postulant.SecondaryEducationType = model.SecondaryEducationType;
                    postulant.SecondaryEducationTypeOther = string.Empty;
                    postulant.SecondaryEducationFinished = ConstantHelpers.FINISHED_SECONDARY_EDUCATION.YES;
                    postulant.SecondaryEducationFinishedOther = string.Empty;
                    postulant.SecondaryEducationName = string.Empty;
                    postulant.SecondaryEducationAddress = string.Empty;
                    postulant.SecondaryEducationDepartmentId = null;
                    postulant.SecondaryEducationProvinceId = null;
                    postulant.SecondaryEducationDistrictId = null;
                    postulant.SecondaryEducationStarts = !string.IsNullOrEmpty(model.SecondaryEducationStarts) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationStarts}")
                        : !string.IsNullOrEmpty(model.SuperiorEducationStarts1) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationStarts1}") : DateTime.UtcNow;
                    if (postulant.SecondaryEducationFinished == ConstantHelpers.FINISHED_SECONDARY_EDUCATION.YES)
                        postulant.SecondaryEducationEnds = !string.IsNullOrEmpty(model.SecondaryEducationEnds) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationEnds}")
                            : !string.IsNullOrEmpty(model.SuperiorEducationEnds1) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationEnds1}") : (DateTime?)null;
                    else postulant.SecondaryEducationEnds = null;
                }
                else
                {
                    var school = await _schoolService.Get(model.SecondaryEducationSchoolId.Value);
                    var schoolType = school.Type == ConstantHelpers.Admission.School.Type.PRIVATE_SCHOOL
                    ? ConstantHelpers.SECONDARY_EDUCATION_TYPE.PRIVATE : ConstantHelpers.SECONDARY_EDUCATION_TYPE.PUBLIC;

                    postulant.SecondaryEducationSchoolId = school.Id;
                    postulant.SecondaryEducationType = schoolType;
                    postulant.SecondaryEducationTypeOther = "";
                    postulant.SecondaryEducationFinished = model.SecondaryEducationFinished;
                    postulant.SecondaryEducationFinishedOther = (model.SecondaryEducationFinished != ConstantHelpers.FINISHED_SECONDARY_EDUCATION.ANOTHER_CASE) ? "" : model.SecondaryEducationFinishedOther;
                    postulant.SecondaryEducationName = school.Name;
                    postulant.SecondaryEducationAddress = school.Address;
                    postulant.SecondaryEducationDepartmentId = school.DepartmentId != Guid.Empty ? school.DepartmentId : (Guid?)null;
                    postulant.SecondaryEducationProvinceId = school.ProvinceId != Guid.Empty ? school.ProvinceId : (Guid?)null;
                    postulant.SecondaryEducationDistrictId = school.DistrictId != Guid.Empty ? school.DistrictId : (Guid?)null;
                    postulant.SecondaryEducationStarts = !string.IsNullOrEmpty(model.SecondaryEducationStarts) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationStarts}")
                        : !string.IsNullOrEmpty(model.SuperiorEducationStarts1) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationStarts1}") : DateTime.UtcNow;
                    if (postulant.SecondaryEducationFinished == ConstantHelpers.FINISHED_SECONDARY_EDUCATION.YES)
                        postulant.SecondaryEducationEnds = !string.IsNullOrEmpty(model.SecondaryEducationEnds) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationEnds}")
                            : !string.IsNullOrEmpty(model.SuperiorEducationEnds1) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationEnds1}") : (DateTime?)null;
                    else postulant.SecondaryEducationEnds = null;
                }
            }

            /* Studies */
            postulant.HasOtherSuperiorEducation = string.IsNullOrEmpty(model.SuperiorEducationInstitution1) ? false : true;
            postulant.SuperiorEducationInstitution1 = model.SuperiorEducationInstitution1;
            postulant.SuperiorEducationCareer1 = model.SuperiorEducationCareer1;
            postulant.SuperiorEducationFinished1 = model.SuperiorEducationFinished1;
            if (!string.IsNullOrEmpty(model.SuperiorEducationStarts1))
                postulant.SuperiorEducationStarts1 = ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationStarts1}");

            postulant.SuperiorEducationObtainedDegree1 = model.SuperiorEducationObtainedDegree1;
            if (model.SuperiorEducationFinished1)
                postulant.SuperiorEducationEnds1 = ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationEnds1}");

            if (model.HasTwoSuperiorEducations)
            {
                postulant.SuperiorEducationInstitution2 = model.SuperiorEducationInstitution2;
                postulant.SuperiorEducationCareer2 = model.SuperiorEducationCareer2;
                postulant.SuperiorEducationFinished2 = model.SuperiorEducationFinished2;
                postulant.SuperiorEducationStarts2 = ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationStarts2}");
                postulant.SuperiorEducationObtainedDegree2 = model.SuperiorEducationObtainedDegree2;
                if (model.SuperiorEducationFinished2)
                    postulant.SuperiorEducationEnds2 = ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationEnds2}");
            }

            /* Admission */
            postulant.BroadcastMedium = model.BroadcastMedium;
            postulant.BroadcastMediumOther = (model.BroadcastMedium != AKDEMIC.ADMISSION.Helpers.ConstantHelpers.BROADCAST_MEDIUM.OTHER) ? "" : model.BroadcastMediumOther;
            if (model.ExamCampusId == Guid.Empty)
            {
                postulant.ExamCampusId = null;
            }
            else
            {
                postulant.ExamCampusId = model.ExamCampusId;
            }

            if (model.CampusId == Guid.Empty) postulant.CampusId = (await _campusService.GetFirstCampus()).Id;
            else postulant.CampusId = model.CampusId;

            postulant.ChannelId = model.ChannelId == Guid.Empty ? null : model.ChannelId;

            //var academicProgram = await _academicProgramService.Get(model.AcademicProgramId);
            //postulant.CareerId = academicProgram.CareerId;
            postulant.CareerId = model.CareerId;
            if (model.AcademicProgramId != Guid.Empty)
            {
                postulant.AcademicProgramId = model.AcademicProgramId;
            }
            else
            {
                postulant.AcademicProgramId = null;
            }

            postulant.AdmissionTypeId = model.PostulationTypeId;
            //postulant.ApplicationTermId = (await _applicationTermService.GetActiveTerm()).Id;
            postulant.RegisterDate = DateTime.UtcNow;

            //nuevas secciones 
            //deportistas calificados
            postulant.Sport = model.Sport;
            //traslado externo
            postulant.OriginUniversity = model.OriginUniversity;
            postulant.OriginAcademicProgam = model.OriginAcademicProgam;
            postulant.LastEnrolledTermExternal = model.LastEnrolledTermExternal;
            postulant.LastEnrolledYear = model.LastEnrolledYear;
            postulant.ApprovedCredits = model.ApprovedCredits;

            //graduados o titulados
            postulant.GraduationUniversity = model.GraduationUniversity;
            postulant.GraduationAcademicProgam = model.GraduationAcademicProgam;
            postulant.StudyTerm = model.StudyTerm;
            postulant.BachelorOrGraduate = model.BachelorOrGraduate;

            //traslado interno
            postulant.InternalAcademicProgram = model.InternalAcademicProgram;
            postulant.InternalLastEnrolledTerm = model.InternalLastEnrolledTerm;
            postulant.InternalApprovedCredits = model.InternalApprovedCredits;

            //fuerzas armadas y policia nacional
            postulant.GraduationSchool = model.GraduationSchool;
            postulant.StudyTermPNP = model.StudyTermPNP;

            //preparacion universitaria 
            postulant.UniversityPreparationId = model.UniversityPreparationId;

            // Upload Picture
            //if (model.Picture != null)
            //{
            //    var folderForUserImages = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES);
            //    var folderForUserImagesPath = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES_PATH);

            //    if (string.IsNullOrEmpty(folderForUserImagesPath))
            //        folderForUserImagesPath = ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE;

            //    var storage = new CloudStorageService(_storageCredentials);
            //    if (!string.IsNullOrEmpty(postulant.Picture))
            //        await storage.TryDelete(postulant.Picture, folderForUserImagesPath);
            //    postulant.Picture = await storage.UploadFile(model.Picture.OpenReadStream(),
            //        folderForUserImagesPath, postulant.Document, Path.GetExtension(model.Picture.FileName), isUserImage: bool.Parse(folderForUserImages));
            //}
            // Upload Picture
            if (!string.IsNullOrEmpty(model.urlCropImg))
            {
                var storage = new CloudStorageService(_storageCredentials);
                var imgArray1 = model.urlCropImg.Split(";");
                var imgArray2 = imgArray1[1].Split(",");

                var newImage = Convert.FromBase64String(imgArray2[1]);
                var rnd = new Random();
                var imageName = rnd.Next(10000).ToString() + ".png";

                using (var stream = new MemoryStream(newImage))
                {
                    if (!string.IsNullOrEmpty(model.PictureUrl))
                        await storage.TryDelete(model.PictureUrl.Split('/').Last(), ConstantHelpers.CONTAINER_NAMES.POSTULANT_PHOTOS);

                    postulant.Picture = await storage.UploadFile(stream, ConstantHelpers.CONTAINER_NAMES.POSTULANT_PHOTOS,
                        System.IO.Path.GetExtension(imageName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ADMISSION);
                }
            }

            var postulantCodeUsingDNI = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULATION_CODE_USING_DNI));
            if (postulantCodeUsingDNI) postulant.Code = model.DNI;

            await _postulantService.UpdatePostulant(postulant);

            await _postulantOriginalLanguageService.DeleteAllByPostulant(postulant.Id);

            if (model.LanguageOriginLevels != null)
            {
                if (model.LanguageOriginLevels.Count() > 0)
                {
                    foreach (var i1 in model.LanguageOrigins)
                    {
                        foreach (var i2 in model.LanguageOriginLevels.Where(x => x.LanguageOriginKey == i1.LanguageOriginKey).ToList())
                        {
                            var postulantLanguage = new PostulantOriginalLanguage
                            {
                                Postulant = postulant,
                                Language = i1.LanguageOriginKey,
                                Level = i2.LanguageOriginLevelKey
                            };
                            await _postulantOriginalLanguageService.Insert(postulantLanguage);
                        }
                    }
                }
                else
                {
                    foreach (var i1 in model.LanguageOrigins)
                    {
                        var postulantLanguage = new PostulantOriginalLanguage
                        {
                            Postulant = postulant,
                            Language = i1.LanguageOriginKey,
                            Level = 0
                        };
                        await _postulantOriginalLanguageService.Insert(postulantLanguage);
                    }
                }
            }
        }

        /// <summary>
        /// Elimina el postulante
        /// </summary>
        /// <param name="id">Identificador del postulante</param>
        /// <returns></returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> DeletePostulant(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se pudo encontrar el postulante con el id {id}");
            await _postulantService.DeletePostulantById(id);
            return Ok();
        }

        /// <summary>
        /// Job para agregar postulantes
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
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
            var postulant = new ENTITIES.Models.Admission.Postulant
            {
                Name = nombres.ElementAt((new Random()).Next(0, nombres.Count())),
                PaternalSurname = apellidos.ElementAt((new Random()).Next(0, apellidos.Count())),
                MaternalSurname = apellidos.ElementAt((new Random()).Next(0, apellidos.Count())),
                Document = dni,
                Sex = 1,
                NationalityCountryId = await _countryService.GetGuidByCode("PE"),
                MaritalStatus = AKDEMIC.ADMISSION.Helpers.ConstantHelpers.MARITAL_STATUS.SINGLE,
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

            /* Representative */
            postulant.Representative = AKDEMIC.ADMISSION.Helpers.ConstantHelpers.REPRESENTATIVE_TYPE.NONE;

            /* Secondary Education */
            postulant.SecondaryEducationType = AKDEMIC.ADMISSION.Helpers.ConstantHelpers.SECONDARY_EDUCATION_TYPE.PUBLIC;
            //postulant.SecondaryEducationTypeOther = (model.SecondaryEducationType == ConstantHelpers.SECONDARY_EDUCATION_TYPE.OTHER) ? "" : model.SecondaryEducationTypeOther;
            postulant.SecondaryEducationFinished = AKDEMIC.ADMISSION.Helpers.ConstantHelpers.FINISHED_SECONDARY_EDUCATION.YES;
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

            /* Admission */
            postulant.BroadcastMedium = (new Random()).Next(1, 3);
            //postulant.BroadcastMediumOther = (model.BroadcastMedium == ConstantHelpers.BROADCAST_MEDIUM.OTHER) ? "" : model.BroadcastMediumOther;
            postulant.CareerId = await _careerService.GetGuidFirst();
            postulant.AdmissionTypeId = await _admissionTypeService.GetGuidFirst();

            var applicationTermId = await _applicationTermService.GetActiveTerm();
            if (applicationTermId == null)
            {
                return BadRequest("No presenta periodo de admisión activo");
            }

            postulant.ApplicationTermId = applicationTermId.Id;
            postulant.RegisterDate = DateTime.UtcNow;
            await _postulantService.InsertPostulant(postulant);

            return Ok();
        }

        /// <summary>
        /// Obtiene un reporte de los postulantes del proceso de admisión
        /// </summary>
        /// <returns>Retorna un archivo Excel</returns>
        [HttpGet("get-excel")]
        public async Task<IActionResult> GetExcel(Guid applicationTermId)
        {
            var currentApplicationTerm = await _applicationTermService.GetApplicationTermById(applicationTermId);
            var termAsync = await _termService.Get(currentApplicationTerm.TermId);
            var postulantsAsync = (await _postulantService.GetPostulantApplicationTermId(currentApplicationTerm.Id))
                .Select(p => new/* PostulantViewModel*/
                {
                    Code = p.Code,
                    p.Document,
                    p.PaternalSurname,
                    p.MaternalSurname,
                    p.Name,
                    p.FullName,
                    CareerCode = p.Career.Code,
                    Career = p.Career.Name,
                    Faculty = p.Career.Faculty.Name,
                    ModalityCode = p.AdmissionType.Abbreviation,
                    Modality = p.AdmissionType.Name,
                    AcademicProgram = p.AcademicProgramId.HasValue ? p.AcademicProgram.Name : "",
                    Verified = p.IsVerified ? "Si" : "No",
                    Paid = p.PaidAdmission ? "Si" : "No"
                })
                .OrderBy(x => x.Faculty)
                .ThenBy(x => x.Career)
                .ThenBy(x => x.FullName)
                .ToList();

            var dt = new DataTable
            {
                TableName = $"Listado"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Documento");
            dt.Columns.Add("Apellido Paterno");
            dt.Columns.Add("Apellido Materno");
            dt.Columns.Add("Nombres");
            dt.Columns.Add("Cod. Escuela");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Cod. Modalidad");
            dt.Columns.Add("Modalidad Admisión");
            dt.Columns.Add("Programa Académico");
            dt.Columns.Add("Validado");
            dt.Columns.Add("Pagado");

            foreach (var item in postulantsAsync)
                dt.Rows.Add(
                    item.Code,
                    item.Document,
                    item.PaternalSurname,
                    item.MaternalSurname,
                    item.Name,
                    item.CareerCode,
                    item.Career,
                    item.ModalityCode,
                    item.Modality,
                    item.AcademicProgram,
                    item.Verified,
                    item.Paid
                    );

            dt.AcceptChanges();

            //var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            var fileName = $"Postulantes del proceso de admisión.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                //ws.AddHeaderToWorkSheet("Listado postulantes", img, 12);
                ws.AddHeaderToWorkSheet("Listado postulantes", null, 12);
                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Obtiene un reporte de los consolidados de postulantes
        /// </summary>
        /// <returns>Retorna el reporte en un archivo PDF</returns>
        [HttpGet("consolidado")]
        public async Task<IActionResult> Report(Guid applicationTermId)
        {
            var aplicationTerm = await _applicationTermService.GetApplicationTermById(applicationTermId);
            //var currentApplicationTerm = await _applicationTermService.GetActiveTerm();
            var termAsync = await _termService.Get(aplicationTerm.TermId);
            var postulantsAsync = (await _postulantService.GetPostulantApplicationTermId(aplicationTerm.Id))
                .Select(p => new PostulantViewModel
                {
                    Dni = p.Document,
                    Fullname = p.FullName,
                    Career = p.Career.Name,
                    Faculty = p.Career.Faculty.Name,
                    Modality = p.AdmissionType.Name
                })
                .OrderBy(x => x.Faculty)
                .ThenBy(x => x.Career)
                .ThenBy(x => x.Fullname)
                .ToList();

            var term = termAsync;
            var postulants = postulantsAsync;
            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{GeneralHelpers.GetTheme()}/logo-report.png");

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
                DocumentTitle = $"Consolidado de Postulantes {model.Term}"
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

            return GetPdf(globalSettings, objectSettings);
        }

        /// <summary>
        /// Obtiene el documento PDF segun las configuraciones
        /// </summary>
        /// <param name="globalSettings">Configuración global</param>
        /// <param name="objectSettings">Configuración del objeto</param>
        /// <returns>Retorna el archivo PDF</returns>
        private IActionResult GetPdf(DinkToPdf.GlobalSettings globalSettings, DinkToPdf.ObjectSettings objectSettings)
        {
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

        /// <summary>
        /// Genera el carnet del postulante
        /// </summary>
        /// <param name="id">Identificador del postulante</param>
        /// <returns>Retorna un archivo PDF</returns>
        [HttpGet("generar-carne/{id}")]
        public async Task<IActionResult> DownloadEntryCard(Guid id)
        {
            var img = Path.Combine(_hostingEnvironment.WebRootPath, @"images\demo\user.png");

            var x = await _postulantService.GetWithData(id);
            var model = new List<EntryCardViewModel>
            {
                new EntryCardViewModel
                {
                    Name = x.Name,
                    LastName = $"{x.PaternalSurname} {x.MaternalSurname}",
                    Career = x.Career.Name,
                    Faculty = x.Career.Faculty.Name,
                    Code = x.Code,
                    Dni = x.Document,
                    AdmissionModality = x.AdmissionType.Name,
                    Photo = x.Picture != null ? await GeneralHelpers.GetImageForStringPartialView(_storageCredentials, x.Picture) : img
                }
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 0, Bottom = 0, Left = 0, Right = 0 },
                DocumentTitle = $"Carne Postulante {x.Document}"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admission/Views/Postulant/EntryCardReport.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };

            return GetPdf(globalSettings, objectSettings);
        }

        /// <summary>
        /// General los carnet de los postulantes segun los filtros
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <param name="discapacity">Indicador de Con o Sin discapacidad</param>
        /// <param name="photo">Indicador de Con o Sin Foto</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un archivo PDF</returns>
        [HttpGet("generar-carne")]
        [HttpGet("generar-carne-masivo/{skip}")]
        public async Task<IActionResult> DownloadMassiveEntryCard(Guid applicationTermId, int? discapacity, int? photo, string search = null, int? skip = null)
        {
            var img = Path.Combine(_hostingEnvironment.WebRootPath, @"images\demo\user.png");

            var hasDiscapacity = (bool?)null;

            if (discapacity.HasValue)
            {
                switch (discapacity)
                {
                    case ConstantHelpers.DiscapacityFilter.WITH:
                        hasDiscapacity = true;
                        break;
                    case ConstantHelpers.DiscapacityFilter.WITHOUT:
                        hasDiscapacity = false;
                        break;
                    default:
                        break;
                }
            }

            var hasPhoto = (bool?)null;

            if (photo.HasValue)
            {
                switch (photo)
                {
                    case ConstantHelpers.PhotoFilter.WITH:
                        hasPhoto = true;
                        break;
                    case ConstantHelpers.PhotoFilter.WITHOUT:
                        hasPhoto = false;
                        break;
                    default:
                        break;
                }
            }

            var postulants = await _postulantService.GetPostulantsByFilter(applicationTermId, hasDiscapacity, hasPhoto, search);

            if (skip.HasValue)
            {
                postulants = postulants.Skip(skip.Value).Take(2000);
            }

            var model = postulants
                .Select(x => new EntryCardViewModel
                {
                    Name = x.Name,
                    LastName = $"{x.PaternalSurname} {x.MaternalSurname}",
                    Code = x.Code,
                    Career = x.Career.Name,
                    Faculty = x.Career.Faculty.Name,
                    Dni = x.Document,
                    AdmissionModality = x.AdmissionType.Name,
                    Photo = x.Picture != null ? GeneralHelpers.GetImageForStringPartialView(_storageCredentials, x.Picture).Result : img
                    //Photo = x.Picture != null ? Path.Combine(_hostingEnvironment.WebRootPath, @"imagenes\" + x.Picture) : img
                    //Photo = img
                })
                .ToList();


            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 0, Bottom = 0, Left = 0, Right = 0 },
                DocumentTitle = $"Carne de Postulantes - {DateTime.UtcNow.ToLocalDateTimeFormat()}"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admission/Views/Postulant/EntryCardReport.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };

            return GetPdf(globalSettings, objectSettings);
        }

        /// <summary>
        /// Paga la admision del postulante
        /// </summary>
        /// <param name="id">Identificador del postulante</param>
        /// <param name="text">Texto de observación del pago</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("pagar/post")]
        public async Task<IActionResult> PayAdmission(Guid id, string text)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se pudo encontrar el postulante con el id {id}");

            var postulant = await _postulantService.GetPostulantById(id);

            postulant.PaidAdmission = true;
            postulant.Observations = text;

            await _postulantService.UpdatePostulant(postulant);

            return Ok();
        }

        /// <summary>
        /// Verifica los requerimientos del postulante
        /// </summary>
        /// <param name="id">Identificador del postulante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("verificar")]
        public async Task<IActionResult> VerifyPostulant(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se pudo encontrar al postulante");

            var postulant = await _postulantService.GetPostulantById(id);

            postulant.IsVerified = true;
            postulant.VerifiedBy = _userManager.GetUserName(User);
            postulant.VerifiedDate = DateTime.UtcNow;

            var postulantrequirements = await _postulantAdmissionRequirementService.GetAllByPostulant(postulant.Id);
            var admissionrequirements = await _admissionRequirementService.GetAdmissionRequirementByAdmissionTypeId(postulant.AdmissionTypeId);
            admissionrequirements = admissionrequirements.Where(x => !x.IsOptional).ToList();

            var requirements = new List<PostulantAdmissionRequirement>();
            foreach (var item in admissionrequirements)
            {
                var postulantRequirement = postulantrequirements.FirstOrDefault(x => x.AdmissionRequirementId == item.Id);

                if (postulantRequirement == null)
                {
                    requirements.Add(new PostulantAdmissionRequirement
                    {
                        AdmissionRequirementId = item.Id,
                        PostulantId = id,
                        IsValidated = true,
                        ValidationDate = DateTime.UtcNow,
                    });
                }
                else
                {
                    if (!postulantRequirement.IsValidated)
                    {
                        postulantRequirement.IsValidated = true;
                        postulantRequirement.ValidationDate = DateTime.UtcNow;
                    }
                }
            }

            await _postulantAdmissionRequirementService.InsertRange(requirements);
            await _postulantService.UpdatePostulant(postulant);

            try
            {
                var messageText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.POSTULANTE_REQUIREMENTS_APPROVED_EMAIL_TEXT);
                var emailCredentials = new EmailCredentialModel
                {
                    Email = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Email.GENERAL_EMAIL),
                    Password = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Email.GENERAL_EMAIL_PASSWORD),
                    SmtpHost = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Email.GENERAL_EMAIL_SMTP_HOST),
                    SmtpPort = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Email.GENERAL_EMAIL_SMTP_PORT))

                };
                _emailSender.SendEmail(postulant.Email, $"{ConstantHelpers.Institution.Abbreviations[ConstantHelpers.GENERAL.Institution.Value]} - Postulación - Requerimientos validados", messageText, emailCredentials);
            }
            catch (Exception)
            {
                return Ok("Se actualizó el registro pero ocurrió un problema al enviar el correo.");
            }

            return Ok();
        }

        /// <summary>
        /// Obtiene los requerimientos del postulante
        /// </summary>
        /// <param name="postulantId">Identificador del postulante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("requisitos/get")]
        public async Task<IActionResult> GetPostulantRequirements(Guid postulantId)
        {
            var requirements = await _admissionRequirementService.GetPostulantRequirements(postulantId);
            return Ok(requirements);
        }

        /// <summary>
        /// Valida el requisito del postulante
        /// </summary>
        /// <param name="postulantId">Identificador del postulante</param>
        /// <param name="requirementId">Identificador del requisito</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("requisitos/validar")]
        public async Task<IActionResult> UpdatePostulantRequirements(Guid postulantId, Guid requirementId)
        {
            var postulantRequirement = await _postulantAdmissionRequirementService.GetPostulantAndAdmissionRequirement(postulantId, requirementId);
            if (postulantRequirement == null)
            {
                postulantRequirement = new PostulantAdmissionRequirement
                {
                    AdmissionRequirementId = requirementId,
                    PostulantId = postulantId,
                    IsValidated = true,
                    ValidationDate = DateTime.UtcNow
                };

                await _postulantAdmissionRequirementService.InsertPostulantAdmissionRequirement(postulantRequirement);
            }
            else
            {
                postulantRequirement.IsValidated = true;
                postulantRequirement.ValidationDate = DateTime.UtcNow;
                await _postulantAdmissionRequirementService.UpdatePostulantAdmissionRequirement(postulantRequirement);
            }

            var postulant = await _postulantService.GetPostulantById(postulantId);
            var admissionRequirements = await _admissionRequirementService.GetAdmissionRequirementByAdmissionTypeId(postulant.AdmissionTypeId);
            var requiredrequirements = admissionRequirements.Where(x => !x.IsOptional).ToList();
            var postulantRequirements = (await _postulantAdmissionRequirementService.GetAllByPostulant(postulantId)).ToList();

            if (requiredrequirements.All(x => postulantRequirements.Any(y => y.AdmissionRequirementId == x.Id && y.IsValidated)))
            {
                postulant.IsVerified = true;
                postulant.VerifiedBy = _userManager.GetUserName(User);
                postulant.VerifiedDate = DateTime.UtcNow;
                await _postulantService.UpdatePostulant(postulant);

                var messageText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.POSTULANTE_REQUIREMENTS_APPROVED_EMAIL_TEXT);

                var emailCredentials = new EmailCredentialModel
                {
                    Email = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Email.GENERAL_EMAIL),
                    Password = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Email.GENERAL_EMAIL_PASSWORD),
                    SmtpHost = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Email.GENERAL_EMAIL_SMTP_HOST),
                    SmtpPort = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Email.GENERAL_EMAIL_SMTP_PORT))

                };

                _emailSender.SendEmail(postulant.Email, $"{ConstantHelpers.Institution.Abbreviations[ConstantHelpers.GENERAL.Institution.Value]} - Postulación - Requerimientos validados", messageText, emailCredentials);
            }

            return Ok();
        }
        /// <summary>
        /// Invalida el requisito del postulante volviendo a su estado inicial de requisito a validar
        /// </summary>
        /// <param name="postulantId">Identificador del postulante</param>
        /// <param name="requirementId">Identificador del requisito</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("requisitos/invalidar")]
        public async Task<IActionResult> RemovePostulantRequirement(Guid postulantId, Guid requirementId)
        {
            var requirement = await _postulantAdmissionRequirementService.GetPostulantAndAdmissionRequirement(postulantId, requirementId);

            if (requirement != null)
            {
                var storage = new CloudStorageService(_storageCredentials);

                if (requirement.File != null)
                    await storage.TryDelete(requirement.File, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.POSTULANT_REQUIREMENTS);

                requirement.File = null;
                requirement.IsValidated = false;
                requirement.ValidationDate = null;

                await _postulantAdmissionRequirementService.UpdatePostulantAdmissionRequirement(requirement);
            }

            var postulant = await _postulantService.GetPostulantById(postulantId);
            var admissionRequirements = await _admissionRequirementService.GetAdmissionRequirementByAdmissionTypeId(postulant.AdmissionTypeId);
            var postulantRequirements = (await _postulantAdmissionRequirementService.GetAllByPostulant(postulantId)).ToList();

            var requiredrequirements = admissionRequirements.Where(x => !x.IsOptional).ToList();
            if (!requiredrequirements.All(x => postulantRequirements.Any(y => y.AdmissionRequirementId == x.Id && y.IsValidated)))
            {
                postulant.IsVerified = false;
                postulant.VerifiedBy = null;
                postulant.VerifiedDate = null;
                await _postulantService.UpdatePostulant(postulant);
            }

            var messageText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.POSTULANTE_REQUIREMENTS_OBSERVED_EMAIL_TEXT);

            var emailCredentials = new EmailCredentialModel
            {
                Email = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Email.GENERAL_EMAIL),
                Password = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Email.GENERAL_EMAIL_PASSWORD),
                SmtpHost = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Email.GENERAL_EMAIL_SMTP_HOST),
                SmtpPort = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Email.GENERAL_EMAIL_SMTP_PORT))

            };

            _emailSender.SendEmail(postulant.Email, $"{ConstantHelpers.Institution.Abbreviations[ConstantHelpers.GENERAL.Institution.Value]} - Postulación - Requerimiento observado", messageText, emailCredentials);

            var name = admissionRequirements.Any(x => x.Id == requirementId) ? admissionRequirements.FirstOrDefault(x => x.Id == requirementId).Name : string.Empty;
            return Ok(new
            {
                name = name,
            });
        }

        /// <summary>
        /// Actualiza los requisitos del postulante
        /// </summary>
        /// <param name="PostulantId">Identificador del postulante</param>
        /// <param name="Requirements">Lista de requisitos</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("requisitos/post")]
        public async Task<IActionResult> UpdatePostulantRequirements(Guid PostulantId, Guid[] Requirements)
        {
            await _postulantAdmissionRequirementService.RemoveByPostulantId(PostulantId);

            var requirements = new List<PostulantAdmissionRequirement>();
            foreach (var item in Requirements)
            {
                requirements.Add(new PostulantAdmissionRequirement
                {
                    AdmissionRequirementId = item,
                    PostulantId = PostulantId
                });
            }
            await _postulantAdmissionRequirementService.InsertRange(requirements);

            var requiredrequirements = await _admissionRequirementService.GetPostulantRequirementsDatatable(PostulantId);
            var postulant = await _postulantService.GetPostulantById(PostulantId);
            if (requiredrequirements.Data.Count() == requirements.Count())
            {

                postulant.IsVerified = true;
                postulant.VerifiedBy = _userManager.GetUserName(User);
                postulant.VerifiedDate = DateTime.UtcNow;
                await _postulantService.UpdatePostulant(postulant);
                return Ok();
            }
            postulant.IsVerified = false;
            postulant.VerifiedBy = null;
            postulant.VerifiedDate = null;
            await _postulantService.UpdatePostulant(postulant);
            return Ok();
        }

        [DisableRequestSizeLimit]
        [HttpPost("requisitos/subir")]
        public async Task<IActionResult> UploadPostulantRequirement(PostulantRequirementViewModel model)
        {
            var postulantRequirement = await _postulantAdmissionRequirementService.GetPostulantAndAdmissionRequirement(model.PostulantId, model.RequirementId);
            var storage = new CloudStorageService(_storageCredentials);

            if (postulantRequirement != null)
            {
                if (postulantRequirement.File != null)
                    await storage.TryDelete(postulantRequirement.File, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.POSTULANT_REQUIREMENTS);
            }
            else
            {
                postulantRequirement = new PostulantAdmissionRequirement
                {
                    AdmissionRequirementId = model.RequirementId,
                    PostulantId = model.PostulantId
                };
                await _postulantAdmissionRequirementService.InsertPostulantAdmissionRequirement(postulantRequirement);
            }

            postulantRequirement.File = await storage.UploadFile(model.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.POSTULANT_REQUIREMENTS,
                Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ADMISSION);

            await _postulantAdmissionRequirementService.UpdatePostulantAdmissionRequirement(postulantRequirement);

            var postulant = await _postulantService.GetPostulantById(model.PostulantId);
            var admissionRequirements = await _admissionRequirementService.GetAdmissionRequirementByAdmissionTypeId(postulant.AdmissionTypeId);
            var postulantRequirements = (await _postulantAdmissionRequirementService.GetAllByPostulant(postulant.Id)).ToList();

            var requiredrequirements = admissionRequirements.Where(x => !x.IsOptional).ToList();
            if (requiredrequirements.All(x => postulantRequirements.Any(y => y.AdmissionRequirementId == x.Id)))
            {
                postulant.IsVerified = true;
                postulant.VerifiedBy = _userManager.GetUserName(User);
                postulant.VerifiedDate = DateTime.UtcNow;
                await _postulantService.UpdatePostulant(postulant);
            }

            var extension = Path.GetExtension(postulantRequirement.File);
            extension = extension.Replace(".", "");
            var fileType = "";

            if (ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF.ToUpper().Contains(extension.ToUpper()))
                fileType = "pdf";
            else if (ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.IMAGES.ToUpper().Contains(extension.ToUpper()))
                fileType = "image";
            else
                fileType = "file";

            var name = admissionRequirements.Any(x => x.Id == model.RequirementId) ? admissionRequirements.FirstOrDefault(x => x.Id == model.RequirementId).Name : string.Empty;
            return Ok(new
            {
                file = postulantRequirement.File,
                name = name,
                fileType = fileType,
            });
        }

        [HttpPost("foto/subir")]
        public async Task<IActionResult> UploadPostulantPicture(PostulantRequirementViewModel model)
        {
            var postulant = await _postulantService.GetPostulantById(model.PostulantId);

            if (model.File == null) return BadRequest("No se ha agregado una imagen");

            var storage = new CloudStorageService(_storageCredentials);

            if (!string.IsNullOrEmpty(postulant.Picture))
            {
                await storage.TryDelete(postulant.Picture, "tramite");
            }
            postulant.Picture = await storage.UploadFile(model.File.OpenReadStream(), "tramite",
              Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.DOCUMENTARY_PROCEDURE);

            await _postulantService.UpdatePostulant(postulant);

            return Ok(new
            {
                file = postulant.Picture,
                //name = name,
                //fileType = fileType,
            });
        }

        /// <summary>
        /// Reinscribe el postulante
        /// </summary>
        /// <param name="viewModel">Modelo que contiene los parametros para realizar la reinscripcion</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [AllowAnonymous]
        [HttpPost("reinscripcion")]
        public async Task<IActionResult> Reinscription(ReinscriptionViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest("Sucedió un Error.");

            //Obtener el postulante
            var postulant = await _postulantService.GetPostulantById(viewModel.PostulantId);

            if (postulant == null)
                return BadRequest("Sucedió un Error.");

            //Validar nuevo postulante, no debe ser el mismo documento, para el mismo proceso de admision (ApplicationTerm)

            var existReinscriptionn = await _postulantService.ExistPostulantOnApplicationTerm(postulant.Document, postulant.ApplicationTermId);

            if (!existReinscriptionn)
                return BadRequest($"Ya existe un registro para el documennto {postulant.Document}, en el Proceso de Admisión seleccionado.");

            var reinscriptionConceptId = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.REINSCRIPTION_CONCEPT);
            var previousPayment = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.PAYMENT_BANK));
            var phantompayments = await _paymentService.GetPhantomPaymentByDocument(postulant.Document);
            Concept concept = null;

            if (string.IsNullOrEmpty(reinscriptionConceptId))
            {
                //return BadRequest($"Ocurrió un problema con su reinscripción.");
            }
            else
            {
                concept = await _conceptService.GetConcept(Guid.Parse(reinscriptionConceptId));
                if (previousPayment)
                {
                    if (!phantompayments.Any(x => x.ConceptId == concept.Id))
                        return BadRequest($"Debe realizar el pago previo del concepto de reinscripción.");
                }
            }

            var postulantReinscription = new AKDEMIC.ENTITIES.Models.Admission.Postulant
            {
                AcademicProgramId = postulant.AcademicProgramId,
                Address = postulant.Address,
                AdmissionFolder = postulant.AdmissionFolder,
                AdmissionState = postulant.AdmissionState,
                AdmissionTypeId = viewModel.AdmissionTypeId,
                ApplicationTermId = viewModel.ApplicationTermId,
                ApprovedCredits = postulant.ApprovedCredits,
                BachelorOrGraduate = postulant.BachelorOrGraduate,
                BirthCountryId = postulant.BirthCountryId,
                BirthDepartmentId = postulant.BirthDepartmentId,
                BirthDistrictId = postulant.BirthDistrictId,
                BirthProvinceId = postulant.BirthProvinceId,
                BirthDate = postulant.BirthDate,
                BroadcastMedium = postulant.BroadcastMedium,
                BroadcastMediumOther = postulant.BroadcastMediumOther,
                Business = postulant.Business,
                CampusId = postulant.CampusId,
                CareerId = postulant.CareerId,
                ChannelId = postulant.ChannelId,
                Childrens = postulant.Childrens,
                Code = postulant.Code,
                ControlPhotoPath = postulant.ControlPhotoPath,
                CvPostulant = postulant.CvPostulant,
                Document = postulant.Document,
                DocumentType = postulant.DocumentType,
                Email = postulant.Email,
                EmploymentStatus = postulant.EmploymentStatus,
                FinalScore = postulant.FinalScore,
                DepartmentId = postulant.DepartmentId,
                DiscapacityType = postulant.DiscapacityType,
                DistrictId = postulant.DistrictId,
                GraduationAcademicProgam = postulant.GraduationAcademicProgam,
                GraduationSchool = postulant.GraduationSchool,
                GraduationUniversity = postulant.GraduationUniversity,
                HasDiscapacity = postulant.HasDiscapacity,
                HasOtherSuperiorEducation = postulant.HasOtherSuperiorEducation,
                HasTwoSuperiorEducations = postulant.HasTwoSuperiorEducations,
                InternalAcademicProgram = postulant.InternalAcademicProgram,
                InternalLastEnrolledTerm = postulant.InternalLastEnrolledTerm,
                InternalApprovedCredits = postulant.InternalApprovedCredits,
                IsAfroperuvian = postulant.IsAfroperuvian,
                IsAsianDescendant = postulant.IsAsianDescendant,
                IsVerified = postulant.IsVerified,
                LastEnrolledTermExternal = postulant.LastEnrolledTermExternal,
                LastEnrolledYear = postulant.LastEnrolledYear,
                MaritalStatus = postulant.MaritalStatus,
                Name = postulant.Name,
                PaternalSurname = postulant.PaternalSurname,
                MaternalSurname = postulant.MaternalSurname,
                NationalityCountryId = postulant.NationalityCountryId,
                Observations = postulant.Observations,
                Occupation = postulant.Occupation,
                OrderMerit = postulant.OrderMerit,
                OrderMeritBySchool = postulant.OrderMeritBySchool,
                OriginAcademicProgam = postulant.OriginAcademicProgam,
                OriginalPeople = postulant.OriginalPeople,
                OriginUniversity = postulant.OriginUniversity,
                PaidAdmission = postulant.PaidAdmission,
                Phone1 = postulant.Phone1,
                Phone2 = postulant.Phone2,
                Picture = postulant.Picture,
                PostulantPhotoPath = postulant.PostulantPhotoPath,
                ProofOfIncomeStatus = postulant.ProofOfIncomeStatus,
                ProvinceId = postulant.ProvinceId,
                RegisterDate = postulant.RegisterDate,
                Representative = postulant.Representative,
                RepresentativeBusiness = postulant.RepresentativeBusiness,
                RepresentativeEmail = postulant.RepresentativeEmail,
                RepresentativeName = postulant.RepresentativeName,
                RepresentativeOcupation = postulant.RepresentativeOcupation,
                RepresentativePhone = postulant.RepresentativePhone,
                RepresentativeRelation = postulant.RepresentativeRelation,
                SecondaryEducationAddress = postulant.SecondaryEducationAddress,
                SecondaryEducationDepartmentId = postulant.SecondaryEducationDepartmentId,
                SecondaryEducationDistrictId = postulant.SecondaryEducationDistrictId,
                SecondaryEducationProvinceId = postulant.SecondaryEducationProvinceId,
                SecondaryEducationEnds = postulant.SecondaryEducationEnds,
                SecondaryEducationFinished = postulant.SecondaryEducationFinished,
                SecondaryEducationFinishedOther = postulant.SecondaryEducationFinishedOther,
                SecondaryEducationName = postulant.SecondaryEducationName,
                SecondaryEducationStarts = postulant.SecondaryEducationStarts,
                SecondaryEducationType = postulant.SecondaryEducationType,
                SecondaryEducationTypeOther = postulant.SecondaryEducationTypeOther,
                Sex = postulant.Sex,
                Sport = postulant.Sport,
                StudentId = postulant.StudentId,
                StudyTerm = postulant.StudyTerm,
                StudyTermPNP = postulant.StudyTermPNP,
                SuperiorEducationCareer1 = postulant.SuperiorEducationCareer1,
                SuperiorEducationCareer2 = postulant.SuperiorEducationCareer2,
                SuperiorEducationEnds1 = postulant.SuperiorEducationEnds1,
                SuperiorEducationEnds2 = postulant.SuperiorEducationEnds2,
                SuperiorEducationFinished1 = postulant.SuperiorEducationFinished1,
                SuperiorEducationFinished2 = postulant.SuperiorEducationFinished2,
                SuperiorEducationInstitution1 = postulant.SuperiorEducationInstitution1,
                SuperiorEducationInstitution2 = postulant.SuperiorEducationInstitution2,
                SuperiorEducationObtainedDegree1 = postulant.SuperiorEducationObtainedDegree1,
                SuperiorEducationObtainedDegree2 = postulant.SuperiorEducationObtainedDegree2,
                SuperiorEducationStarts1 = postulant.SuperiorEducationStarts1,
                SuperiorEducationStarts2 = postulant.SuperiorEducationStarts2,
                StateObservations = postulant.StateObservations,
                UniversityPreparationId = postulant.UniversityPreparationId,
                Voucher = postulant.Voucher,
                WorkingCurrently = postulant.WorkingCurrently,
                IsReinscription = true
            };

            var isCodeDni = bool.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.AdmissionManagement.POSTULATION_CODE_USING_DNI));
            await _postulantService.InsertPostulant(postulantReinscription, isCodeDni);

            if (concept != null)
            {
                if (previousPayment)
                {
                    var payment = phantompayments.FirstOrDefault(x => x.ConceptId == concept.Id);
                    payment.WasBankPaymentUsed = true;
                    payment.Type = ConstantHelpers.PAYMENT.TYPES.POSTULANT_PAYMENT;
                    payment.EntityId = postulantReinscription.Id;

                    postulantReinscription.PaidAdmission = true;
                }
                else
                {
                    var payment = new Payment
                    {
                        EntityId = postulantReinscription.Id,
                        Type = ConstantHelpers.PAYMENT.TYPES.POSTULANT_PAYMENT,
                        Status = ConstantHelpers.PAYMENT.STATUS.PENDING,
                        ConceptId = concept.Id,
                        Description = concept.Description,
                        Total = concept.Amount,
                    };
                    await _paymentService.Insert(payment);
                }
            }
            else
            {
                postulantReinscription.PaidAdmission = true;
            }

            var requirements = await _postulantAdmissionRequirementService.GetAllByPostulant(postulant.Id);

            var newRequirements = requirements
                .Where(x => x.AdmissionRequirement.AdmissionTypeId == postulantReinscription.AdmissionTypeId)
                .Select(x => new PostulantAdmissionRequirement
                {
                    AdmissionRequirementId = x.AdmissionRequirementId,
                    File = x.File,
                    PostulantId = postulantReinscription.Id
                }).ToList();
            await _postulantAdmissionRequirementService.InsertRange(newRequirements);

            return Ok();
        }

        [HttpGet("descargar-lote-foto")]
        public async Task<IActionResult> DownloadPictures()
        {
            var path = "E:/unica/admision";
            //path = "/usr/share/nginx/html/common/sigau";
            var year = "2023";
            var textResponse = "";

            //var applicationTerm = await _applicationTermService.GetWithTerm(applicationTermId); 
            //var applicationTerm = await _context.ApplicationTerms.FirstOrDefaultAsync(x => x.RelationId == relationId);

            var applicationTerms = await _context.ApplicationTerms.Where(x => x.RelationId.Contains(year)).ToListAsync();

            foreach (var applicationTerm in applicationTerms)
            {
                var projectFolderPath = Path.Combine(path, applicationTerm.RelationId);
                Directory.CreateDirectory(projectFolderPath);

                var postulants = await _postulantService.GetPostulantsByFilter(applicationTerm.Id, null, null);
                var count = 0;

                foreach (var item in postulants)
                {
                    if (string.IsNullOrEmpty(item.Picture)) continue;

                    var extension = Path.GetExtension(item.Picture);
                    var filePath = Path.Combine(projectFolderPath, $"{item.Document}{extension}");
                    if (System.IO.File.Exists(filePath)) continue;

                    using (var memoryStream = new MemoryStream())
                    {
                        var cloudStorageService = new CloudStorageService(_storageCredentials);

                        await cloudStorageService.TryDownload(memoryStream, null, item.Picture);
                        if (memoryStream == null)
                            return BadRequest("Error descargando una imagen");

                        var imageBytes = memoryStream.ToArray();

                        //using (var newstream = new FileStream(filePath, FileMode.Create))
                        //{
                        //    await memoryStream.CopyToAsync(newstream);
                        //}
                        using (var memory = new MemoryStream(imageBytes))
                        {
                            using (var newstream = new FileStream(filePath, FileMode.Create))
                            {
                                await memory.CopyToAsync(newstream);
                            }
                        }
                    }
                    count++;
                }
                textResponse += $"Proceso finalizado. {year}. Nuevas imagenes cargadas: {count}{Environment.NewLine}";
            }

            return Ok($"Proceso finalizado {year}{Environment.NewLine}{textResponse}");
        }

        [HttpGet("descargar-lote-reniec")]
        public async Task<IActionResult> DownloadPicturesReniec()
        {
            var path = "E:/unica/dni";
            //path = "/usr/share/nginx/html/common/sigau";
            var year = "2023";
            var textResponse = "";

            //var applicationTerm = await _context.ApplicationTerms.FirstOrDefaultAsync(x => x.RelationId == relationId);
            var applicationTerms = await _context.ApplicationTerms.Where(x => x.RelationId.Contains(year)).ToListAsync();

            foreach (var applicationTerm in applicationTerms)
            {
                var projectFolderPath = Path.Combine(path, applicationTerm.RelationId);
                Directory.CreateDirectory(projectFolderPath);

                var postulants = await _postulantService.GetPostulantsByFilter(applicationTerm.Id, null, null);
                var count = 0;

                foreach (var item in postulants)
                {
                    if (string.IsNullOrEmpty(item.ReniecPicture)) continue;

                    var extension = Path.GetExtension(item.ReniecPicture);
                    var filePath = Path.Combine(projectFolderPath, $"{item.Document}{extension}");
                    if (System.IO.File.Exists(filePath)) continue;

                    using (var memoryStream = new MemoryStream())
                    {
                        var cloudStorageService = new CloudStorageService(_storageCredentials);

                        await cloudStorageService.TryDownload(memoryStream, "pideadmision", item.ReniecPicture);
                        if (memoryStream == null)
                            return BadRequest("Error descargando una imagen");

                        var imageBytes = memoryStream.ToArray();

                        //using (var newstream = new FileStream(filePath, FileMode.Create))
                        //{
                        //    await memoryStream.CopyToAsync(newstream);
                        //}
                        using (var memory = new MemoryStream(imageBytes))
                        {
                            using (var newstream = new FileStream(filePath, FileMode.Create))
                            {
                                await memory.CopyToAsync(newstream);
                            }
                        }
                    }
                    count++;
                }

                textResponse += $"Proceso finalizado. {year}. Nuevas imagenes cargadas: {count}{Environment.NewLine}";
            }
            return Ok($"Proceso finalizado {year}{Environment.NewLine}{textResponse}");

        }

        [HttpGet("descargar-formato/{format}/{id}")]
        public async Task<IActionResult> DownloadPostulantFormat(Guid id, int format = 1)
        {
            var img = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");
            var userImg = Path.Combine(_hostingEnvironment.WebRootPath, @"images\demo\user.png");
            var postulantData = await _postulantService.GetWithData(id);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = $"{postulantData.Document} - Formato ",
                DPI = 290
            };
            var viewToString = string.Empty;

            if (format == 1)
            {
                img = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-alt.png");
                var model = new Format1ViewModel
                {
                    Image = img,
                    Code = postulantData.Code,
                    Document = postulantData.Document,
                    Name = postulantData.Name,
                    LastName = $"{postulantData.PaternalSurname} {postulantData.MaternalSurname}",
                    Address = postulantData.Address,
                    District = postulantData.District.Name,
                    Phonenumber = postulantData.Phone1,
                    Phonenumber2 = postulantData.Phone2,
                    Career = postulantData.Career.Name,
                    CareerCode = postulantData.Career.Code,
                    AdmissionTypeCode = postulantData.AdmissionType.Abbreviation,
                    AdmissionTypeName = postulantData.AdmissionType.Name,
                    ApplicationTerm = postulantData.ApplicationTerm.Name,
                };

                globalSettings.DocumentTitle = $"{postulantData.Document} - Formato 1";
                viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admission/Views/Postulant/PostulantFormat1.cshtml", model);
            }
            else if (format == 2)
            {
                var postulantCount = await _postulantService.GetPostulantTriesByDocument(postulantData.Document);
                var model = new Format2ViewModel
                {
                    PostulantImage = postulantData.Picture != null ? GeneralHelpers.GetImageForStringPartialView(_storageCredentials, postulantData.Picture).Result : userImg,
                    Image = img,
                    Year = postulantData.ApplicationTerm.Term.Year,
                    Code = postulantData.Code,
                    PaternalSurname = postulantData.PaternalSurname,
                    MaternalSurname = postulantData.MaternalSurname,
                    Name = postulantData.Name,
                    Sex = postulantData.Sex == ConstantHelpers.SEX.MALE ? "MASCULINO" : "FEMENINO",
                    BirthPlace = postulantData.BirthDistrictId.HasValue ? $"{postulantData.BirthDepartment.Name}/{postulantData.BirthProvince.Name}/{postulantData.BirthDistrict.Name}" : "---",
                    BirthDate = postulantData.BirthDate.ToDefaultTimeZone().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    Age = postulantData.Age,
                    Address = postulantData.Address,
                    GeographicPlace = $"{postulantData.Department.Name}/{postulantData.Province.Name}/{postulantData.District.Name}",
                    DocumentType = ConstantHelpers.DOCUMENT_TYPES.VALUES.ContainsKey(postulantData.DocumentType) ? ConstantHelpers.DOCUMENT_TYPES.VALUES[postulantData.DocumentType] : "---",
                    Document = postulantData.Document,
                    Phonenumber = $"{postulantData.Phone1}/{postulantData.Phone2}",
                    Email = postulantData.Email,
                    CivilStatus = ConstantHelpers.MARITAL_STATUS.VALUES.ContainsKey(postulantData.MaritalStatus) ? ConstantHelpers.MARITAL_STATUS.VALUES[postulantData.MaritalStatus] : "---",
                    Representative = ConstantHelpers.REPRESENTATIVE_TYPE.VALUES.ContainsKey(postulantData.Representative)
                    && ConstantHelpers.REPRESENTATIVE_TYPE.OTHER != postulantData.Representative ? ConstantHelpers.REPRESENTATIVE_TYPE.VALUES[postulantData.Representative].ToUpper()
                    : ConstantHelpers.REPRESENTATIVE_TYPE.OTHER == postulantData.Representative && !string.IsNullOrEmpty(postulantData.RepresentativeRelation) ? postulantData.RepresentativeRelation.ToUpper()
                    : "---",
                    Discapacity = postulantData.HasDiscapacity && !string.IsNullOrEmpty(postulantData.DiscapacityType) ? postulantData.DiscapacityType.ToUpper() : "---",
                    IsWorking = postulantData.WorkingCurrently ? "SI" : "NO",
                    WorkType = "-",
                    WorkActivity = !postulantData.WorkingCurrently || !string.IsNullOrEmpty(postulantData.Occupation) ? "-" : postulantData.Occupation,
                    RacialIndentity = ConstantHelpers.Student.RacialIdentity.OTHER == postulantData.RacialIdentity ? "NO" : "SI",
                    School = postulantData.SecondaryEducationName.ToUpper(),
                    SchoolType = ConstantHelpers.SECONDARY_EDUCATION_TYPE.VALUES.ContainsKey(postulantData.SecondaryEducationType)
                    ? ConstantHelpers.SECONDARY_EDUCATION_TYPE.VALUES[postulantData.SecondaryEducationType].ToUpper() : "-",
                    SchoolFinished = postulantData.SecondaryEducationFinished == ConstantHelpers.FINISHED_SECONDARY_EDUCATION.YES ? "SECUNDARIA CONCLUIDA" : "SECUNDARIA NO CONCLUIDA",
                    SchoolPlace = postulantData.SecondaryEducationDistrictId.HasValue ? $"{postulantData.SecondaryEducationDepartment.Name}/{postulantData.SecondaryEducationProvince.Name}/{postulantData.SecondaryEducationDistrict.Name}" : "-",
                    Career = postulantData.Career.Name,
                    CareerCode = postulantData.Career.Code,
                    AdmissionTypeName = postulantData.AdmissionType.Name,
                    AdmissionTypeCode = postulantData.AdmissionType.Abbreviation,
                    PostulantTries = postulantCount,
                    PreparationTime = "-",
                    PreparationType = "-"
                };

                globalSettings.DocumentTitle = $"{postulantData.Document} - Formato 2";
                viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admission/Views/Postulant/PostulantFormat2.cshtml", model);
            }
            else if (format == 3)
            {
                var model = new Format3ViewModel
                {
                    Image = img,
                    FullName = postulantData.FullName,
                    Document = postulantData.Document,
                    Address = postulantData.Address,
                    CareerName = postulantData.Career.Name,
                    AdmissionTypeName = postulantData.AdmissionType.Name,
                    ApplicationTerm = postulantData.ApplicationTerm.Name
                };

                globalSettings.DocumentTitle = $"{postulantData.Document} - Formato 3";
                viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admission/Views/Postulant/PostulantFormat3.cshtml", model);
                //return View("/Areas/Admission/Views/Postulant/PostulantFormat3.cshtml", model);
            }
            else if (format == 4)
            {
                var model = new Format4ViewModel
                {
                    ApplicationTerm = postulantData.ApplicationTerm.Name,
                    AdmissionTypeName = postulantData.AdmissionType.Name,
                    Image = img,
                    PostulantImage = postulantData.Picture != null ? GeneralHelpers.GetImageForStringPartialView(_storageCredentials, postulantData.Picture).Result : userImg,
                    FullName = postulantData.FullName,
                    Document = postulantData.Document,
                    CareerName = postulantData.Career.Name,
                    Barcode = GetBarCode(postulantData.Document)
                };

                var exams = await _admissionExamService.GetByApplicationTermId(postulantData.ApplicationTermId);
                var exam = exams.Any(x => x.IsPrincipal) ? exams.FirstOrDefault(x => x.IsPrincipal) : exams.FirstOrDefault();
                if (exam != null)
                {
                    var classroomInfo = await _admissionExamClassroomPostulantService.GetStudentClassroomInformation(exam.Id, postulantData.Document);
                    if (classroomInfo != null)
                    {
                        model.CampusName = classroomInfo.Campus;
                        model.CampusAddress = classroomInfo.CampusAddress;
                        model.ExamDate = classroomInfo.ExamDate.ToLocalDateFormat();
                        model.ExamClassroom = classroomInfo.Classroom;
                        model.ExamSeat = $"{classroomInfo.Seat:00}";
                    }
                    else
                    {
                        model.CampusName = "-";
                        model.CampusAddress = "-";
                        model.ExamDate = "-";
                        model.ExamClassroom = "-";
                        model.ExamSeat = "-";
                    }
                }
                else
                {
                    model.CampusName = "-";
                    model.CampusAddress = "-";
                    model.ExamDate = "-";
                    model.ExamClassroom = "-";
                    model.ExamSeat = "-";
                }

                globalSettings.DocumentTitle = $"{postulantData.Document} - Hoja Indentificacion";
                globalSettings.Margins = new DinkToPdf.MarginSettings { Top = 25, Bottom = 25, Left = 20, Right = 20 };
                viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admission/Views/Postulant/PostulantFormat4.cshtml", model);
                //return View("/Areas/Admission/Views/Postulant/PostulantFormat4.cshtml", model);
            }
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);
            var filename = $"{globalSettings.DocumentTitle}.pdf";

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", filename);
        }

        private string GetBarCode(string str)
        {
            if (string.IsNullOrEmpty(str))
                return null;

            using (var barCode = new BarcodeLib.Barcode())
            {
                using (var barcodeImage = barCode.Encode(BarcodeLib.TYPE.CODE128, str, 300, 40))
                {
                    using (var ms = new MemoryStream())
                    {
                        barcodeImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                        byte[] imageBytes = ms.ToArray();
                        barcodeImage.Dispose();

                        return string.Format("data:image/png;base64,{0}", Convert.ToBase64String(imageBytes));
                    }
                }
            }
        }
    }
}
