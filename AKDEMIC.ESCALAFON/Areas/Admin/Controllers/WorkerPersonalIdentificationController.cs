using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Payroll;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.WorkerPersonalIdentificationViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Payroll.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using static AKDEMIC.CORE.Structs.Select2Structs;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/usuarios/identificacion-personal")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    public class WorkerPersonalIdentificationController : BaseController
    {
        private readonly AppCustomSettings _appConfig;
        private readonly IUserService _userService;
        private readonly IExtraTeachingLoadService _extraTeachingLoadService;
        private readonly IPrivateManagementPensionFundService _privateManagementPensionFundService;
        private readonly ILicenseResolutionTypeService _licenseResolutionTypeService;
        private readonly IBenefitTypeService _benefitTypeService;
        private readonly IFacultyService _facultyService;
        private readonly IInvestigationParticipationTypeService _investigationParticipationTypeService;
        private readonly IInstitutionService _institutionService;
        private readonly IUserDependencyService _userDependencyService;
        private readonly IBankService _bankService;
        private readonly ITeacherService _teacherService;
        private readonly IStringLocalizer<WorkerPersonalIdentificationController> _localizer;
        private readonly IConfigurationService _configurationService;
        private readonly IWorkerPersonalDocumentService _workerPersonalDocumentService;
        private readonly IWorkerLaborInformationService _workerLaborInformationService;
        private readonly IWorkerLaborConditionService _workerLaborConditionService;
        private readonly IWorkerFamilyInformationService _workerFamilyInformationService;
        private readonly IWorkerLaborTermInformationService _workerLaborTermInformationService;
        private readonly IWorkerBankAccountInformationService _workerBankAccountInformationService;
        private readonly ICareerService _careerService;
        private readonly ITeacherScheduleService _teacherScheduleService;
        private readonly IAcademicDepartmentService _academicDepartmentService;
        private readonly INonTeachingLoadService _nonTeachingLoadService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly INonTeachingLoadScheduleService _nonTeachingLoadScheduleService;
        private readonly IClassScheduleService _classScheduleService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IWorkerRetirementSystemHistoryService _workerRetirementSystemHistoryService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IScaleResolutionService _scaleResolutionService;
        private readonly IWorkerLaborCategoryService _workerLaborCategoryService;
        private readonly IScaleExtraDisplacementFieldService _scaleExtraDisplacementFieldService;
        private readonly IScaleExtraContractFieldService _scaleExtraContractFieldService;
        private readonly ICountryService _countryService;
        private readonly ITermService _termService;
        private readonly IConverter _dinkConverter;

        public WorkerPersonalIdentificationController(
            IUserService userService,
            IExtraTeachingLoadService extraTeachingLoadService,
            IPrivateManagementPensionFundService privateManagementPensionFundService,
            ILicenseResolutionTypeService licenseResolutionTypeService,
            IBenefitTypeService benefitTypeService,
            IFacultyService facultyService,
            IInvestigationParticipationTypeService investigationParticipationTypeService,
            IInstitutionService institutionService,
            ITermService termService,
            ITeacherService teacherService,
            IBankService bankService,
            IUserDependencyService userDependencyService,
            IStringLocalizer<WorkerPersonalIdentificationController> localizer,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IConfigurationService configurationService,
            IWorkerPersonalDocumentService workerPersonalDocumentService,
            IWorkerLaborInformationService workerLaborInformationService,
            IWorkerLaborConditionService workerLaborConditionService,
            IWorkerBankAccountInformationService workerBankAccountInformationService,
            UserManager<ApplicationUser> userManager,
            IConverter dinkConverter,
            RoleManager<ApplicationRole> roleManager,
            IScaleResolutionService scaleResolutionService,
            IWorkerLaborCategoryService workerLaborCategoryService,
            IScaleExtraDisplacementFieldService scaleExtraDisplacementFieldService,
            ICountryService countryService,
            IWorkerFamilyInformationService workerFamilyInformationService,
            IWorkerLaborTermInformationService workerLaborTermInformationService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IOptions<AppCustomSettings> optionsAccessor,
            ICareerService careerService,
            ITeacherScheduleService teacherScheduleService,
            IAcademicDepartmentService academicDepartmentService,
            INonTeachingLoadService nonTeachingLoadService,
            ITeacherSectionService teacherSectionService,
            INonTeachingLoadScheduleService nonTeachingLoadScheduleService,
            IClassScheduleService classScheduleService,
            IViewRenderService viewRenderService,
            IDataTablesService dataTablesService,
            IScaleExtraContractFieldService scaleExtraContractFieldService,
            IWorkerRetirementSystemHistoryService workerRetirementSystemHistoryService,
            IWebHostEnvironment hostingEnvironment) :
            base(sharedLocalizer, userManager, roleManager, storageCredentials)
        {
            _userService = userService;
            _extraTeachingLoadService = extraTeachingLoadService;
            _dinkConverter = dinkConverter;
            _privateManagementPensionFundService = privateManagementPensionFundService;
            _licenseResolutionTypeService = licenseResolutionTypeService;
            _investigationParticipationTypeService = investigationParticipationTypeService;
            _benefitTypeService = benefitTypeService;
            _facultyService = facultyService;
            _institutionService = institutionService;
            _teacherService = teacherService;
            _userDependencyService = userDependencyService;
            _localizer = localizer;
            _configurationService = configurationService;
            _bankService = bankService;
            _workerPersonalDocumentService = workerPersonalDocumentService;
            _workerLaborInformationService = workerLaborInformationService;
            _workerLaborConditionService = workerLaborConditionService;
            _workerBankAccountInformationService = workerBankAccountInformationService;
            _scaleResolutionService = scaleResolutionService;
            _workerLaborCategoryService = workerLaborCategoryService;
            _scaleExtraDisplacementFieldService = scaleExtraDisplacementFieldService;
            _countryService = countryService;
            _termService = termService;
            _workerFamilyInformationService = workerFamilyInformationService;
            _workerLaborTermInformationService = workerLaborTermInformationService;
            _careerService = careerService;
            _teacherScheduleService = teacherScheduleService;
            _academicDepartmentService = academicDepartmentService;
            _nonTeachingLoadService = nonTeachingLoadService;
            _teacherSectionService = teacherSectionService;
            _nonTeachingLoadScheduleService = nonTeachingLoadScheduleService;
            _classScheduleService = classScheduleService;
            _viewRenderService = viewRenderService;
            _dataTablesService = dataTablesService;
            _workerRetirementSystemHistoryService = workerRetirementSystemHistoryService;
            _scaleExtraContractFieldService = scaleExtraContractFieldService;
            _hostingEnvironment = hostingEnvironment;
            _appConfig = optionsAccessor.Value;
        }

        /// <summary>
        /// Obtiene una lista de los documentos del usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> Index(string id)
        {
            try
            {
                var user = await _userService.Get(id);

                var viewModel = new PersonalDocumentsViewModel
                {
                    Id = id,
                    UserName = user.FullName,
                    UserDni = user.Dni
                };

                var documents = await _workerPersonalDocumentService.GetByUserId(id);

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
                return RedirectToAction("Detail", "User", new { id });
            }
        }

        /// <summary>
        /// Guarda los documentos especificados
        /// </summary>
        /// <param name="viewModel">Modelo que contiene los documentos a subir</param>
        /// <returns></returns>
        [HttpPost("documentos")]
        public async Task<IActionResult> SaveDocuments(PersonalDocumentsViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var documents = await _workerPersonalDocumentService.GetByUserId(viewModel.Id);

            if (documents == null)
            {
                documents = new WorkerPersonalDocument { UserId = viewModel.Id };
                await _workerPersonalDocumentService.Insert(documents);
            }

            var storage = new CloudStorageService(_storageCredentials);

            if (viewModel.AffidavitOfAssetsAndIncome != null)
            {
                await TryToDeleteFile(storage, documents.AffidavitOfAssetsAndIncome);
                documents.AffidavitOfAssetsAndIncome = await GetDocumentUrl(storage, viewModel.AffidavitOfAssetsAndIncome);
            }

            if (viewModel.ArmyMemberCertificate != null)
            {
                await TryToDeleteFile(storage, documents.ArmyMemberCertificate);
                documents.ArmyMemberCertificate = await GetDocumentUrl(storage, viewModel.ArmyMemberCertificate);
            }

            if (viewModel.BirthCertificate != null)
            {
                await TryToDeleteFile(storage, documents.BirthCertificate);
                documents.BirthCertificate = await GetDocumentUrl(storage, viewModel.BirthCertificate);
            }

            if (viewModel.ChildrenIdentityDocument != null)
            {
                await TryToDeleteFile(storage, documents.ChildrenIdentityDocument);
                documents.ChildrenIdentityDocument = await GetDocumentUrl(storage, viewModel.ChildrenIdentityDocument);
            }

            if (viewModel.CohabitationCertificate != null)
            {
                await TryToDeleteFile(storage, documents.CohabitationCertificate);
                documents.CohabitationCertificate = await GetDocumentUrl(storage, viewModel.CohabitationCertificate);
            }

            if (viewModel.DisabilityResolution != null)
            {
                await TryToDeleteFile(storage, documents.DisabilityResolution);
                documents.DisabilityResolution = await GetDocumentUrl(storage, viewModel.DisabilityResolution);
            }

            if (viewModel.EssaludCertificate != null)
            {
                await TryToDeleteFile(storage, documents.EssaludCertificate);
                documents.EssaludCertificate = await GetDocumentUrl(storage, viewModel.EssaludCertificate);
            }

            if (viewModel.HealthCertificate != null)
            {
                await TryToDeleteFile(storage, documents.HealthCertificate);
                documents.HealthCertificate = await GetDocumentUrl(storage, viewModel.HealthCertificate);
            }

            if (viewModel.HomeCertificate != null)
            {
                await TryToDeleteFile(storage, documents.HomeCertificate);
                documents.HomeCertificate = await GetDocumentUrl(storage, viewModel.HomeCertificate);
            }

            if (viewModel.IdentityDocument != null)
            {
                await TryToDeleteFile(storage, documents.IdentityDocument);
                documents.IdentityDocument = await GetDocumentUrl(storage, viewModel.IdentityDocument);
            }

            if (viewModel.IdentityPhoto != null)
            {
                await TryToDeleteFile(storage, documents.IdentityPhoto);
                documents.IdentityPhoto = await GetDocumentUrl(storage, viewModel.IdentityPhoto);
            }

            if (viewModel.JobApplicationDocument != null)
            {
                await TryToDeleteFile(storage, documents.JobApplicationDocument);
                documents.JobApplicationDocument = await GetDocumentUrl(storage, viewModel.JobApplicationDocument);
            }

            if (viewModel.JudicialRecordCertificate != null)
            {
                await TryToDeleteFile(storage, documents.JudicialRecordCertificate);
                documents.JudicialRecordCertificate = await GetDocumentUrl(storage, viewModel.JudicialRecordCertificate);
            }

            if (viewModel.LegalizedBachelorDegree != null)
            {
                await TryToDeleteFile(storage, documents.LegalizedBachelorDegree);
                documents.LegalizedBachelorDegree = await GetDocumentUrl(storage, viewModel.LegalizedBachelorDegree);
            }

            if (viewModel.MarriageCertificate != null)
            {
                await TryToDeleteFile(storage, documents.MarriageCertificate);
                documents.MarriageCertificate = await GetDocumentUrl(storage, viewModel.MarriageCertificate);
            }

            if (viewModel.NationalityByMarriageCertificate != null)
            {
                await TryToDeleteFile(storage, documents.NationalityByMarriageCertificate);
                documents.NationalityByMarriageCertificate = await GetDocumentUrl(storage, viewModel.NationalityByMarriageCertificate);
            }

            if (viewModel.PartnerIdentityDocument != null)
            {
                await TryToDeleteFile(storage, documents.PartnerIdentityDocument);
                documents.PartnerIdentityDocument = await GetDocumentUrl(storage, viewModel.PartnerIdentityDocument);
            }

            if (viewModel.PoliceRecordCertificate != null)
            {
                await TryToDeleteFile(storage, documents.PoliceRecordCertificate);
                documents.PoliceRecordCertificate = await GetDocumentUrl(storage, viewModel.PoliceRecordCertificate);
            }

            if (viewModel.PresentationLetter != null)
            {
                await TryToDeleteFile(storage, documents.PresentationLetter);
                documents.PresentationLetter = await GetDocumentUrl(storage, viewModel.PresentationLetter);
            }

            if (viewModel.Resume != null)
            {
                await TryToDeleteFile(storage, documents.Resume);
                documents.Resume = await GetDocumentUrl(storage, viewModel.Resume);
            }

            if (viewModel.VisaOfResidence != null)
            {
                await TryToDeleteFile(storage, documents.VisaOfResidence);
                documents.VisaOfResidence = await GetDocumentUrl(storage, viewModel.VisaOfResidence);
            }

            if (viewModel.ScaleResume != null)
            {
                await TryToDeleteFile(storage, documents.ScaleResume);
                documents.ScaleResume = await GetDocumentUrl(storage, viewModel.ScaleResume);
            }

            if (viewModel.ChildrenBirthCertificate != null)
            {
                await TryToDeleteFile(storage, documents.ChildrenBirthCertificate);
                documents.ChildrenBirthCertificate = await GetDocumentUrl(storage, viewModel.ChildrenBirthCertificate);
            }

            if (viewModel.RelatedFamilyMemberDocument != null)
            {
                await TryToDeleteFile(storage, documents.RelatedFamilyMemberDocument);
                documents.RelatedFamilyMemberDocument = await GetDocumentUrl(storage, viewModel.RelatedFamilyMemberDocument);
            }

            await _workerPersonalDocumentService.Update(documents);
            ShowSuccessToastMessage();

            return Ok();
        }

        /// <summary>
        /// Carga la vista con la ficha de datos del usuario
        /// </summary>
        /// <param name="id">Identificador unico de usuario</param>
        /// <returns></returns>
        [HttpGet("ficha-de-datos/{id}")]
        public async Task<IActionResult> DataInfo(string id)
        {
            var laborInformationId = Guid.Empty;
            var user = await _userService.Get(id);

            if (user == null)
            {
                ErrorToastMessage(GetRecordNotFoundMessage());
                return RedirectToAction("Index", new { id });
            }

            var isTeacher = await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.TEACHERS);

            var viewModel = new DataInfoViewModel
            {
                Id = user.Id,
                IsTeacher = isTeacher,
                Address = user.Address,
                PhoneNumber = user.PhoneNumber,
                BirthDate = user.BirthDate.ToLocalDateFormat(),
                UserName = user.FullName,
                UserDni = user.Dni,
                Ubigeo = user.Ubigeo
            };

            var teacher = await _teacherService.GetTeacherWithData(user.Id);


            if (teacher != null && teacher.DeletedAt == null)
            {
                viewModel.Dedication = teacher.TeacherDedicationId;
                viewModel.FacultyId = teacher.Career?.FacultyId;
                viewModel.CareerId = teacher.CareerId;
            }

            var laborInformation = await _workerLaborInformationService.GetByUserId(user.Id);

            string workerContractDescription = null;
            //Motivo de Cese
            string wokerStatusDescription = await _scaleResolutionService.GetWokerStatusDescriptionBySectionNumber(ConstantHelpers.RESOLUTION_SECTIONS.CONTRACTS);

            //Contratos ordenados
            var userContracts = await _scaleExtraContractFieldService.GetByScaleResolutionTypeAndUser(user.Id, "Contratos");

            if (userContracts.Count > 0)
            {
                var firstContract = userContracts.FirstOrDefault();

                if (firstContract.ScaleResolution.EndDate == null)
                {
                    workerContractDescription = $"Contrato indefinido";
                }
                else
                {
                    if (firstContract.ScaleResolution.EndDate <= DateTime.UtcNow)
                    {
                        workerContractDescription = $"Contrato finalizó el {firstContract.ScaleResolution.EndDate.ToLocalDateFormat()}";
                    }
                    else
                    {
                        workerContractDescription = $"Contrato finalizará el {firstContract.ScaleResolution.EndDate.ToLocalDateFormat()}";
                    }
                }
            }

            var ceseResolutionTypesName = new List<string>() { "Cese temporal", "Cese definitivo", "Cese por fallecimiento" };
            //Ceses de Contrato
            var ceseContracts = await _scaleExtraContractFieldService.GetByScaleResolutionTypeAndUser(user.Id, ceseResolutionTypesName);

            if (ceseContracts.Count > 0)
            {
                if (ceseContracts.Any(x => x.ScaleResolution.ScaleSectionResolutionType.ScaleResolutionType.Name.Contains("Cese por fallecimiento")))
                {
                    workerContractDescription = $"El usuario registra un Cese por fallecimiento";
                }
                else if (ceseContracts.Any(x => x.ScaleResolution.ScaleSectionResolutionType.ScaleResolutionType.Name.Contains("Cese definitivo")))
                {
                    workerContractDescription = $"El usuario registra un Cese definitivo";
                }
                else if (ceseContracts.Any(x => x.ScaleResolution.ScaleSectionResolutionType.ScaleResolutionType.Name.Contains("Cese temporal")))
                {
                    var tmpCese = ceseContracts
                        .Where(x => x.ScaleResolution.ScaleSectionResolutionType.ScaleResolutionType.Name.Contains("Cese temporal"))
                        .FirstOrDefault();

                    if (userContracts.Count > 0)
                    {
                        var firstContract = userContracts.FirstOrDefault();

                        if (tmpCese.ScaleResolution.ExpeditionDate > firstContract.ScaleResolution.BeginDate)
                        {
                            workerContractDescription = $"El usuario registra un Cese temporal";
                        }
                    }

                }
            }

            if (laborInformation != null)
            {
                viewModel.WorkerContractDescription = workerContractDescription;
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


                viewModel.ManagementPosition = laborInformation.WorkerManagementPositionId;

                //viewModel.Str_ManagementPosition = await _scaleExtraDisplacementFieldService.GetScalefieldByUserId(id);

                //Redes Sociales
                viewModel.FacebookUrl = laborInformation.FacebookUrl;
                viewModel.TwitterUrl = laborInformation.TwitterUrl;
                viewModel.LinkedinUrl = laborInformation.LinkedinUrl;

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

                viewModel.BeneficiaryStatementFileUrl = laborInformation.BeneficiaryStatementFile;
                viewModel.BeneficiaryStatementDescription = laborInformation.BeneficiaryStatementDescription;

                var dependencies = await _userDependencyService.GetAllByFilters(id);
                var selectedDependencies = dependencies.Select(x => x.DependencyId).ToList();
                if (selectedDependencies.Count > 0)
                    viewModel.SelectedDependenciesDefault = String.Join(",", selectedDependencies);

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

                viewModel.HasRenacyt = laborInformation.HasRenacyt;
                viewModel.RenacytCode = laborInformation.RenacytCode;
                viewModel.HasConcytec = laborInformation.HasConcytec;
                viewModel.ConcytecCode = laborInformation.ConcytecCode;
            }
            ViewBag.id = laborInformationId;

            return View(viewModel);
        }

        /// <summary>
        /// Guarda la ficha de datos del usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="viewModel">Modelo que contiene los campos a modificar en la ficha de datos</param>
        /// <returns></returns>
        [HttpPost("ficha-de-datos/{id}")]
        public async Task<IActionResult> SaveDataInfo(string id, DataInfoViewModel viewModel)
        {
            if (viewModel.BloodFile != null)
            {
                if (viewModel.BloodFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC * 10 / 20)
                {
                    return BadRequest($"El tamaño del archivo '{viewModel.BloodFile.FileName}' excede el límite de 10MB");
                }
            }

            if (viewModel.EntryFile != null)
            {
                if (viewModel.EntryFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC * 10 / 20)
                {
                    return BadRequest($"El tamaño del archivo '{viewModel.EntryFile.FileName}' excede el límite de 10MB");
                }
            }

            if (viewModel.BeneficiaryStatementFile != null)
            {
                if (viewModel.BeneficiaryStatementFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC * 10 / 20)
                {
                    return BadRequest($"El tamaño del archivo '{viewModel.BeneficiaryStatementFile.FileName}' excede el límite de 10MB");
                }
            }

            var user = await _userService.GetUserWithDependecies(id);

            if (user == null)
                return BadRequest(GetRecordNotFoundMessage());
            //Numero de cel
            user.PhoneNumber = viewModel.PhoneNumber;
            user.Address = viewModel.Address;

            user.Ubigeo = viewModel.Ubigeo;
            user.BirthDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.BirthDate);

            var teacher = await _teacherService.GetTeacherWithData(user.Id);
            //Si es profesor guardamos su dedicacion
            if (teacher != null && teacher.DeletedAt == null)
            {
                teacher.TeacherDedicationId = viewModel.Dedication;
                teacher.AcademicDepartmentId = viewModel.AcademicDepartment;
                teacher.CareerId = viewModel.CareerId;
            }
            var laborInformation = await _workerLaborInformationService.GetByUserId(user.Id);

            bool existPlaceCode = false;
            if (laborInformation == null)
            {
                if (!string.IsNullOrEmpty(viewModel.PlaceCode))
                {
                    existPlaceCode = await _workerLaborInformationService.AnyPlaceCode(viewModel.PlaceCode);

                    if (existPlaceCode) return BadRequest("Ya existe un usuario registrado con el mismo código de plaza");
                }

                laborInformation = new WorkerLaborInformation { UserId = user.Id };
                await _workerLaborInformationService.Add(laborInformation);
            }
            else
            {
                if (!string.IsNullOrEmpty(viewModel.PlaceCode))
                {
                    existPlaceCode = await _workerLaborInformationService.AnyPlaceCode(viewModel.PlaceCode, user.Id);

                    if (existPlaceCode) return BadRequest("Ya existe un usuario registrado con el mismo código de plaza");
                }
            }

            laborInformation.HasDiscapacity = viewModel.HasDiscapacity;
            laborInformation.PhysicalFilerCode = viewModel.PhysicalFilerCode;

            if (viewModel.HasDiscapacity)
            {
                if (viewModel.DiscapacityCarnetType == null) return BadRequest("Si ha marcado que tiene discapacidad debe seleccionar un Certificado de Discapacidad");

                laborInformation.DiscapacityCarnetType = viewModel.DiscapacityCarnetType;
            }
            else
            {
                laborInformation.DiscapacityCarnetType = null;
            }


            laborInformation.ResidenceType = viewModel.ResidenceType;
            laborInformation.Neighborhood = viewModel.Neighborhood;

            laborInformation.HomeNumber = viewModel.HomeNumber;

            //laborInformation.RetirementSystem = viewModel.RetirementSystem;
            //if (viewModel.RetirementSystem == ConstantHelpers.RETIREMENT_SYSTEM.AFP)
            //{
            //    DateTime? JoiningDate = null;
            //    DateTime? LeavingDate = null;
            //    if (!string.IsNullOrEmpty(viewModel.AfpJoiningDate))
            //        JoiningDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.AfpJoiningDate);

            //    if (!string.IsNullOrEmpty(viewModel.AfpLeavingDate))
            //        LeavingDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.AfpLeavingDate);

            //    laborInformation.AfpUserCode = viewModel.AfpUserCode;
            //    laborInformation.AfpJoiningDate = JoiningDate;
            //    laborInformation.AfpLeavingDate = LeavingDate;


            //    laborInformation.PrivateManagementPensionFundId = viewModel.PrivateManagementPensionFundId;
            //}
            //else
            //{
            //    laborInformation.AfpUserCode = null;
            //    laborInformation.AfpJoiningDate = null;
            //    laborInformation.AfpLeavingDate = null;
            //    laborInformation.PrivateManagementPensionFundId = null;
            //}

            laborInformation.DrivingLicense = viewModel.DrivingLicense;
            laborInformation.DrivingLicenseCategory = viewModel.DrivingLicenseCategory;

            laborInformation.BloodType = viewModel.BloodType;
            laborInformation.Ruc = viewModel.Ruc;
            laborInformation.CivilStatus = viewModel.CivilStatus.Value;

            if (viewModel.CivilStatus.Value == ConstantHelpers.CIVIL_STATUS.MARRIED || viewModel.CivilStatus.Value == ConstantHelpers.CIVIL_STATUS.COHABITED)
            {
                if (!string.IsNullOrEmpty(viewModel.MarriageDate))
                {
                    laborInformation.MarriageDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.MarriageDate);
                }

                if (!string.IsNullOrEmpty(viewModel.SpouseBirthDate))
                {
                    laborInformation.SpouseBirthDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.SpouseBirthDate);
                }

                laborInformation.SpouseName = viewModel.SpouseName;
                laborInformation.SpousePaternalName = viewModel.SpousePaternalName;
                laborInformation.SpouseMaternalName = viewModel.SpouseMaternalName;
                laborInformation.SpouseLeDni = viewModel.SpouseLeDni;
                laborInformation.SpouseEmail = viewModel.SpouseEmail;
                laborInformation.SpouseOcupation = viewModel.SpouseOcupation;
                laborInformation.SpouseWorkPlace = viewModel.SpouseWorkPlace;
                laborInformation.SpousePhoneNumber = viewModel.SpousePhoneNumber;

                laborInformation.MarriageCertificateNumber = viewModel.MarriageCertificateNumber;


            }
            else
            {
                laborInformation.SpouseName = null;
                laborInformation.SpouseBirthDate = null;
                laborInformation.SpousePaternalName = null;
                laborInformation.SpouseMaternalName = null;
                laborInformation.SpouseLeDni = null;
                laborInformation.SpouseEmail = null;
                laborInformation.SpouseOcupation = null;
                laborInformation.SpouseWorkPlace = null;
                laborInformation.SpousePhoneNumber = null;

                laborInformation.MarriageCertificateNumber = null;
                laborInformation.MarriageDate = null;
            }


            laborInformation.WorkerCode = viewModel.WorkerCode;
            laborInformation.PlaceCode = viewModel.PlaceCode;
            laborInformation.LaborType = viewModel.LaborType;
            laborInformation.EntryDate = !string.IsNullOrWhiteSpace(viewModel.EntryDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.EntryDate) : (DateTime?)null;

            //Datos Familiares

            if (viewModel.BeneficiaryStatementFile != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                await TryToDeleteFile(storage, laborInformation.BeneficiaryStatementFile);
                laborInformation.BeneficiaryStatementFile = await GetDocumentUrl(storage, viewModel.BeneficiaryStatementFile);
            }

            laborInformation.BeneficiaryStatementDescription = viewModel.BeneficiaryStatementDescription;


            if (viewModel.BankAccountInformations != null)
            {
                var bankAccounts = await _workerBankAccountInformationService.GetAllByWorker(laborInformation.Id);

                if (bankAccounts.Count > 0) _workerBankAccountInformationService.RemoveRange(bankAccounts);

                var newBankAccounts = new List<WorkerBankAccountInformation>();

                foreach (var bankAccount in viewModel.BankAccountInformations)
                {
                    var newBankAccountInformation = new WorkerBankAccountInformation
                    {
                        AccountNumber = bankAccount.AccountNumber,
                        CCI = bankAccount.CCI,
                        BankId = bankAccount.BankId,
                        WorkerLaborInformationId = laborInformation.Id
                    };
                    newBankAccounts.Add(newBankAccountInformation);
                }

                await _workerBankAccountInformationService.AddRange(newBankAccounts);
            }

            await _workerFamilyInformationService.RemoveRangeByUserId(id);

            if (viewModel.Family != null)
            {
                var workerFamilyInformations = new List<WorkerFamilyInformation>();

                foreach (var family in viewModel.Family)
                {
                    var newWorkerFamilyInformation = new WorkerFamilyInformation
                    {
                        Name = family.Name,
                        PaternalName = family.PaternalName,
                        MaternalName = family.MaternalName,
                        DniOtherDoc = family.DniOtherDoc,
                        HasDiscapacity = family.HasDiscapacity,
                        Sex = family.Sex,
                        Relationship = family.Relationship,
                        IsAlive = family.IsAlive,
                        WorkerLaborInformationId = laborInformation.Id,
                    };

                    if (!string.IsNullOrEmpty(family.BirthDate))
                    {
                        newWorkerFamilyInformation.BirthDate = ConvertHelpers.DatepickerToUtcDateTime(family.BirthDate);
                    }

                    workerFamilyInformations.Add(newWorkerFamilyInformation);
                }
                await _workerFamilyInformationService.AddRange(workerFamilyInformations);
            }

            if (viewModel.EntryFile != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                await TryToDeleteFile(storage, laborInformation.EntryFile);
                laborInformation.EntryFile = await GetDocumentUrl(storage, viewModel.EntryFile);
            }

            if (viewModel.BloodFile != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                await TryToDeleteFile(storage, laborInformation.BloodFile);
                laborInformation.BloodFile = await GetDocumentUrl(storage, viewModel.BloodFile);
            }

            //Redes Sociales
            if (!string.IsNullOrEmpty(viewModel.FacebookUrl))
                laborInformation.FacebookUrl = viewModel.FacebookUrl;
            if (!string.IsNullOrEmpty(viewModel.TwitterUrl))
                laborInformation.TwitterUrl = viewModel.TwitterUrl;
            if (!string.IsNullOrEmpty(viewModel.LinkedinUrl))
                laborInformation.LinkedinUrl = viewModel.LinkedinUrl;

            //tab de investigacion
            laborInformation.HasRenacyt = viewModel.HasRenacyt;
            if (viewModel.HasRenacyt)
                laborInformation.RenacytCode = viewModel.RenacytCode;
            else
                laborInformation.RenacytCode = null;

            laborInformation.HasConcytec = viewModel.HasConcytec;
            if (viewModel.HasConcytec)
                laborInformation.ConcytecCode = viewModel.ConcytecCode;
            else
                laborInformation.ConcytecCode = null;


            laborInformation.AcademicDepartmentId = viewModel.AcademicDepartment;
            laborInformation.CampusId = viewModel.Campus;
            laborInformation.BuildingId = viewModel.Building;

            laborInformation.WorkerLaborCategoryId = viewModel.LaborCategory;
            laborInformation.WorkerLaborRegimeId = viewModel.LaborRegime;
            //Ya no vamos a guardar la condicion del trabajador esto se manejaria en otra tabla y otro vista
            laborInformation.WorkerLaborConditionId = viewModel.LaborCondition;
            laborInformation.WorkerPositionClassificationId = viewModel.PositionClassification;
            laborInformation.WorkerCapPositionId = viewModel.CapPosition;

            laborInformation.WorkerManagementPositionId = viewModel.ManagementPosition;

            var bcountry = await _countryService.Get(viewModel.BirthCountryCode.Value);

            laborInformation.BirthCountryId = bcountry.Id;
            laborInformation.BirthDepartmentId = viewModel.BirthDepartmentId;
            laborInformation.BirthProvinceId = viewModel.BirthProvinceId;
            laborInformation.BirthDistrictId = viewModel.BirthDistrictId;

            var rcountry = await _countryService.Get(viewModel.ResidenceCountryCode.Value);

            laborInformation.ResidenceCountryId = rcountry.Id;
            laborInformation.ResidenceDepartmentId = viewModel.ResidenceDepartmentId;
            laborInformation.ResidenceProvinceId = viewModel.ResidenceProvinceId;
            laborInformation.ResidenceDistrictId = viewModel.ResidenceDistrictId;

            if (user.UserDependencies != null && user.UserDependencies.Count > 0)
                _userDependencyService.RemoveRange(user.UserDependencies);

            if (viewModel.SelectedDependencies != null)
                await _userDependencyService.AddRange(viewModel.SelectedDependencies.Select(x => new UserDependency { UserId = user.Id, DependencyId = x }));

            #region Pendiente Nuevo Cambio

            var activeTerm = await _termService.GetActiveTerm();

            if (activeTerm == null)
                return BadRequest("No existe un periodo activo");

            //Si ya existe un Historico para el Term Actual, sobrescribimos, si no creamos
            var workerLaborTermInformation = await _workerLaborTermInformationService.GetByUserIdAndActiveTerm(user.Id);
            //var workerLaborTermInformation = await _context.WorkerLaborTermInformations.Where(x => activeTerm.Id == x.TermId && x.UserId == user.Id).FirstOrDefaultAsync();
            if (workerLaborTermInformation == null)
            {
                var newWorkerLaborTermInformation = new WorkerLaborTermInformation
                {
                    TermId = activeTerm.Id,
                    UserId = user.Id,
                    WorkerCapPositionId = viewModel.CapPosition,
                    WorkerLaborCategoryId = viewModel.LaborCategory,
                    WorkerLaborConditionId = viewModel.LaborCondition,
                    WorkerLaborRegimeId = viewModel.LaborRegime,
                    //WorkerManagementPositionId = viewModel.ManagementPosition,
                    WorkerPositionClassificationId = viewModel.PositionClassification
                };
                await _workerLaborTermInformationService.Add(newWorkerLaborTermInformation);
            }
            else
            {
                workerLaborTermInformation.TermId = activeTerm.Id;
                workerLaborTermInformation.UserId = user.Id;
                workerLaborTermInformation.WorkerCapPositionId = viewModel.CapPosition;
                workerLaborTermInformation.WorkerLaborCategoryId = viewModel.LaborCategory;
                workerLaborTermInformation.WorkerLaborConditionId = viewModel.LaborCondition;
                workerLaborTermInformation.WorkerLaborRegimeId = viewModel.LaborRegime;
                //workerLaborTermInformation.WorkerManagementPositionId = viewModel.ManagementPosition;
                workerLaborTermInformation.WorkerPositionClassificationId = viewModel.PositionClassification;
                await _workerLaborTermInformationService.Update(workerLaborTermInformation);
            }

            await _workerLaborInformationService.Update(laborInformation);

            #endregion
            return Ok();
        }


        /// <summary>
        /// Genera un PDF con la carga academica del docente
        /// </summary>
        /// <param name="teacherId">Identificador unico del docente</param>
        /// <returns></returns>
        [HttpGet("ficha-de-datos/{id}/carga-academica")]
        public async Task<IActionResult> ReportAcademicCharge(string teacherId)
        {
            var model = new AcademicChargeReportViewModel();
            var term = await _termService.GetActiveTerm();

            model.HeaderText = "VICERRECTORADO ACADÉMICO";

            model.Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");
            model.academicYear = term.Year;
            model.cycle = term.Number;
            model.term = term.Name;

            var teacher = await _teacherService.GetAsync(teacherId);
            teacher.User = await _userService.Get(teacherId);

            ///////////////////////////////////
            if (teacher.AcademicDepartmentId.HasValue && teacher.AcademicDepartmentId != Guid.Empty)
            {
                var academicdepartment = await _academicDepartmentService.Get(teacher.AcademicDepartmentId.Value);
                if (academicdepartment != null)
                {
                    model.academicDepartment = academicdepartment.Name;
                    var faculty = await _facultyService.Get(academicdepartment.FacultyId);
                    model.facultyTeacher = faculty.Name;
                }
            }
            ///////////////////////////////////
            model.fullName = teacher.User.FullName;
            model.teachercode = teacher.User.UserName;
            model.dedication = teacher.TeacherDedication != null ? teacher.TeacherDedication.Name : "-";
            model.condition = "Sin Asignar";
            model.category = "Sin Asignar";
            model.teacherName = teacher.User.FullName;
            var workerLaborInformation = await _workerLaborInformationService.GetByUserId(teacherId);

            if (workerLaborInformation != null)
            {
                if (workerLaborInformation.WorkerLaborConditionId.HasValue)
                    workerLaborInformation.WorkerLaborCondition = await _workerLaborConditionService.Get(workerLaborInformation.WorkerLaborConditionId.Value);

                if (workerLaborInformation.WorkerLaborCategoryId.HasValue)
                    workerLaborInformation.WorkerLaborCategory = await _workerLaborCategoryService.GetAsync(workerLaborInformation.WorkerLaborCategoryId.Value);

                if (workerLaborInformation.WorkerLaborCategory != null)
                    model.category = workerLaborInformation.WorkerLaborCategory.Name;

                if (workerLaborInformation.WorkerLaborCondition != null)
                    model.condition = workerLaborInformation.WorkerLaborCondition.Name;

                if (workerLaborInformation.AcademicDepartmentId.HasValue)
                {
                    var academicDepartment = await _academicDepartmentService.Get(workerLaborInformation.AcademicDepartmentId.Value);
                    model.academicDepartment = academicDepartment.Name;
                    model.facultyTeacher = academicDepartment.Faculty?.Name;
                }
            }
            else
            {
                model.academicDepartment = string.IsNullOrEmpty(model.academicDepartment) ? "-" : model.academicDepartment;
                model.facultyTeacher = string.IsNullOrEmpty(model.facultyTeacher) ? "-" : model.facultyTeacher;
            }

            var sections = await _teacherScheduleService.GetAllAsTemplateA(term.Id, teacherId);

            Int16 cont = 0;
            Decimal sumatot = 0M;

            foreach (var sect in sections)
            {
                cont++;
                model.Sections.Add(new SectionViewModel
                {
                    SectionId = sect.SectionId,
                    counter = "L" + cont,
                    course = sect.Course,
                    section = sect.Section,
                    classroom = sect.Classroom,
                    career = sect.Career,
                    AcademicYears = sect.AcademicYear,
                    students = sect.Students,
                    hourPractice = sect.PracticalHours.ToString("0.00"),
                    hourPracticeNumber = sect.PracticalHours,
                    hourTeoric = sect.TeoricHours.ToString("0.00"),
                    hourTeoricNumber = sect.TeoricHours,
                    totalHoursNumber = (sect.PracticalHours + sect.TeoricHours),
                    totalHours = (sect.PracticalHours + sect.TeoricHours).ToString("0.00"),
                    CourseTermModality = sect.CourseTermModality,
                });
                sumatot += (Decimal)(sect.PracticalHours + sect.TeoricHours);
            }

            var extraTeachingLoad = await _extraTeachingLoadService.GetExtraTeachingLoad(term.Id, teacherId);

            if (extraTeachingLoad != null)
            {
                if (extraTeachingLoad.EvaluationHours != 0)
                {
                    model.Sections.Add(new SectionViewModel
                    {
                        course = "HORAS DE EVALUACIÓN",
                        AcademicYears = "-",
                        students = 0,
                        SectionId = Guid.NewGuid(),
                        section = "-",
                        turn = "-",
                        career = "-",
                        CourseTermModality = "-",
                        totalHoursNumber = (double)extraTeachingLoad.EvaluationHours,
                        totalHours = extraTeachingLoad.EvaluationHours.ToString("0.00")
                    });

                    sumatot += extraTeachingLoad.EvaluationHours;
                }

                if (extraTeachingLoad.OtherAcademicActivities != 0)
                {
                    model.Sections.Add(new SectionViewModel
                    {
                        course = "OTRAS ACTIVIDADES ACADÉMICAS",
                        AcademicYears = "-",
                        students = 0,
                        SectionId = Guid.NewGuid(),
                        section = "-",
                        turn = "-",
                        career = "-",
                        CourseTermModality = "-",
                        totalHoursNumber = (double)extraTeachingLoad.OtherAcademicActivities,
                        totalHours = extraTeachingLoad.OtherAcademicActivities.ToString("0.00")
                    });

                    sumatot += extraTeachingLoad.OtherAcademicActivities;
                }
            }

            model.totalHorasLectivas = sumatot.ToString("0.00");
            model.totalHoras = sumatot;
            var nonActivities = await _nonTeachingLoadService.GetAll(teacherId, termId: term.Id);

            sumatot = 0;
            foreach (var na in nonActivities)
            {
                cont++;
                //var hours = (decimal)TimeSpan.FromMinutes(na.Minutes).TotalHours;
                var hours = (decimal)na.NonTeachingLoadSchedules.Sum(x => (x.EndTime.ToLocalTimeSpanUtc().Subtract(x.StartTime.ToLocalTimeSpanUtc()).TotalHours));

                model.NonActivities.Add(new NonActivityViewModel
                {
                    Resolution = na.Resolution,
                    Location = na.Location,
                    StartDate = na.StartDate.HasValue ? na.StartDate.Value.ToLocalDateFormat() : " ",
                    EndDate = na.EndDate.HasValue ? na.EndDate.Value.ToLocalDateFormat() : " ",
                    Category = na.TeachingLoadType.Category,
                    Name = na.Name,
                    Unit = na.TeachingLoadType.Name,
                    Hours = hours.ToString("0.00"),
                    Monday = na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Monday).Sum(x => (x.EndTime.ToLocalTimeSpanUtc().Subtract(x.StartTime.ToLocalTimeSpanUtc()).TotalHours)).ToString("0.00"),
                    Tuesday = na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Tuesday).Sum(x => (x.EndTime.ToLocalTimeSpanUtc().Subtract(x.StartTime.ToLocalTimeSpanUtc()).TotalHours)).ToString("0.00"),
                    Wednesday = na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Wednesday).Sum(x => (x.EndTime.ToLocalTimeSpanUtc().Subtract(x.StartTime.ToLocalTimeSpanUtc()).TotalHours)).ToString("0.00"),
                    Thursday = na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Thursday).Sum(x => (x.EndTime.ToLocalTimeSpanUtc().Subtract(x.StartTime.ToLocalTimeSpanUtc()).TotalHours)).ToString("0.00"),
                    Friday = na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Friday).Sum(x => (x.EndTime.ToLocalTimeSpanUtc().Subtract(x.StartTime.ToLocalTimeSpanUtc()).TotalHours)).ToString("0.00"),
                    Saturday = na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Saturday).Sum(x => (x.EndTime.ToLocalTimeSpanUtc().Subtract(x.StartTime.ToLocalTimeSpanUtc()).TotalHours)).ToString("0.00"),

                    MondayRange = string.Join("<br>", na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Monday).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()}-{x.EndTime.ToLocalDateTimeFormatUtc()}").ToArray()),
                    TuesdayRange = string.Join("<br>", na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Tuesday).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()}-{x.EndTime.ToLocalDateTimeFormatUtc()}").ToArray()),
                    WednesdayRange = string.Join("<br>", na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Wednesday).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()}-{x.EndTime.ToLocalDateTimeFormatUtc()}").ToArray()),
                    ThursdayRange = string.Join("<br>", na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Thursday).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()}-{x.EndTime.ToLocalDateTimeFormatUtc()}").ToArray()),
                    FridayRange = string.Join("<br>", na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Friday).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()}-{x.EndTime.ToLocalDateTimeFormatUtc()}").ToArray()),
                    SaturdayRange = string.Join("<br>", na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Saturday).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()}-{x.EndTime.ToLocalDateTimeFormatUtc()}").ToArray()),
                });
                sumatot += hours;
            }

            model.totalHorasNoLectivas = sumatot.ToString("0.00");
            model.totalHoras += sumatot;
            model.Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            //Schedule Parameters
            model.ScheduleParameters = new List<(TimeSpan, TimeSpan, string)>();
            int start_time = 7;
            int end_time = 23;

            for (int i = start_time; i < end_time; i++)
            {
                model.ScheduleParameters.Add((new TimeSpan(0, i, 0, 0, 0), new TimeSpan(0, i + 1, 0, 0), $"{i:00}.00 - {i + 1:00}.00"));
            }

            var restes = await _classScheduleService.GetAllAsModelA(term.Id, teacherId);

            var restesList = restes.ToList();

            foreach (var item in restes)
            {
                var hourStarTime = item.StartTime.Hours;
                var hourEndTime = item.EndTime.Minutes > 0 ? item.EndTime.Hours + 1 : item.EndTime.Hours;

                var hourStarTimeLocal = item.StartTime.ToLocalTimeSpanUtc().Hours;
                var hourEndTimeLocal = item.EndTime.Minutes > 0 ? item.EndTime.ToLocalTimeSpanUtc().Hours + 1 : item.EndTime.ToLocalTimeSpanUtc().Hours;

                var totalParts = hourEndTimeLocal - hourStarTimeLocal;
                if (totalParts > 1)
                {
                    var tpmTimeSpam = new TimeSpan(hourStarTime, 0, 0);

                    for (int i = 0; i < totalParts; i++)
                    {
                        var startTime = new TimeSpan();
                        var entTime = new TimeSpan();

                        if (i == 0)
                        {
                            tpmTimeSpam = tpmTimeSpam.Add(TimeSpan.FromHours(1));
                            startTime = item.StartTime;
                            entTime = tpmTimeSpam;
                        }
                        else if (i != totalParts - 1)
                        {
                            startTime = tpmTimeSpam;
                            tpmTimeSpam = tpmTimeSpam.Add(TimeSpan.FromHours(1));
                            entTime = tpmTimeSpam;
                        }
                        else
                        {
                            startTime = tpmTimeSpam;
                            entTime = item.EndTime;
                        }

                        restesList.Add(new REPOSITORY.Repositories.Intranet.Templates.ClassSchedule.ClassScheduleTemplateA
                        {
                            SectionId = item.SectionId,
                            Code = item.Code,
                            EndTime = entTime,
                            StartTime = startTime,
                            WeekDay = item.WeekDay,
                        });
                    }

                    restesList.Remove(item);
                }
            }

            var classSchedule = restesList.Select(x => new ClassSchedule
            {
                StartTime = x.StartTime,
                StartTimeLocal = x.StartTime.ToLocalTimeSpanUtc(),
                Code = x.Code,
                EndTime = x.EndTime,
                EndTimeLocal = x.EndTime.ToLocalTimeSpanUtc(),
                //TimeText = x.TimeText,
                SectionId = x.SectionId,
                TimeText = $"{x.StartTime.ToLocalDateTimeFormatUtc()} - {x.EndTime.ToLocalDateTimeFormatUtc()}",
                WeekDay = x.WeekDay,
            }).ToList();
            model.ClassSchedules = classSchedule;

            var earlyShiftEnd = await _configurationService.GetByKey(ConstantHelpers.Configuration.TeacherManagement.EARLY_SHIFT_END);
            var lateShiftEnd = await _configurationService.GetByKey(ConstantHelpers.Configuration.TeacherManagement.LATE_SHIFT_END);
            var nightShiftEnd = await _configurationService.GetByKey(ConstantHelpers.Configuration.TeacherManagement.NIGHT_SHIFT_END);

            var shifts = new List<Tuple<TimeSpan, string>>();
            if (earlyShiftEnd != null && !string.IsNullOrEmpty(earlyShiftEnd.Value))
                shifts.Add(new Tuple<TimeSpan, string>(ConvertHelpers.TimepickerToTimeSpan(earlyShiftEnd.Value), "M"));

            if (lateShiftEnd != null && !string.IsNullOrEmpty(lateShiftEnd.Value))
                shifts.Add(new Tuple<TimeSpan, string>(ConvertHelpers.TimepickerToTimeSpan(lateShiftEnd.Value), "T"));

            if (nightShiftEnd != null && !string.IsNullOrEmpty(nightShiftEnd.Value))
                shifts.Add(new Tuple<TimeSpan, string>(ConvertHelpers.TimepickerToTimeSpan(nightShiftEnd.Value), "N"));

            model.Sections = model.Sections
                //.GroupBy(x => new { x.section, x.classroom, x.course, x.career })
                .GroupBy(x => x.SectionId)
                .Select(x => new SectionViewModel
                {
                    course = x.Select(y => y.course).FirstOrDefault(),
                    section = x.Select(y => y.section).FirstOrDefault(),
                    classroom = x.Select(y => y.classroom).FirstOrDefault(),
                    //course = x.Key.course,
                    //section = x.Key.section,
                    //classroom = x.Key.classroom,
                    AcademicYears = x.Select(x => x.AcademicYears).FirstOrDefault(),
                    career = x.Select(y => y.career).FirstOrDefault(),
                    year = term.Year,
                    students = x.Select(y => y.students).FirstOrDefault(),
                    hourPractice = x.Select(y => y.hourPracticeNumber).Sum().ToString("0.00"),
                    hourTeoric = x.Select(y => y.hourTeoricNumber).Sum().ToString("0.00"),
                    totalHours = x.Select(y => y.totalHoursNumber).Sum().ToString("0.00"),
                    turn = GetClassShift(classSchedule.Where(z => z.SectionId == x.Select(y => y.SectionId).FirstOrDefault())
                    .Select(x => x.StartTimeLocal).FirstOrDefault(), shifts),
                    CourseTermModality = x.Select(y => y.CourseTermModality).FirstOrDefault()
                })
                .ToList();

            model.AuthoritySignature = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.IntranetManagement.DOCUMENT_ACADEMIC_CHARGE);

            Type thisType = this.GetType();
            MethodInfo theMethod = thisType.GetMethod(_appConfig.AcademicChargeReport, BindingFlags.NonPublic | BindingFlags.Instance);
            var obj = new List<object>();
            obj.Add(term.Id);
            obj.Add(teacher);
            obj.Add(model);
            return await (Task<IActionResult>)theMethod.Invoke(this, obj.ToArray());
        }

        #region -- Retirement System History --
        /// <summary>
        /// Obtiene el historial del sistema de Retiro de Pensiones
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("ficha-datos/{id}/sistema-retiro/historial")]
        public async Task<IActionResult> GetRetirementSystemHistory(string id)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _workerRetirementSystemHistoryService.GetWorkerRetirementSystemHistoryDatatable(parameters, id);
            return Ok(result);
        }

        /// <summary>
        /// Agrega un sistema de retido de pensiones al historial
        /// </summary>
        /// <param name="model">Model que contiene los parametros del nuevo historial</param>
        /// <returns></returns>
        [HttpPost("ficha-datos/{id}/sistema-retiro/agregar")]
        public async Task<IActionResult> AddRetirementSystem(WorkerRetirementSystemViewModel model)
        {
            if (string.IsNullOrEmpty(model.UserId))
                return BadRequest($"No se ecuentra al usuario seleccionado.");

            if (model.RetirementSystem == ConstantHelpers.RETIREMENT_SYSTEM.AFP)
            {
                if (!model.PrivateManagementPensionFundId.HasValue || model.PrivateManagementPensionFundId == Guid.Empty)
                    return BadRequest("Es necesario seleccionar la afiliadora.");

                if (string.IsNullOrEmpty(model.AfpUserCode))
                    return BadRequest("Es necesario ingresar el CUSPP.");
            }
            else
            {
                model.PrivateManagementPensionFundId = null;
                model.AfpUserCode = null;
            }

            var joiningDate = string.IsNullOrEmpty(model.JoiningDate) ? DateTime.UtcNow : ConvertHelpers.DatepickerToUtcDateTime(model.JoiningDate);
            DateTime? leavingDate = null;
            if (!string.IsNullOrEmpty(model.LeavingDate))
                leavingDate = ConvertHelpers.DatepickerToUtcDateTime(model.LeavingDate);

            var retirementSystem = new WorkerRetirementSystemHistory
            {
                UserId = model.UserId,
                Active = true,
                AfpUserCode = model.AfpUserCode,
                JoiningDate = joiningDate,
                LeavingDate = leavingDate,
                PrivateManagementPensionFundId = model.PrivateManagementPensionFundId,
                RetirementSystem = model.RetirementSystem
            };

            await _workerRetirementSystemHistoryService.InsertWorkerRetirementSystem(retirementSystem);
            return Ok();
        }

        /// <summary>
        /// Obtieen un sistema de retiro de pensiones de un usuario en especifico
        /// </summary>
        /// <param name="retirementSystemId">Identificador del sistema de retiro de pensiones</param>
        /// <returns></returns>
        [HttpGet("ficha-datos/{id}/sistema-retiro/get/{retirementSystemId}")]
        public async Task<IActionResult> GetRetirementSystem(Guid retirementSystemId)
        {
            var entity = await _workerRetirementSystemHistoryService.Get(retirementSystemId);
            if (entity is null)
                return BadRequest("No se encontró el registro seleccionado.");

            var result = new
            {
                entity.Id,
                joiningDate = entity.JoiningDate.ToLocalDateFormat(),
                leavingDate = entity.LeavingDate.ToLocalDateFormat(),
                entity.PrivateManagementPensionFundId,
                entity.RetirementSystem,
                entity.Active,
                entity.AfpUserCode
            };

            return Ok(result);
        }


        /// <summary>
        /// Actualiza el historial del sistema de retiro de pensiones
        /// </summary>
        /// <param name="model">Modelo que contiene los cambios en el historial del sistema de retiro de pensiones</param>
        /// <returns></returns>
        [HttpPost("ficha-datos/{id}/sistema-retiro/actualizar")]
        public async Task<IActionResult> GetRetirementSystem(WorkerRetirementSystemViewModel model)
        {
            if (string.IsNullOrEmpty(model.UserId))
                return BadRequest($"No se ecuentra al usuario seleccionado.");

            if (model.RetirementSystem == ConstantHelpers.RETIREMENT_SYSTEM.AFP)
            {
                if (!model.PrivateManagementPensionFundId.HasValue || model.PrivateManagementPensionFundId == Guid.Empty)
                    return BadRequest("Es necesario seleccionar la afiliadora.");

                if (string.IsNullOrEmpty(model.AfpUserCode))
                    return BadRequest("Es necesario ingresar el CUSPP.");
            }
            else
            {
                model.PrivateManagementPensionFundId = null;
                model.AfpUserCode = null;
            }

            var joiningDate = string.IsNullOrEmpty(model.JoiningDate) ? DateTime.UtcNow : ConvertHelpers.DatepickerToUtcDateTime(model.JoiningDate);
            DateTime? leavingDate = null;
            if (!string.IsNullOrEmpty(model.LeavingDate))
                leavingDate = ConvertHelpers.DatepickerToUtcDateTime(model.LeavingDate);

            var entity = await _workerRetirementSystemHistoryService.Get(model.Id.Value);

            if (model.Active)
            {
                if (await _workerRetirementSystemHistoryService.AnyActiveByUser(model.UserId, model.Id))
                    return BadRequest("El usuario ya tiene un sistema de pensiones activo.");
            }

            if (entity == null)
                return BadRequest("No se encontró el registro seleccionado");

            entity.UserId = model.UserId;
            entity.Active = model.Active;
            entity.AfpUserCode = model.AfpUserCode;
            entity.JoiningDate = joiningDate;
            entity.LeavingDate = leavingDate;
            entity.PrivateManagementPensionFundId = model.PrivateManagementPensionFundId;
            entity.RetirementSystem = model.RetirementSystem;

            await _workerRetirementSystemHistoryService.Update(entity);
            return Ok();
        }

        #endregion

        #region CamposAdministrables

        /// <summary>
        /// Agrega los campos administrables que existen en la vista de ficha de datos
        /// </summary>
        /// <param name="model">Model con la configuracion de cada campo administrable</param>
        /// <returns></returns>
        [HttpPost("campos-administrables/guardar")]
        public async Task<IActionResult> AddManagementType(GenericManagementTypeViewModel model)
        {
            /*Tipos:
             * 1 AFP
             * 2 Tipo Licencia/Permiso
             * 3 Tipo de Beneficio
             * 4 Tipo de Participacion
             * 5 Institucion
             */

            string trimName = model.Name.Trim();

            switch (model.Type)
            {
                case 1:
                    if (await _privateManagementPensionFundService.AnyByName(trimName)) return BadRequest("El nombre de la AFP ya existe");
                    await _privateManagementPensionFundService.Insert(new PrivateManagementPensionFund
                    {
                        Name = model.Name
                    });
                    break;
                case 2:
                    if (await _licenseResolutionTypeService.AnyByName(trimName)) return BadRequest("El nombre del tipo de licencia ya existe");
                    await _licenseResolutionTypeService.Insert(new LicenseResolutionType
                    {
                        Name = model.Name
                    });
                    break;
                case 3:
                    if (await _benefitTypeService.AnyByName(trimName)) return BadRequest("Ya existe un Tipo de Beneficio con este Nombre");
                    await _benefitTypeService.Insert(new BenefitType
                    {
                        Name = model.Name
                    });
                    break;
                case 4:
                    if (await _investigationParticipationTypeService.AnyByName(trimName)) return BadRequest("El nombre del Tipo de Participación ya existe");
                    await _investigationParticipationTypeService.Insert(new InvestigationParticipationType
                    {
                        Name = model.Name
                    });
                    break;
                case 5:
                    if (await _institutionService.AnyByName(trimName)) return BadRequest("Ya existe una insittucion con este Nombre");
                    await _institutionService.Insert(new Institution
                    {
                        Name = model.Name
                    });
                    break;
                default:
                    return BadRequest("Sucedio un error");
            }
            return Ok();
        }


        #endregion

        #region -- Academic Charge --

        private string GetClassShift(TimeSpan startTime, List<Tuple<TimeSpan, string>> shifts)
        {
            foreach (var item in shifts)
            {
                if (startTime < item.Item1)
                    return item.Item2;
            }

            return "-";
        }

        private async Task<IActionResult> ReportFormat1(Guid termId, ENTITIES.Models.Generals.Teacher teacher, AcademicChargeReportViewModel model)
        {
            var rest = await _teacherSectionService.GetAllAsModelCByTermId(termId, teacher.CareerId, teacherId: teacher.UserId);
            model.List = rest.Select(x => new Report3Row
            {
                ClassRoomName = x.ClassRoomName,
                HT = x.HT,
                HP = x.HP,
                HS = x.HS,
                HV = x.HV,
                Group = x.Group,
                Cycle = x.Cycle,
                AcademicDepartment = x.AcademicDepartment,
                Category = x.Category,
                Condition = x.Condition,
                Course = x.Course,
                Grade = x.Grade,
                CourseCode = x.CourseCode,
                CareerCode = x.CareerCode,
                CourseArea = x.CourseArea,
                CourseName = x.CourseName,
                Teacher = x.Teacher,
                TotalHours = x.TotalHours,
                Turn = x.Turn,
                NumberStudents = x.NumberStudents,
                Section = x.Section,
                SessionTypeTemplates = x.SessionTypes.Select(y => new SessionTypeTemplate
                {
                    WeekDay = y.WeekDay,
                    Duration = y.Duration.ToString("0.00"),
                    Range = $"{y.StartTime.ToLocalDateTimeUtc():HH:mm} - {y.EndTime.ToLocalDateTimeUtc():HH:mm}",
                    SessionType = y.SessionType
                }).ToList(),
                Monday = x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.MONDAY)
                                .Select(y => ($"{y.StartTime.ToLocalDateTimeUtc():HH:mm} - {y.EndTime.ToLocalDateTimeUtc():HH:mm}"))
                                .FirstOrDefault() ?? "",
                Tuesday = x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.TUESDAY)
                                .Select(y => ($"{y.StartTime.ToLocalDateTimeUtc():HH:mm} - {y.EndTime.ToLocalDateTimeUtc():HH:mm}"))
                                .FirstOrDefault() ?? "",
                Wednesday = x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.WEDNESDAY)
                                .Select(y => ($"{y.StartTime.ToLocalDateTimeUtc():HH:mm} - {y.EndTime.ToLocalDateTimeUtc():HH:mm}"))
                                .FirstOrDefault() ?? "",
                Thursday = x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.THURSDAY)
                                .Select(y => ($"{y.StartTime.ToLocalDateTimeUtc():HH:mm} - {y.EndTime.ToLocalDateTimeUtc():HH:mm}"))
                                .FirstOrDefault() ?? "",
                Friday = x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.FRIDAY)
                                .Select(y => ($"{y.StartTime.ToLocalDateTimeUtc():HH:mm} - {y.EndTime.ToLocalDateTimeUtc():HH:mm}"))
                                .FirstOrDefault() ?? "",
                Saturday = x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.SATURDAY)
                                .Select(y => ($"{y.StartTime.ToLocalDateTimeUtc():HH:mm} - {y.EndTime.ToLocalDateTimeUtc():HH:mm}"))
                                .FirstOrDefault() ?? "",
                /////////////////////////////
                SessionTypeMonday = x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.MONDAY)
                                .Select(y => y.SessionType)
                                .FirstOrDefault(),
                SessionTypeTuesday = x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.TUESDAY)
                                .Select(y => y.SessionType)
                                .FirstOrDefault(),
                SessionTypeWednesday = x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.WEDNESDAY)
                                .Select(y => y.SessionType)
                                .FirstOrDefault(),
                SessionTypeThursday = x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.THURSDAY)
                                .Select(y => y.SessionType)
                                .FirstOrDefault(),
                SessionTypeFriday = x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.FRIDAY)
                                .Select(y => y.SessionType)
                                .FirstOrDefault(),
                SessionTypeSaturday = x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.SATURDAY)
                                .Select(y => y.SessionType)
                                .FirstOrDefault(),
                SessionTypes = x.SessionTypes
                                .Select(y => y.SessionType)
                                .ToList(),
            }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 15, Left = 5, Right = 5 },
                DocumentTitle = $"Reporte Carga Académica",
            };
            var footerSettings = new DinkToPdf.FooterSettings
            {
                FontName = "Arial",
                FontSize = 6,
                Spacing = 10,
                Line = true,
                Left = "\nFecha de impresion: " + DateTime.UtcNow.ToLocalDateFormat(),
                Right = "Pág. [page]",
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/WorkerPersonalIdentification/Report/UnjbgAcademicChargeReport.cshtml", model);
            var partialview = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/WorkerPersonalIdentification/Report/_UnjbgAcademicChargeReportV2.cshtml", "");
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = footerSettings
            };
            var objectSettingsPartial = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = partialview,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = footerSettings
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var pdf2 = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettingsPartial }
            };

            var fileByte = _dinkConverter.Convert(pdf);
            byte[] fileByte2 = _dinkConverter.Convert(pdf2);


            var mainPdf = PdfReader.Open(new MemoryStream(fileByte), PdfDocumentOpenMode.Import);
            var partialPdf = PdfReader.Open(new MemoryStream(fileByte2), PdfDocumentOpenMode.Import);


            MemoryStream stream = new MemoryStream();
            using (PdfDocument outPdf = new PdfDocument())
            {
                outPdf.Info.Title = "Reporte de Carga Académica";
                CopyPages(mainPdf, outPdf);
                CopyPages(partialPdf, outPdf);

                outPdf.Save(stream, false);
            }

            byte[] bytes = stream.ToArray();

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            //return File(bytes, "application/pdf", "Acta de Notas.pdf");
            return File(bytes, "application/pdf");
        }
        private async Task<IActionResult> StandardFormat(Guid termId, ENTITIES.Models.Generals.Teacher teacher, AcademicChargeReportViewModel model)
        {
            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"Carga Académica de {model.teacherName}"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/WorkerPersonalIdentification/Report/StandardAcademicChargeReport.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = {
                        FontName = "Arial",
                        FontSize = 9,
                        Line = false,
                        Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                        Center = "",
                        Right = "Pag: [page]/[toPage]"
                }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            return File(fileByte, "application/pdf");
        }
        #endregion

        /// <summary>
        /// Obtiene los hijos de un usuario y su informacio
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet("ficha-de-datos/{id}/familia")]
        public async Task<IActionResult> GetFamilyInformation(Guid id)
        {
            var result = await _workerFamilyInformationService.GetFamilyMembers(id);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la informacion bancaria de un usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("ficha-de-datos/{id}/informacionBancaria")]
        public async Task<IActionResult> GetBankAccountInformation(Guid id)
        {
            var bankAccount = await _workerBankAccountInformationService.GetAllByWorker(id);
            var result = bankAccount
                    .Select(x => new
                    {
                        x.AccountNumber,
                        x.CCI,
                        x.BankId
                    }).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Agrega un banco
        /// </summary>
        /// <param name="model">Modelo del banco</param>
        /// <returns></returns>
        [HttpPost("bank/agregar")]
        public async Task<IActionResult> AddBank(BankViewModel model)
        {
            if (string.IsNullOrEmpty(model.Code)) return BadRequest("Debe escribir un código para el Banco");

            if (string.IsNullOrEmpty(model.Name)) return BadRequest("Debe escribir un nombre para el Banco");

            var bank = new Bank
            {
                Code = model.Code,
                Name = model.Name
            };

            await _bankService.Insert(bank);

            return Ok();
        }

        #region Helpers

        [NonAction]
        private static async Task<string> GetDocumentUrl(CloudStorageService storage, IFormFile file)
        {
            return await storage.UploadFile(file.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PERSONAL_DOCUMENTS,
                Path.GetExtension(file.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.SCALE);
        }

        [NonAction]
        private static async Task TryToDeleteFile(CloudStorageService storage, string file)
        {
            if (!string.IsNullOrWhiteSpace(file))
                await storage.TryDelete(file, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PERSONAL_DOCUMENTS);
        }

        [NonAction]
        private void CopyPages(PdfDocument from, PdfDocument to)
        {
            for (int i = 0; i < from.PageCount; i++)
            {
                to.AddPage(from.Pages[i]);
            }
        }
        #endregion
    }
}
