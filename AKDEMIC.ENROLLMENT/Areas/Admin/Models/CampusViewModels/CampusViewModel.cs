using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.ENROLLMENT.Helpers;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CampusViewModels
{
    public class CampusViewModel
    {
        public Guid? Id { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Dirección", Prompt = "Ingrese dirección")]
        public string Address { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Código", Prompt = "Ingrese código")]
        public string Code { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre", Prompt = "Ingrese nombre")]
        public string Name { get; set; }

        [Display(Name = "Comentarios", Prompt = "Ingrese comentarios")]
        public string Comments { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Departamento", Prompt = "Seleccione departamento")]
        public Guid DepartmentId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Provincia", Prompt = "Seleccione provincia")]
        public Guid ProvinceId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Distrito", Prompt = "Seleccione distrito")]
        public Guid DistrictId { get; set; }

        [Display(Name = "Ubigeo RENIEC", Prompt = "Ubigeo RENIEC")]
        public string RENIEC { get; set; }

        [Display(Name = "Ubigeo INEI", Prompt = "Ubigeo INEI")]
        public string INEI { get; set; }

        [Display(Name = "Área del Terreno (en m2)", Prompt = "Ingrese cantidad")]
        public int? GroundArea { get; set; }

        [Display(Name = "Área Construida (en m2)", Prompt = "Ingrese cantidad")]
        public int? BuiltArea { get; set; }

        [Display(Name = "Referencia", Prompt = "Ingrese referencia")]
        public string Reference { get; set; }

        [Display(Name = "Teléfono", Prompt = "Ingrese teléfono")]
        [StringLength(maximumLength: 9, MinimumLength = 7, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.STRING_LENGTH)]
        public string Telephone { get; set; }

        [Display(Name = "Capacidad", Prompt = "Ingrese capacidad")]
        public string Capacity { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Tipo de servicio", Prompt = "Seleccione tipo de servicio")]
        public byte ServiceType { get; set; }

        [Display(Name = "Otro tipo de servicio", Prompt = "Ingrese otro tipo de servicio")]
        public string OtherServiceType { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Tipo de autorización", Prompt = "Seleccione tipo de autorización")]
        public byte AuthorizationType { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fecha de autorización", Prompt = "Seleccione fecha de autorización")]
        public string StartAuthorization { get; set; }

        [Display(Name = "Fecha fin de autorización", Prompt = "Seleccione fecha fin de autorización")]
        public string EndAuthorization { get; set; }

        [Display(Name = "Local Principal")]
        public bool IsPrincipal { get; set; }

        [Display(Name = "Vigencia")]
        public bool IsValid { get; set; }
    }
}
