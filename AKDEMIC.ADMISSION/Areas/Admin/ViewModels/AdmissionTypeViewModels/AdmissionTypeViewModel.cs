using AKDEMIC.ADMISSION.Areas.Admin.ViewModels.PostulantCardViewModels;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.ENTITIES.Models.Admission;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.AdmissionTypeViewModels
{
    public class AdmissionTypeViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Nombre", Prompt = "Nombre del tipo de admisión")]
        public string Name { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Tipo", Prompt = "Tipo de admisión")]
        public byte Type { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Abreviación", Prompt = "Abreviación del tipo de admisión")]
        public string Abreviation { get; set; }

        //[Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        //[Display(Name = "Válido")]
        //public bool IsValid { get; set; } = true;

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Resolución", Prompt = "N° resolución")]
        public string Resolution { get; set; }

        //[DataType(DataType.Date)]
        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Fecha de emisión", Prompt = "Fecha de emisión")]
        public string ResolutionDate { get; set; }

        [Extensions(fileExtensions: "pdf", ErrorMessage = "Debe seleccionar un archivo pdf")]
        [Display(Name = "Archivo de resolución", Prompt = "Seleccione un archivo")]
        public IFormFile ResolutionFilePath { get; set; }

        public string ResolutionFile { get; set; }

        //[Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        //[Display(Name = "Regular")]
        //public bool IsRegular { get; set; } = true;

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Traslado")]
        public bool IsTransfer { get; set; }

        //[DataType(DataType.Date)]
        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Inicio de vigencia", Prompt = "Inicio de vigencia")]
        public string ValidityStart { get; set; }

        //[DataType(DataType.Date)]
        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Término de vigencia", Prompt = "Término de vigencia")]
        public string ValidityEnd { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Permanente")]
        public bool IsPermanent { get; set; } = true;

        [Display(Name = "Concepto Colegio Público", Prompt = "Concepto Colegio Público")]
        public Guid? PublicConceptId { get; set; }

        [Display(Name = "Concepto Colegio Privado", Prompt = "Concepto Colegio Privado")]
        public Guid? PrivateConceptId { get; set; }

        [Display(Name = "Concepto Colegio Extranjero", Prompt = "Concepto Colegio Extranjero")]
        public Guid? ForeignConceptId { get; set; }

        public List<AdmissionRequirement> Requirementes { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Exonerado")]
        public bool IsExonerated { get; set; } = false;

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Exonerado Matrícula")]
        public bool IsExoneratedEnrollment { get; set; } = false;

        //[Display(Name = "¿Es una modalidad para egresados?")]
        //public bool IsForGraduatedStudents { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Modalidad Activa")]
        public bool IsActive { get; set; }

        public List<PostulantCardSectionViewModel> Sections { get; set; }

    }
}
