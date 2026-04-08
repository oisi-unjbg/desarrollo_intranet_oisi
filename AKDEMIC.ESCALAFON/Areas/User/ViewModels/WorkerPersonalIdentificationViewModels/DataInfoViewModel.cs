using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.ESCALAFON.Helpers;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ESCALAFON.Areas.User.ViewModels.WorkerPersonalIdentificationViewModels
{
    public class DataInfoViewModel
    {
        public string Id { get; set; }

        //Estado
        public int? WorkerStatus { get; set; }
        public string WorkerStatusString { get; set; }
        //Motivo de Cese
        public string WorkerStatusDescription { get; set; }

        public int ResidenceType { get; set; }
        public string Neighborhood { get; set; }
        public string PhysicalFilerCode { get; set; }

        public bool IsTeacher { get; set; }

        public string UserName { get; set; }
        public string UserDni { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [StringLength(maximumLength: 7, MinimumLength = 7, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.STRING_UNIQUE_LENGTH)]
        [RegularExpression("(0|[1-9][0-9]*)", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REGULAR_EXPRESSION)]
        [Display(Name = "HomeNumber", Prompt = "Teléfono de Casa")]
        public string HomeNumber { get; set; }

        #region User Information

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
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

        //[Display(Name = "ManagementPosition", Prompt = "ManagementPosition")]
        //public Guid? ManagementPosition { get; set; }
        [Display(Name = "ManagementPosition", Prompt = "ManagementPosition")]
        public string Str_ManagementPosition { get; set; }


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
        public Guid BirthCountryCode { get; set; }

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
        public Guid ResidenceCountryCode { get; set; }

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




        #region Family Information

        public string FatherName { get; set; }
        public string FatherPaternalName { get; set; }
        public string FatherMaternalName { get; set; }
        public bool FatherIsAlive { get; set; }


        public string MotherName { get; set; }
        public string MotherPaternalName { get; set; }
        public string MotherMaternalName { get; set; }
        public bool MotherIsAlive { get; set; }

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

        public List<ChildInformation> Children { get; set; }


        #endregion
    }

    public class ChildInformation
    {
        public string ChildName { get; set; }
        public string ChildPaternalName { get; set; }
        public string ChildMaternalName { get; set; }
        public int ChildAge { get; set; }
        public int ChildSex { get; set; }
        public string ChildBirthDate { get; set; }
        public bool ChildHasDiscapacity { get; set; }
        public string ChildDniOtherDoc { get; set; }

    }
}
