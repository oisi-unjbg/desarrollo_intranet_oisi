using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.WorkerPersonalIdentificationViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.ESCALAFON.Areas.User.Controllers
{
    [Area("User")]
    [Route("user/usuarios/identificacion-personal")]
    [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS)]
    public class WorkerPersonalIdentificationController : BaseController
    {
        private readonly IUserService _userService;
        private readonly ICountryService _countryService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IStringLocalizer<WorkerPersonalIdentificationController> _localizer;
        private readonly IWorkerPersonalDocumentService _workerPersonalDocumentService;
        private readonly IWorkerLaborInformationService _workerLaborInformationService;
        private readonly ITeacherService _teacherService;
        private readonly IWorkerRetirementSystemHistoryService _workerRetirementSystemHistoryService;
        private readonly IScaleResolutionService _scaleResolutionService;
        private readonly IScaleExtraDisplacementFieldService _scaleExtraDisplacementFieldService;

        public WorkerPersonalIdentificationController(IUserService userService, IStringLocalizer<WorkerPersonalIdentificationController> localizer,
            IWorkerPersonalDocumentService workerPersonalDocumentService,
            IWorkerLaborInformationService workerLaborInformationService,
            IScaleExtraDisplacementFieldService scaleExtraDisplacementFieldService,
            IScaleResolutionService scaleResolutionService,
            ITeacherService teacherService,
            IWorkerRetirementSystemHistoryService workerRetirementSystemHistoryService,
            ICountryService countryService,
            IDataTablesService dataTablesService,
            IStringLocalizer<SharedResource> sharedLocalizer,
            UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, userManager, roleManager, storageCredentials)
        {
            _userService = userService;
            _localizer = localizer;
            _workerPersonalDocumentService = workerPersonalDocumentService;
            _workerLaborInformationService = workerLaborInformationService;
            _teacherService = teacherService;
            _workerRetirementSystemHistoryService = workerRetirementSystemHistoryService;
            _scaleResolutionService = scaleResolutionService;
            _scaleExtraDisplacementFieldService = scaleExtraDisplacementFieldService;
            _countryService = countryService;
            _dataTablesService = dataTablesService;
        }

        /// <summary>
        /// Obtiene una vista de todos los documentos del usuario logeado
        /// </summary>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);

                var viewModel = new PersonalDocumentsViewModel
                {
                    Id = user.Id,
                    UserName = user.FullName,
                    UserDni = user.Dni
                };

                var documents = await _workerPersonalDocumentService.GetByUserId(user.Id);

                if (documents != null)
                {
                    viewModel.AffidavitOfAssetsAndIncomeUrl = documents.AffidavitOfAssetsAndIncome;
                    viewModel.ArmyMemberCertificateUrl = documents.ArmyMemberCertificate;
                    viewModel.BirthCertificateUrl = documents.BirthCertificate;
                    viewModel.ChildrenIdentityDocumentUrl = documents.ChildrenIdentityDocument;
                    viewModel.CohabitationCertificateUrl = documents.CohabitationCertificate;
                    viewModel.DisabilityResolutionUrl = documents.DisabilityResolution;
                    viewModel.EssaludCertificateUrl = documents.EssaludCertificate;
                    viewModel.HealthCertificateUrl = documents.HealthCertificate;
                    viewModel.HomeCertificateUrl = documents.HomeCertificate;
                    viewModel.IdentityDocumentUrl = documents.IdentityDocument;
                    viewModel.IdentityPhotoUrl = documents.IdentityPhoto;
                    viewModel.JobApplicationDocumentUrl = documents.JobApplicationDocument;
                    viewModel.JudicialRecordCertificateUrl = documents.JudicialRecordCertificate;
                    viewModel.LegalizedBachelorDegreeUrl = documents.LegalizedBachelorDegree;
                    viewModel.MarriageCertificateUrl = documents.MarriageCertificate;
                    viewModel.NationalityByMarriageCertificateUrl = documents.NationalityByMarriageCertificate;
                    viewModel.PartnerIdentityDocumentUrl = documents.PartnerIdentityDocument;
                    viewModel.PoliceRecordCertificateUrl = documents.PoliceRecordCertificate;
                    viewModel.PresentationLetterUrl = documents.PresentationLetter;
                    viewModel.ResumeUrl = documents.Resume;
                    viewModel.VisaOfResidenceUrl = documents.VisaOfResidence;
                    viewModel.ScaleResumeUrl = documents.ScaleResume;
                    viewModel.ChildrenBirthCertificateUrl = documents.ChildrenBirthCertificate;
                    viewModel.RelatedFamilyMemberDocumentUrl = documents.RelatedFamilyMemberDocument;
                }

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Detail", "User");
            }
        }

        /// <summary>
        /// Obtiene la informacion de la ficha de datos del usuario logeado
        /// </summary>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("ficha-de-datos")]
        public async Task<IActionResult> DataInfo()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);

                if (user == null)
                {
                    ErrorToastMessage(GetRecordNotFoundMessage());
                    return RedirectToAction("Index");
                }

                var laborInformationId = Guid.Empty;

                var isTeacher = await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.TEACHERS);

                var viewModel = new DataInfoViewModel
                {
                    Id = user.Id,
                    IsTeacher = isTeacher,
                    Address = user.Address,
                    PhoneNumber = user.PhoneNumber,
                    BirthDate = user.BirthDate.ToLocalDateFormat(),
                    UserName = user.FullName,
                    UserDni = user.Dni
                };

                var teacher = await _teacherService.GetAsync(user.Id);

                if (teacher != null && teacher.DeletedAt == null)
                    viewModel.Dedication = teacher.TeacherDedicationId;

                var laborInformation = await _workerLaborInformationService.GetByUserId(user.Id);

                //Motivo de Cese
                string wokerStatusDescription = "";

                var contractQuery = await _scaleResolutionService.GetWokerStatusDescriptionBySectionNumber(ConstantHelpers.RESOLUTION_SECTIONS.CONTRACTS);
                wokerStatusDescription = contractQuery;


                if (laborInformation != null)
                {
                    viewModel.WorkerStatus = laborInformation.WorkerStatus;
                    viewModel.WorkerStatusDescription = wokerStatusDescription;
                    viewModel.HomeNumber = laborInformation.HomeNumber;
                    laborInformationId = laborInformation.Id;

                    viewModel.PhysicalFilerCode = laborInformation.PhysicalFilerCode;
                    viewModel.HasDiscapacity = laborInformation.HasDiscapacity;
                    viewModel.DiscapacityCarnetType = laborInformation.DiscapacityCarnetType;

                    viewModel.ResidenceType = laborInformation.ResidenceType;
                    viewModel.Neighborhood = laborInformation.Neighborhood;

                    //AFP o ONP
                    //viewModel.RetirementSystem = laborInformation.RetirementSystem;
                    //viewModel.AfpUserCode = laborInformation.AfpUserCode;
                    //viewModel.AfpJoiningDate = laborInformation.AfpJoiningDate.ToLocalDateFormat();
                    //viewModel.AfpLeavingDate = laborInformation.AfpLeavingDate.ToLocalDateFormat();
                    //viewModel.PrivateManagementPensionFundId = laborInformation.PrivateManagementPensionFundId;

                    viewModel.DrivingLicense = laborInformation.DrivingLicense;
                    viewModel.DrivingLicenseCategory = laborInformation.DrivingLicenseCategory;


                    viewModel.BloodType = laborInformation.BloodType;
                    viewModel.Ruc = laborInformation.Ruc;
                    viewModel.CivilStatus = laborInformation.CivilStatus;
                    viewModel.LaborType = laborInformation.LaborType;
                    viewModel.WorkerCode = laborInformation.WorkerCode;
                    viewModel.PlaceCode = laborInformation.PlaceCode;
                    viewModel.BloodFileUrl = laborInformation.BloodFile;
                    viewModel.EntryFileUrl = laborInformation.EntryFile;
                    viewModel.EntryDate = laborInformation.EntryDate.HasValue ? laborInformation.EntryDate.Value.ToLocalDateFormat() : null;

                    viewModel.Campus = laborInformation.CampusId;
                    viewModel.Building = laborInformation.BuildingId;

                    viewModel.AcademicDepartment = laborInformation.AcademicDepartmentId;
                    viewModel.LaborRegime = laborInformation.WorkerLaborRegimeId;
                    viewModel.LaborCondition = laborInformation.WorkerLaborConditionId;
                    viewModel.LaborCategory = laborInformation.WorkerLaborCategoryId;
                    viewModel.PositionClassification = laborInformation.WorkerPositionClassificationId;
                    viewModel.CapPosition = laborInformation.WorkerCapPositionId;
                    //viewModel.ManagementPosition = laborInformation.WorkerManagementPositionId;
                    var scalefield = await _scaleExtraDisplacementFieldService.GetScalefieldByUserId(user.Id);
                    viewModel.Str_ManagementPosition = scalefield;
                    //Datos Familiares
                    viewModel.SpouseName = laborInformation.SpouseName;
                    viewModel.SpouseBirthDate = laborInformation.SpouseBirthDate.ToLocalDateFormat();
                    viewModel.SpousePaternalName = laborInformation.SpousePaternalName;
                    viewModel.SpouseMaternalName = laborInformation.SpouseMaternalName;
                    viewModel.SpouseLeDni = laborInformation.SpouseLeDni;
                    viewModel.SpouseEmail = laborInformation.SpouseEmail;
                    viewModel.SpouseOcupation = laborInformation.SpouseOcupation;
                    viewModel.SpouseWorkPlace = laborInformation.SpouseWorkPlace;
                    viewModel.SpousePhoneNumber = laborInformation.SpousePhoneNumber;

                    viewModel.MarriageCertificateNumber = laborInformation.MarriageCertificateNumber;
                    viewModel.MarriageDate = laborInformation.MarriageDate.ToLocalDateFormat();

                    if (laborInformation.BirthCountryId.HasValue)
                    {
                        var country = await _countryService.Get(laborInformation.BirthCountryId.Value);

                        if (country != null)
                        {
                            viewModel.BirthCountryCode = country.Id;
                            viewModel.BirthDepartmentId = laborInformation.BirthDepartmentId;
                            viewModel.BirthProvinceId = laborInformation.BirthProvinceId;
                            viewModel.BirthDistrictId = laborInformation.BirthDistrictId;
                        }
                    }

                    if (laborInformation.ResidenceCountryId.HasValue)
                    {
                        var country = await _countryService.Get(laborInformation.ResidenceCountryId.Value);

                        if (country != null)
                        {
                            viewModel.ResidenceCountryCode = country.Id;
                            viewModel.ResidenceDepartmentId = laborInformation.ResidenceDepartmentId;
                            viewModel.ResidenceProvinceId = laborInformation.ResidenceProvinceId;
                            viewModel.ResidenceDistrictId = laborInformation.ResidenceDistrictId;
                        }
                    }
                }
                ViewBag.id = laborInformationId;

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Index");
            }
        }

        #region -- Retirement System History --
        /// <summary>
        /// Obtiene el historial del sistema de retiros del usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("ficha-datos/{id}/sistema-retiro/historial")]
        public async Task<IActionResult> GetRetirementSystemHistory(string id)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _workerRetirementSystemHistoryService.GetWorkerRetirementSystemHistoryDatatable(parameters, id);
            return Ok(result);
        }
        #endregion

    }
}
