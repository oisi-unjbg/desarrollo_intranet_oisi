using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.ESCALAFON.Helpers;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.WorkerPersonalIdentificationViewModels
{
    public class DataInfoViewModel
    {
        public string Id { get; set; }

        public string WorkerContractDescription { get; set; }

        //Estado
        public int? WorkerStatus { get; set; }
        public string WorkerStatusString { get; set; }
        //Motivo de Cese
        public string WorkerStatusDescription { get; set; }

        public int ResidenceType { get; set; }
        public string Neighborhood { get; set; }
        public string PhysicalFilerCode { get; set; }

        public bool IsTeacher { get; set; }

        [Display(Name = "Escuela Profesional")]
        public Guid? CareerId { get; set; }

        [Display(Name = "Facultad")]
        public Guid? FacultyId { get; set; }

        public string UserName { get; set; }
        public string UserDni { get; set; }

        [StringLength(maximumLength: 9, MinimumLength = 7, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.STRING_UNIQUE_LENGTH)]
        [RegularExpression("(0|[1-9][0-9]*)", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REGULAR_EXPRESSION)]
        [Display(Name = "HomeNumber", Prompt = "Teléfono de Casa")]
        public string HomeNumber { get; set; }

        #region User Information

        [StringLength(maximumLength: 9, MinimumLength = 9, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.STRING_UNIQUE_LENGTH)]
        [RegularExpression("(0|[1-9][0-9]*)", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REGULAR_EXPRESSION)]
        [Display(Name = "PhoneNumber", Prompt = "PhoneNumber")]
        public string PhoneNumber { get; set; }

        [StringLength(maximumLength: 11, MinimumLength = 11, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.STRING_UNIQUE_LENGTH)]
        [Display(Name = "Ruc", Prompt = "Ruc")]
        public string Ruc { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "BirthDate", Prompt = "BirthDate")]
        public string BirthDate { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "Address", Prompt = "Address")]
        public string Address { get; set; }
        public string Ubigeo { get; set; }

        [Display(Name = "BloodType", Prompt = "BloodType")]
        public byte? BloodType { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "BloodFile", Prompt = "Documento Tipo de Sangre")]
        public IFormFile BloodFile { get; set; }
        public string BloodFileUrl { get; set; }

        public string DrivingLicense { get; set; }

        public int? DrivingLicenseCategory { get; set; }

        #endregion

        #region Labor Information
        [Display(Name = "Dependencies", Prompt = "Dependencies")]
        public List<Guid> SelectedDependencies { get; set; }

        public string SelectedDependenciesDefault { get; set; }

        [Display(Name = "EntryDate", Prompt = "EntryDate")]
        public string EntryDate { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "EntryFile", Prompt = "EntryFile")]
        public IFormFile EntryFile { get; set; }
        public string EntryFileUrl { get; set; }

        [Display(Name = "PlaceCode", Prompt = "PlaceCode")]
        public string PlaceCode { get; set; }

        [Display(Name = "CivilStatus", Prompt = "CivilStatus")]
        public byte? CivilStatus { get; set; }

        [Display(Name = "WorkerCode", Prompt = "WorkerCode")]
        public string WorkerCode { get; set; }

        [Display(Name = "LaborType", Prompt = "LaborType")]
        public byte? LaborType { get; set; }
        
        [Display(Name = "Category", Prompt = "Category")]
        public int? Category { get; set; }
        
        [Display(Name = "Dedication", Prompt = "Dedication")]
        public Guid? Dedication { get; set; }
        
        [Display(Name = "CapPosition", Prompt = "CapPosition")]
        public Guid? CapPosition { get; set; }
        
        [Display(Name = "LaborRegime", Prompt = "LaborRegime")]
        public Guid? LaborRegime { get; set; }
        
        [Display(Name = "PositionClassification", Prompt = "PositionClassification")]
        public Guid? PositionClassification { get; set; }
        
        [Display(Name = "LaborCondition", Prompt = "LaborCondition")]
        public Guid? LaborCondition { get; set; }

        [Display(Name = "LaborCategory", Prompt = "LaborCategory")]
        public Guid? LaborCategory { get; set; }

        [Display(Name = "ManagementPosition", Prompt = "ManagementPosition")]
        public Guid? ManagementPosition { get; set; }
        //[Display(Name = "ManagementPosition", Prompt = "ManagementPosition")]
        //public string Str_ManagementPosition { get; set; }


        [Display(Name = "AcademicDepartment", Prompt = "AcademicDepartment")]
        public Guid? AcademicDepartment { get; set; }

        [Display(Name = "Campus", Prompt = "Campus")]
        public Guid? Campus { get; set; }

        [Display(Name = "Pabellón", Prompt = "Pabellón")]
        public Guid? Building { get; set; }



        [Display(Name = "RetirementSystem", Prompt = "RetirementSystem")]
        public byte? RetirementSystem { get; set; }

        public Guid? PrivateManagementPensionFundId { get; set; }
        public string AfpJoiningDate { get; set; }
        public string AfpLeavingDate { get; set; }
        public string AfpUserCode { get; set; } //CUSPP

        public bool HasDiscapacity { get; set; }
        public int? DiscapacityCarnetType { get; set; } //Constante

        public bool IsUnionized { get; set; } //Sindicalizado
        public string UnionName { get; set; } //Nombre del Sindicato

        #endregion

        #region Nacimiento

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "BirthCountryCode", Prompt = "BirthCountryCode")]
        public Guid? BirthCountryCode { get; set; }

        //[Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "BirthDepartmentId", Prompt = "BirthDepartmentId")]
        public Guid? BirthDepartmentId { get; set; }

        //[Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "BirthProvinceId", Prompt = "BirthProvinceId")]
        public Guid? BirthProvinceId { get; set; }

        //[Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "BirthDistrictId", Prompt = "BirthDistrictId")]
        public Guid? BirthDistrictId { get; set; }

        #endregion

        #region Residencia

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "ResidenceCountryCode", Prompt = "ResidenceCountryCode")]
        public Guid? ResidenceCountryCode { get; set; }

        //[Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "ResidenceDepartmentId", Prompt = "ResidenceDepartmentId")]
        public Guid? ResidenceDepartmentId { get; set; }

        //[Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "ResidenceProvinceId", Prompt = "ResidenceProvinceId")]
        public Guid? ResidenceProvinceId { get; set; }

        //[Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "ResidenceDistrictId", Prompt = "ResidenceDistrictId")]
        public Guid? ResidenceDistrictId { get; set; }

        #endregion


        #region AditionalInformation

        public string FacebookUrl { get; set; }
        public string TwitterUrl { get; set; }
        public string LinkedinUrl { get; set; }

        #endregion



        #region Family Information

        public string SpouseName { get; set; }
        public string SpousePaternalName { get; set; }
        public string SpouseMaternalName { get; set; }
        public string SpouseBirthDate { get; set; }
        public string MarriageDate { get; set; }
        public string MarriageCertificateNumber { get; set; }
        public string SpouseLeDni { get; set; }
        public string SpouseOcupation { get; set; }
        public string SpouseWorkPlace { get; set; }
        public string SpousePhoneNumber { get; set; }
        public string SpouseEmail { get; set; }

        public IFormFile BeneficiaryStatementFile { get; set; }
        public string BeneficiaryStatementFileUrl { get; set; }
        public string BeneficiaryStatementDescription { get; set; }

        public List<FamilyInformation> Family { get; set; }


        #endregion

        #region Informacion de Investigacion

        public bool HasRenacyt { get; set; }
        public string RenacytCode { get; set; }
        public bool HasConcytec { get; set; }
        public string ConcytecCode { get; set; }

        #endregion

        public List<BankAccountInformation> BankAccountInformations { get; set; }
    }

    public class BankAccountInformation
    {
        public string CCI { get; set; }
        public string AccountNumber { get; set; }
        public Guid BankId { get; set; }
    }

    public class FamilyInformation
    {
        public string Name { get; set; }
        public string PaternalName { get; set; }
        public string MaternalName { get; set; }
        public int Sex { get; set; }
        public int Relationship { get; set; }
        public bool IsAlive { get; set; }
        public string BirthDate { get; set; }
        public bool HasDiscapacity { get; set; }
        public string DniOtherDoc { get; set; }

    }
}
