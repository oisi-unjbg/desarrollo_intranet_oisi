// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Postulant.ViewModels.InscriptionViewModels
{
    public class InscriptionViewModel
    {
        [Display(Name = "Período de Admisión")]
        public string ApplicationTerm { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombres")]
        public string Name { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Apellido Paterno")]
        public string PaternalLastName { get; set; }

        [Display(Name = "Apellido Materno")]
        public string MaternalLastName { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [StringLength(8)]
        [Display(Name = "Documento")]
        public string Document { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Código Web")]
        public string WebCode { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Código Inscripción")]
        public string InscriptionCode { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Sexo")]
        public int Sex { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fecha de nacimiento")]
        public string BirthDate { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Edad")]
        public int Age { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(1, 4, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.NOT_VALID)]
        [Display(Name = "Estado Civil")]
        public int MaritalStatus { get; set; }

        [Display(Name = "Dirección")]
        public string Address { get; set; }

        [Phone]
        [Display(Name = "Teléfono")]
        public string Phone { get; set; }

        [Phone]
        [Display(Name = "Celular 1")]
        public string Cellphone1 { get; set; }

        [Phone]
        [Display(Name = "Celular 2")]
        public string Cellphone2 { get; set; }

        [EmailAddress]
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; }

        [Display(Name = "Departamento")]
        public Guid? BirthDepartmentId { get; set; }

        [Display(Name = "Provincia")]
        public Guid? BirthProvinceId { get; set; }

        [Display(Name = "Distrito")]
        public Guid? BirthDistrictId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "País")]
        public Guid BirthCountryCode { get; set; }

        [Display(Name = "Departamento")]
        public Guid DepartmentId { get; set; }

        [Display(Name = "Provincia")]
        public Guid ProvinceId { get; set; }

        [Display(Name = "Distrito")]
        public Guid DistrictId { get; set; }

        [Display(Name = "Referencia")]
        public string AddressReference { get; set; }

        [Display(Name = "Tipo de zona")]
        public string ZoneType { get; set; }

        [Display(Name = "Zona")]
        public string Zone { get; set; }

        [Display(Name = "Tipo de vía")]
        public string RoadType { get; set; }

        [Display(Name = "Vía")]
        public string Road { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(1, 4, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.NOT_VALID)]
        [Display(Name = "Apoderado")]
        public int Representative { get; set; }

        [Display(Name = "Relación")]
        public string RepresentativeRelation { get; set; }

        [Display(Name = "Nombre completo")]
        public string RepresentativeName { get; set; }

        [Display(Name = "Celular")]
        public string RepresentativeCellphone { get; set; }

        [Display(Name = "Dirección")]
        public string RepresentativeAddress { get; set; }

        [Display(Name = "Documento")]
        public string RepresentativeDocument { get; set; }

        [Display(Name = "Teléfono")]
        public string RepresentativePhone { get; set; }

        [Display(Name = "Correo electrónico")]
        public string RepresentativeEmail { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre de Institución")]
        public string SecondaryEducationName { get; set; }

        [Display(Name = "Institución educativa")]
        public Guid? SecondaryEducationSchoolId { get; set; }

        [Display(Name = "Dirección")]
        public string SecondaryEducationAddress { get; set; }

        //[Display(Name = "Departamento")]
        //public Guid? SecondaryEducationDepartmentId { get; set; }

        //[Display(Name = "Provincia")]
        //public Guid? SecondaryEducationProvinceId { get; set; }

        //[Display(Name = "Distrito")]
        //public Guid? SecondaryEducationDistrictId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Período de Estudio")]
        public string SecondaryEducationStarts { get; set; }

        [Display(Name = "Período de Estudio")]
        public string SecondaryEducationEnds { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(1, 5, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.NOT_VALID)]
        [Display(Name = "Tipo de educación")]
        public int SecondaryEducationType { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(1, 3, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.NOT_VALID)]
        [Display(Name = "Estudios concluidos")]
        public int SecondaryEducationFinished { get; set; } = ConstantHelpers.FINISHED_SECONDARY_EDUCATION.YES;

        public string SecondaryEducationFinishedOther { get; set; }

        [DataType(DataType.Upload)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.IMAGES, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        [Display(Name = "Foto", Prompt = "Foto")]
        public IFormFile Picture { get; set; }

        public string PictureUrl { get; set; }

        /* STEP 4: POSTULATION DATA */

        [Display(Name = "Canal")]
        public Guid ChannelId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Carrera profesional")]
        public Guid CareerId { get; set; }

        [Display(Name = "Modalidad de ingreso")]
        public string AdmissionType { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(1, 4, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.NOT_VALID)]
        [Display(Name = "Medio de difusión por el cual te enteraste")]
        public int BroadcastMedium { get; set; }

        public string BroadcastMediumOther { get; set; }

        [Display(Name = "Preparación")]
        public string Preparation { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nacionalidad")]
        public Guid NationalityCountryCode { get; set; }
        [Display(Name = "Lengua nativa")]
        public string NativeLanguage { get; set; }
        [Display(Name = "Segunda lengua")]
        public string SecondLanguage { get; set; }

        public string IsUnderage { get; set; }

        [Display(Name = "Forma de pago")]
        public string PaymentType { get; set; }

        [Display(Name = "Concepto")]
        public string PaymentConcept { get; set; }

        [Display(Name = "Número de comprobante")]
        public string PaymentInvoice { get; set; }

        [Display(Name = "Monto pagado")]
        public decimal PaymentAmount { get; set; }

        [Display(Name = "Fecha de pago")]
        public string PaymentDate { get; set; }

        [Display(Name = "Postulación")]
        public string Postulation { get; set; }

        [Display(Name = "Situacion postulante")]
        public string PostulantSituation { get; set; }
    }
}
