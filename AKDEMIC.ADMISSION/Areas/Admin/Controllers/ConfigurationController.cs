using AKDEMIC.ADMISSION.Areas.Admin.ViewModels.ConfigurationViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Admin")]
    [Route("admin/configuracion")]
    public class ConfigurationController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public ConfigurationController(
            IConfigurationService configurationService,
            IOptions<CloudStorageCredentials> storageCredentials
            ) : base(configurationService)
        {
            _storageCredentials = storageCredentials;
        }

        /// <summary>
        /// Obtiene la vista inicial de configuración para el sistema.
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            var values = await _configurationService.GetDataDictionary();
            var paymentBank = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PAYMENT_BANK)) ? 1 : 0;
            var bankCode = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.BANK_CODE);
            var universityCode = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.UNIVERSITY_CODE);
            var privateSchoolPayment = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.TYPE_OF_SCHOOL_PAYMENT));

            var vocacionaltestrequiredflag = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.VOCATIONAL_TEST_REQUIRED_FLAG));
            var vocacionaltestvisibilityflag = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.VOCATIONAL_TEST_VISIBILITY_FLAG));

            //var postulantCodeCareerFlag = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_CODE_CAREER_CODE_FLAG));
            //var postulantCodeDocumentFlag = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_CODE_DOCUMENT_FLAG));
            //var postulantCodeCorrelativeDigits = byte.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_CODE_CORRELATIVE_DIGITS));

            var admissionTiebreakerModality = byte.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.ADMISSION_TIEBREAKER_MODALITY));

            var proofofincomepickuptime = byte.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PROOF_OF_IMCOME_PICK_UP_TIME));

            var folderForUserImages = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES));
            var folderForUserImagesPath = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES_PATH);
            var folderForUserImagesExtension = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES_EXTENSION);

            var folderForFingerprintImagesPath = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_FINGERPRINT_IMAGES_PATH);
            var folderForFingerprintImagesExtension = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_FINGERPRINT_IMAGES_EXTENSION);

            var AdmissionFolder = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.VALIDATE_ADMISSION_FOLDER));

            var en = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_CHANNEL_POSTULANT_INSCRIPTION);
            var enableChannel = bool.Parse(string.IsNullOrEmpty(en) ? "false" : en);
            var teacherAssignment = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.ENABLE_RANDOM_TEACHER_ASSIGNMENT));
            var postulantDocument = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.ENABLE_POSTULANT_UPLOAD_DOCUMENT));

            var PostulantPicture = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_PICTURE));
            var postulantPictureRequired = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_PICTURE_REQUIRED));
            //var universityPreparationVisibilityflag = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.UNIVERSITY_PREPARATION_VISIBILITY_FLAG));

            var previousPaymentTypeSelect = byte.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PREVIOUS_PAYMENT_TYPE));

            //constancia
            var header = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.HEADER_ADMISSION_RECORD);
            var subheader = GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.SUBHEADER_ADMISSION_RECORD);

            var postulantCodeFormat = GetConfigurationValue(values, ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_CODE_FORMAT);

            var excontemporaryConcept = GetConfigurationValue(values, ConstantHelpers.Configuration.AdmissionManagement.EXCONTEMPORARY_CONCEPT);
            var reinscriptionConcept = GetConfigurationValue(values, ConstantHelpers.Configuration.AdmissionManagement.REINSCRIPTION_CONCEPT);

            var prospectConcept = GetConfigurationValue(values, ConstantHelpers.Configuration.AdmissionManagement.PROSPECT_CONCEPT);

            var hasProspectConcept = Guid.TryParse(prospectConcept, out var prospectConcetId);

            var termAndConditions = GetConfigurationValue(values, ConstantHelpers.Configuration.AdmissionManagement.TERMS_AND_CONDITIONS);

            var postulationCodeUsingDNI = bool.Parse(GetConfigurationValue(values, ConstantHelpers.Configuration.AdmissionManagement.POSTULATION_CODE_USING_DNI));
            var resultsType = byte.Parse(GetConfigurationValue(values, ConstantHelpers.Configuration.AdmissionManagement.ORDINARY_ADMISSION_RESULTS_TYPE));

            var postulantAssignmentType = byte.Parse(GetConfigurationValue(values, ConstantHelpers.Configuration.AdmissionManagement.EXAMN_POSTULANT_ASSIGNMENT_TYPE));

            var enableStudentInscription = bool.Parse(GetConfigurationValue(values, ConstantHelpers.Configuration.AdmissionManagement.ENABLE_STUDENT_INSCRIPTION));

            var adminDaysToShowClassroom = int.Parse(GetConfigurationValue(values, ConstantHelpers.Configuration.AdmissionManagement.ADMIN_PREVIOUS_DAYS_TO_SHOW_CLASSROOM));
            var postulantDaysToShowClassroom = int.Parse(GetConfigurationValue(values, ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_PREVIOUS_DAYS_TO_SHOW_CLASSROOM));

            var validateCepreLoad = bool.Parse(GetConfigurationValue(values, ConstantHelpers.Configuration.AdmissionManagement.VALIDATE_CEPRE_LOAD));
            var validateGraduateAdmissionType = bool.Parse(GetConfigurationValue(values, ConstantHelpers.Configuration.AdmissionManagement.VALIDATE_GRADUATE_ADMISSION_TYPE));

            var imageWidth = int.Parse(GetConfigurationValue(values, ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_INSCRIPTION_IMAGE_WIDTH));
            var imageHeight = int.Parse(GetConfigurationValue(values, ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_INSCRIPTION_IMAGE_HEIGHT));

            var swondDeclarationNoCriminalRecordDescription = GetConfigurationValue(values, ConstantHelpers.Configuration.AdmissionManagement.SWORN_DECLARATION_NO_CRIMINAL_RECORD_DESCRIPTION);

            var loginBackgroundImagePath = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.ADM_LOGIN_BACKGROUND_IMAGE);
            var postulantHandbookPath = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.ADM_POSTULANT_HANDBOOK);

            var requireAcademicProgram = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.INSCRIPTION_REQUIRE_ACADEMIC_PROGRAM));
            var examAllowChannelSelection = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.ADMISSION_EXAM_ALLOW_CHANNEL_SELECTION));

            var swornDeclarationFingerprint1 = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.SWORN_DECLARATION_FINGERPRINT_1);
            var swornDeclarationFingerprint2 = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.SWORN_DECLARATION_FINGERPRINT_2);
            var swornDeclarationOfficeText = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.SWORN_DECLARATION_OFFICE_TEXT);
            var swornDeclarationTitle = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.SWORN_DECLARATION_TITLE);

            var swornDeclarationFormat = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.SWORN_DECLARATION_FORMAT));

            var messageForYounger = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.MESSAGE_FOR_YOUNGER);

            var paymentOrderText = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PAYMENT_ORDER_TEXT);
            var approvedEmailText = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANTE_REQUIREMENTS_APPROVED_EMAIL_TEXT);
            var observedEmailText = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANTE_REQUIREMENTS_OBSERVED_EMAIL_TEXT);

            var model = new ConfigurationViewModel
            {
                PaymentBank = paymentBank,
                postulationCodeUsingDNI = postulationCodeUsingDNI,
                BankCode = bankCode,
                UniversityCode = universityCode,
                TypeOfSchoolPayment = privateSchoolPayment,
                VocacionalTestRequiredFlag = vocacionaltestrequiredflag,
                VocacionalTestVisibilityFlag = vocacionaltestvisibilityflag,
                //PostulantCodeCareerCodeFlag = postulantCodeCareerFlag,
                //PostulantCodeDocumentFlag = postulantCodeDocumentFlag,
                //PostulantCodeCorrelativeDigits = postulantCodeCorrelativeDigits,
                AdmissionTiebreakerModality = admissionTiebreakerModality,
                ProofOfIncomePickUpTime = proofofincomepickuptime,
                FolderForUsersImages = folderForUserImages,
                FolderForUsersImagesPath = folderForUserImagesPath,
                FolderForUsersImagesExtension = folderForUserImagesExtension,
                FolderForFingerprintImagesPath = folderForFingerprintImagesPath,
                FolderForFingerprintImagesExtension = folderForFingerprintImagesExtension,
                ValidateAdmissionFolder = AdmissionFolder,
                SwornDeclarationNoCriminalRecordDescription = swondDeclarationNoCriminalRecordDescription,
                EnableChannelForPostulant = enableChannel,
                EnableRandomTeacherAssignment = teacherAssignment,
                EnablePostulantUploadDocument = postulantDocument,
                PostulantPictureFlag = PostulantPicture,
                PostulantPictureRequired = postulantPictureRequired,
                //UniversityPreparationVisibilityFlag = universityPreparationVisibilityflag,
                PreviousPaymentType = previousPaymentTypeSelect,
                PreviousPaymentTypes = ConstantHelpers.PREVIOUS_PAYMENT_TYPE.VALUES.Select(x => new SelectListItem
                {
                    Value = x.Key.ToString(),
                    Text = x.Value,
                    Selected = previousPaymentTypeSelect == x.Key,
                    Disabled = x.Key == 0,
                }).ToList(),
                //constancia
                HeaderAdmissionRecord = header,
                SubheaderAdmissionRecord = subheader,
                PostulantCodeFormat = postulantCodeFormat,
                ExContemporaryConcept = excontemporaryConcept,

                ProspectConceptEnabled = hasProspectConcept,
                TermsAndConditions = termAndConditions,
                OrdinaryAdmissionResultsType = resultsType,
                EnableStudentInscription = enableStudentInscription,
                ExamnPostulantAssignmentType = postulantAssignmentType,

                AdminDaysToShowClassroom = adminDaysToShowClassroom,
                PostulantDaysToShowClassroom = postulantDaysToShowClassroom,

                ReinscriptionConceptId = reinscriptionConcept,
                ValidateCepreLoad = validateCepreLoad,
                ValidateGraduateAdmissionType = validateGraduateAdmissionType,

                InscriptionImageHeight = imageHeight,
                InscriptionImageWidth = imageWidth,

                AdmissionLoginBackgroundImagePath = loginBackgroundImagePath,
                PostulantHandbookPath = postulantHandbookPath,
                InscriptionRequireAcademicProgram = requireAcademicProgram,

                SwornDeclarationFingerPrint1 = swornDeclarationFingerprint1,
                SwornDeclarationFingerPrint2 = swornDeclarationFingerprint2,
                SwornDeclarationOfficeText = swornDeclarationOfficeText,
                SwornDeclarationOfficeTitle = swornDeclarationTitle,
                SwornDeclarationFormat = swornDeclarationFormat,
                MessageForYounger = messageForYounger,

                ExamAllowChannelSelection = examAllowChannelSelection,

                ApprovedEmailText = approvedEmailText,
                ObservedEmailText = observedEmailText,
                PaymentOrderText = paymentOrderText
            };

            if (prospectConcetId != Guid.Empty)
                model.ProspectConcept = prospectConcetId;

            return View(model);
        }

        /// <summary>
        /// Actualiza las configuraciones del sistema
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros de la configuración del sistema</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateConfigurations(ConfigurationViewModel model)
        {
            var paymentBank = Convert.ToBoolean(Convert.ToInt16(model.PaymentBank));
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PAYMENT_BANK, paymentBank.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PREVIOUS_PAYMENT_TYPE, model.PreviousPaymentType.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.BANK_CODE, model.BankCode);
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.UNIVERSITY_CODE, model.UniversityCode);
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.TYPE_OF_SCHOOL_PAYMENT, model.TypeOfSchoolPayment.ToString());

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.VOCATIONAL_TEST_VISIBILITY_FLAG, model.VocacionalTestVisibilityFlag.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.VOCATIONAL_TEST_REQUIRED_FLAG, model.VocacionalTestRequiredFlag.ToString());

            //await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_CODE_CAREER_CODE_FLAG, model.PostulantCodeCareerCodeFlag.ToString());
            //await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_CODE_DOCUMENT_FLAG, model.PostulantCodeDocumentFlag.ToString());
            //await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_CODE_CORRELATIVE_DIGITS, model.PostulantCodeCorrelativeDigits.ToString());

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.ADMISSION_TIEBREAKER_MODALITY, model.AdmissionTiebreakerModality.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PROOF_OF_IMCOME_PICK_UP_TIME, model.ProofOfIncomePickUpTime.ToString());

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES, model.FolderForUsersImages.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES_PATH, model.FolderForUsersImagesPath?.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_USERS_IMAGES_EXTENSION, model.FolderForUsersImagesExtension?.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_FINGERPRINT_IMAGES_PATH, model.FolderForFingerprintImagesPath?.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.FOLDER_FOR_FINGERPRINT_IMAGES_EXTENSION, model.FolderForFingerprintImagesExtension?.ToString());

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.VALIDATE_ADMISSION_FOLDER, model.ValidateAdmissionFolder.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_CHANNEL_POSTULANT_INSCRIPTION, model.EnableChannelForPostulant.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.ENABLE_RANDOM_TEACHER_ASSIGNMENT, model.EnableRandomTeacherAssignment.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.ENABLE_POSTULANT_UPLOAD_DOCUMENT, model.EnablePostulantUploadDocument.ToString());

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_PICTURE, model.PostulantPictureFlag.ToString());
            if (model.PostulantPictureFlag)
            {
                await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_PICTURE_REQUIRED, model.PostulantPictureRequired.ToString());
            }
            else
            {
                await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_PICTURE_REQUIRED, "false");
            }
            //await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.UNIVERSITY_PREPARATION_REQUIRED_FLAG, model.UniversityPreparationRequiredFlag.ToString());
            //constancia
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.HEADER_ADMISSION_RECORD, model.HeaderAdmissionRecord);
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.SUBHEADER_ADMISSION_RECORD, model.SubheaderAdmissionRecord);

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_CODE_FORMAT, model.PostulantCodeFormat);

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.EXCONTEMPORARY_CONCEPT, model.ExContemporaryConcept);
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.REINSCRIPTION_CONCEPT, model.ReinscriptionConceptId);

            if (model.ProspectConceptEnabled)
            {
                await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PROSPECT_CONCEPT, model.ProspectConcept.ToString());
            }
            else
            {
                await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PROSPECT_CONCEPT, "");
            }

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.TERMS_AND_CONDITIONS, model.TermsAndConditions);

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULATION_CODE_USING_DNI, model.postulationCodeUsingDNI.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.ORDINARY_ADMISSION_RESULTS_TYPE, model.OrdinaryAdmissionResultsType.ToString());

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.EXAMN_POSTULANT_ASSIGNMENT_TYPE, model.ExamnPostulantAssignmentType.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.ENABLE_STUDENT_INSCRIPTION, model.EnableStudentInscription.ToString());

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.ADMIN_PREVIOUS_DAYS_TO_SHOW_CLASSROOM, model.AdminDaysToShowClassroom.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_PREVIOUS_DAYS_TO_SHOW_CLASSROOM, model.PostulantDaysToShowClassroom.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.VALIDATE_CEPRE_LOAD, model.ValidateCepreLoad.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.VALIDATE_GRADUATE_ADMISSION_TYPE, model.ValidateGraduateAdmissionType.ToString());

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_INSCRIPTION_IMAGE_HEIGHT, model.InscriptionImageHeight.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_INSCRIPTION_IMAGE_WIDTH, model.InscriptionImageWidth.ToString());

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.SWORN_DECLARATION_NO_CRIMINAL_RECORD_DESCRIPTION, model.SwornDeclarationNoCriminalRecordDescription.ToString());

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.INSCRIPTION_REQUIRE_ACADEMIC_PROGRAM, model.InscriptionRequireAcademicProgram.ToString());

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.SWORN_DECLARATION_FINGERPRINT_1, model.SwornDeclarationFingerPrint1.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.SWORN_DECLARATION_FINGERPRINT_2, model.SwornDeclarationFingerPrint2.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.SWORN_DECLARATION_OFFICE_TEXT, model.SwornDeclarationOfficeText.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.SWORN_DECLARATION_TITLE, model.SwornDeclarationOfficeTitle.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.SWORN_DECLARATION_FORMAT, model.SwornDeclarationFormat.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.MESSAGE_FOR_YOUNGER, model.MessageForYounger);

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANTE_REQUIREMENTS_APPROVED_EMAIL_TEXT, model.ApprovedEmailText);
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANTE_REQUIREMENTS_OBSERVED_EMAIL_TEXT, model.ObservedEmailText);
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PAYMENT_ORDER_TEXT, model.PaymentOrderText);

            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.ADMISSION_EXAM_ALLOW_CHANNEL_SELECTION, model.ExamAllowChannelSelection.ToString());

            if (model.AdmissionLoginBackgroundImage != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                var imagePath = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.ADM_LOGIN_BACKGROUND_IMAGE);

                if (!string.IsNullOrEmpty(imagePath))
                    await storage.TryDelete(imagePath, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION);

                var fileUrl = await storage.UploadFile(model.AdmissionLoginBackgroundImage.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION,
                    Path.GetExtension(model.AdmissionLoginBackgroundImage.FileName));

                await _configurationService.UpdateConfigurationValue(ConstantHelpers.Configuration.AdmissionManagement.ADM_LOGIN_BACKGROUND_IMAGE, fileUrl);
            }

            if (model.PostulantHandbook != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                var currentPostulantHandBookPath = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.ADM_POSTULANT_HANDBOOK);

                if (!string.IsNullOrEmpty(currentPostulantHandBookPath))
                    await storage.TryDelete(currentPostulantHandBookPath, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION);

                var fileUrl = await storage.UploadFile(model.PostulantHandbook.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION,
                    Path.GetExtension(model.PostulantHandbook.FileName));

                await _configurationService.UpdateConfigurationValue(ConstantHelpers.Configuration.AdmissionManagement.ADM_POSTULANT_HANDBOOK, fileUrl);
            }

            return Ok();
        }

        /// <summary>
        /// Obtiene la lista de conceptos para el select
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-lista-conceptos")]
        public async Task<IActionResult> GetConcepts()
        {
            var result = await _configurationService.GetConceptsSelect2();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el valor de configuración de la llave que indiques
        /// </summary>
        /// <param name="list">Lista del diccionario</param>
        /// <param name="key">Llave de configuración</param>
        /// <returns>Retorna el valor de configuración de la llave</returns>
        private string GetConfigurationValue(Dictionary<string, string> list, string key)
        {
            return list.ContainsKey(key) ? list[key] :
                CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.DEFAULT_VALUES.ContainsKey(key) ? CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.DEFAULT_VALUES[key] :
                CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DEFAULT_VALUES.ContainsKey(key) ? CORE.Helpers.ConstantHelpers.Configuration.Enrollment.DEFAULT_VALUES[key] :
                "";
        }
    }
}
