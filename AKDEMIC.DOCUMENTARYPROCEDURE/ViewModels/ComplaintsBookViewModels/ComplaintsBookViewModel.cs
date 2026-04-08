using AKDEMIC.CORE.Helpers;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.ComplaintsBookViewModels
{
    public class ComplaintsBookViewModel
    {
        [Display(Name = "Fecha", Prompt = "Fecha")]
        public string Date { get; set; }

        [Display(Name = "Hoja de Reclamación:", Prompt = "Hoja de Reclamación:")]
        public string ComplaintsCode { get; set; }

        [Display(Name = "Nombre", Prompt = "Nombre")]
        [Required(ErrorMessage =ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public string Name { get; set; }

        [Display(Name = "Apellido Paterno", Prompt = "Apellido Paterno")]
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public string PaternalSurname { get; set; }

        [Display(Name = "Apellido Materno", Prompt = "Apellido Materno")]
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public string MaternalSurname { get; set; }

        [Display(Name = "Fecha de Nacimiento", Prompt = "Fecha de Nacimiento")]
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public string BirthDay { get; set; }

        [Display(Name = "Cargo, entidad o persona natural", Prompt = "Cargo, entidad o persona natural")]
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public string WorkPosition { get; set; }

        [Display(Name = "Domicilio", Prompt = "Domicilio")]
        //[Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public string Address { get; set; }

        //[Display(Name = "Tipo Documento", Prompt = "Tipo Documento")]
        //[Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        //public byte DocumentType { get; set; }

        [Display(Name = "DNI", Prompt = "DNI")]
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public string DocumentNumber { get; set; }

        [Display(Name = "Correo Electrónico", Prompt = "Correo Electrónico")]
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public string Email { get; set; }

        [Display(Name = "Número Telefónico", Prompt = "Número Telefónico")]
        //[Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public string PhoneNumber { get; set; }

        //[Display(Name = "Mayor de Edad", Prompt = "Mayor de Edad")]
        //[Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        //public bool IsAdult { get; set; }

        [Display(Name = "Nombre Apoderado", Prompt = "Nombre Apoderado")]
        //[Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public string ParentName { get; set; }

        [Display(Name = "Tipo de Bien Contratado", Prompt = "Tipo de Bien Contratado")]
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public byte HiredService { get; set; }

        [Display(Name = "Monto Reclamado", Prompt = "Monto Reclamado")]
        //[Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public decimal ReclaimedAmount { get; set; }

        [Display(Name = "Descripción", Prompt = "Descripción")]
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public string Description { get; set; }

        [Display(Name = "Tipo de Reclamación", Prompt = "Tipo de Reclamación")]
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public byte Type { get; set; }

        [Display(Name = "Detalles", Prompt = "Detalles")]
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public string Details { get; set; }

        [Display(Name = "Pedido", Prompt = "Pedido")]
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public string Request { get; set; }
    }
}
