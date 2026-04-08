using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.UserExternalProcedureViewModels
{
    public class UserExternalProcedureUpViewModel
    {

        public Guid? UserExternalProcedureId { get; set; }
        public Guid? UserExternalProcedureRecordId { get; set; }

        public string Dependency { get; set; }
        public string EntryDate { get; set; }
        public int? Page { get; set; }
        public string Priority { get; set; }

        public string DocumentTypeDependency { get; set; }

        public string Term { get; set; }

        public Guid? ConceptId { get; set; }

        //REMITENTE       
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Tipo de Documento")]
        public int DocumentType { get; set; }


        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Documento", Prompt = "Número de Documento")]
        public string NroDocument { get; set; }


        //VALIDAR DATOS
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombres", Prompt = "Nombres")]
        public string Names { get; set; }


        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Ap.Paterno", Prompt = "Apellido Paterno")]
        public string PaternalName { get; set; }


        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Ap.Materno", Prompt = "Apellido Materno")]
        public string MaternalName { get; set; }


        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fecha de Nacimiento", Prompt = "dd / mm / aaaa")]
        public string BirthDate { get; set; }


        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [DataType(DataType.EmailAddress)]
        [EmailAddress(ErrorMessage = "{0} no válido")]
        [Display(Name = "Correo Electrónico", Prompt = "mail@ejemplo.com")]
        public string Email { get; set; }


        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [DataType(DataType.EmailAddress)]
        [EmailAddress(ErrorMessage = "{0} no válido")]
        [Display(Name = "Confirmar Correo", Prompt = "mail@ejemplo.com")]
        public string ConfirmEmail { get; set; }


        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Domicilio", Prompt = "Dirección")]
        public string Address { get; set; } = "";


        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [StringLength(maximumLength: 9, MinimumLength = 9, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.STRING_LENGTH)]
        [RegularExpression("[1-9][0-9]*", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REGULAR_EXPRESSION)]
        [Display(Name = "Teléfono", Prompt = "953641258")]
        public string Phone1 { get; set; }


        [StringLength(maximumLength: 9, MinimumLength = 9, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.STRING_LENGTH)]
        [RegularExpression("[1-9][0-9]*", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REGULAR_EXPRESSION)]
        [Display(Name = "Teléfono Opcional", Prompt = "953641258")]
        public string Phone2 { get; set; }


        //DATOS DE DOCUMENTO
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Tipo de Trámite")]
        public Guid ExternalProcedureType { get; set; }


        [Display(Name = "Costo", Prompt = "Costo del Trámite")]
        public decimal ExternalProcedureCost { get; set; }


        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Asunto", Prompt = "Ingrese el Asunto (Máximo 250 caracteres)")]
        public string Subject { get; set; }


        [DataType(DataType.Upload)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.DOCUMENTS)]
        [Display(Name = "Adjuntar Documento")]
        public List<IFormFile> DocumentFiles { get; set; }


        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Medio de Pago")]
        public int PaymentTypeNatural { get; set; }


        public PaymentReceiptViewModel PaymentReceipt { get; set; }

        public string ExternalProcedureTypeName { get; set; }

    }

    public class PaymentReceiptViewModel
    {
        public string Datetime { get; set; }

        public string Sequence { get; set; }

        public decimal Amount { get; set; }
    }
}
