using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.ESCALAFON.Helpers;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.WorkerPersonalIdentificationViewModels
{
    public class PersonalDocumentsViewModel
    {
        public string Id { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "ScaleResume", Prompt = "ScaleResume")]
        public IFormFile ScaleResume { get; set; }
        public string ScaleResumeUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "AffidavitOfAssetsAndIncome", Prompt = "AffidavitOfAssetsAndIncome")]
        public IFormFile AffidavitOfAssetsAndIncome { get; set; }
        public string AffidavitOfAssetsAndIncomeUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "ArmyMemberCertificate", Prompt = "ArmyMemberCertificate")]
        public IFormFile ArmyMemberCertificate { get; set; }
        public string ArmyMemberCertificateUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "BirthCertificate", Prompt = "BirthCertificate")]
        public IFormFile BirthCertificate { get; set; }
        public string BirthCertificateUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "ChildrenIdentityDocument", Prompt = "ChildrenIdentityDocument")]
        public IFormFile ChildrenIdentityDocument { get; set; }
        public string ChildrenIdentityDocumentUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "ChildrenBirthCertificate", Prompt = "ChildrenBirthCertificate")]
        public IFormFile ChildrenBirthCertificate { get; set; }
        public string ChildrenBirthCertificateUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "CohabitationCertificate", Prompt = "CohabitationCertificate")]
        public IFormFile CohabitationCertificate { get; set; }
        public string CohabitationCertificateUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "DisabilityResolution", Prompt = "DisabilityResolution")]
        public IFormFile DisabilityResolution { get; set; }
        public string DisabilityResolutionUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "EssaludCertificate", Prompt = "EssaludCertificate")]
        public IFormFile EssaludCertificate { get; set; }
        public string EssaludCertificateUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "HealthCertificate", Prompt = "HealthCertificate")]
        public IFormFile HealthCertificate { get; set; }
        public string HealthCertificateUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "HomeCertificate", Prompt = "HomeCertificate")]
        public IFormFile HomeCertificate { get; set; }
        public string HomeCertificateUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "IdentityDocument", Prompt = "IdentityDocument")]
        public IFormFile IdentityDocument { get; set; }
        public string IdentityDocumentUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF_IMAGES, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "IdentityPhoto", Prompt = "IdentityPhoto")]
        public IFormFile IdentityPhoto { get; set; }
        public string IdentityPhotoUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "JobApplicationDocument", Prompt = "JobApplicationDocument")]
        public IFormFile JobApplicationDocument { get; set; }
        public string JobApplicationDocumentUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "JudicialRecordCertificate", Prompt = "JudicialRecordCertificate")]
        public IFormFile JudicialRecordCertificate { get; set; }
        public string JudicialRecordCertificateUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "LegalizedBachelorDegree", Prompt = "LegalizedBachelorDegree")]
        public IFormFile LegalizedBachelorDegree { get; set; }
        public string LegalizedBachelorDegreeUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "MarriageCertificate", Prompt = "MarriageCertificate")]
        public IFormFile MarriageCertificate { get; set; }
        public string MarriageCertificateUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "NationalityByMarriageCertificate", Prompt = "NationalityByMarriageCertificate")]
        public IFormFile NationalityByMarriageCertificate { get; set; }
        public string NationalityByMarriageCertificateUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "RelatedFamilyMemberDocument", Prompt = "RelatedFamilyMemberDocument")]
        public IFormFile RelatedFamilyMemberDocument { get; set; }
        public string RelatedFamilyMemberDocumentUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "PartnerIdentityDocument", Prompt = "PartnerIdentityDocument")]
        public IFormFile PartnerIdentityDocument { get; set; }
        public string PartnerIdentityDocumentUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "PoliceRecordCertificate", Prompt = "PoliceRecordCertificate")]
        public IFormFile PoliceRecordCertificate { get; set; }
        public string PoliceRecordCertificateUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "PresentationLetter", Prompt = "PresentationLetter")]
        public IFormFile PresentationLetter { get; set; }
        public string PresentationLetterUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "Resume", Prompt = "Resume")]
        public IFormFile Resume { get; set; }
        public string ResumeUrl { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "VisaOfResidence", Prompt = "VisaOfResidence")]
        public IFormFile VisaOfResidence { get; set; }
        public string VisaOfResidenceUrl { get; set; }

        public string UserName { get; set; }
        public string UserDni { get; set; }
    }
}
