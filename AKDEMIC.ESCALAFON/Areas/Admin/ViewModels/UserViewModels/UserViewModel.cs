using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.ESCALAFON.Helpers;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.UserViewModels
{
    public class UserViewModel
    {
        public string Id { get; set; }
        public string UserName { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "Name", Prompt = "Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "PaternalSurname", Prompt = "PaternalSurname")]
        public string PaternalSurname { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "MaternalSurname", Prompt = "MaternalSurname")]
        public string MaternalSurname { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [DataType(DataType.EmailAddress, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.EMAIL_ADDRESS)]
        [EmailAddress(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.EMAIL_ADDRESS)]
        [Display(Name = "Email", Prompt = "Email")]
        public string Email { get; set; }


        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [StringLength(maximumLength: 8, MinimumLength = 8, ErrorMessage = "El Dni debe contener 8 digitos")]
        [RegularExpression("[0-9]*", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REGULAR_EXPRESSION)]
        [Display(Name = "Dni", Prompt = "Dni")]
        public string Dni { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [StringLength(maximumLength: 9, MinimumLength = 5, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.STRING_LENGTH)]
        [RegularExpression("[1-9][0-9]*", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REGULAR_EXPRESSION)]
        [Display(Name = "Teléfono")]
        public string PhoneNumber { get; set; }

        [StringLength(maximumLength: 9, MinimumLength = 5, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.STRING_LENGTH)]
        [RegularExpression("[1-9][0-9]*", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REGULAR_EXPRESSION)]
        [Display(Name = "Teléfono 2")]
        public string PhoneNumber2 { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Range(0, 2, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.RANGE)]
        [Display(Name = "Sex", Prompt = "Sex")]
        public int Sex { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions("jpg,jpeg,png,bmp,svg,gif", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "Photo", Prompt = "Photo")]
        public IFormFile Picture { get; set; }

        public string PictureUrl { get; set; }

        [Display(Name = "Active", Prompt = "Active")]
        public bool IsActive { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "Roles", Prompt = "Roles")]
        public List<string> SelectedRoles { get; set; }

        //Activo - Activo Temporal - Inactivo
        public int State { get; set; }

        public Guid? LaborRegime { get; set; }
        public Guid? LaborCondition { get; set; }
        public Guid? LaborCategory { get; set; }
        public Guid? Dedication { get; set; }
        public Guid? AcademicDepartmentId { get; set; }
        public List<Guid> Dependencies { get; set; }

        //PIDE API
        [StringLength(maximumLength: 8, MinimumLength = 8, ErrorMessage = "El Dni debe contener 8 digitos")]
        [RegularExpression("[0-9]*", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REGULAR_EXPRESSION)]
        public string PictureBase64Pide { get; set; }
    }
}
