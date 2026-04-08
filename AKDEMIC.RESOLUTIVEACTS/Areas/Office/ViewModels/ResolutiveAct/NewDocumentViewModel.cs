using AKDEMIC.RESOLUTIVEACTS.Helpers;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.RESOLUTIVEACTS.Areas.Office.ViewModels.ResolutiveAct
{
    public class NewDocumentViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Número de Acto", Prompt = "Ingrese número de acta resolutiva.")]
        public string Number { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Clasificador", Prompt = "Seleccione el clasificador.")]
        public Guid SorterId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fecha de Resolución", Prompt = "Ingresar fecha de resolución")]
        public string ResolutionDate { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Asunto", Prompt = "Ingresar Asunto.")]
        public string Matter { get; set; }

        [Display(Name = "Descripción", Prompt = "Ingrese descripción.")]
        public string Description { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Dependencia", Prompt = "Seleccione la dependencia.")]
        public Guid DependencyId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Categoria de Resolución", Prompt = "Seleccione la categoria de resolución.")]
        public Guid ResolutionCategoryId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fecha de Envío", Prompt = "Ingresar fecha de envío.")]
        public string ShippingDate { get; set; }

        public List<NewDocumentFilesViewModel> Files { get; set; }
    }


    public class NewDocumentFilesViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre", Prompt = "Ingrese nombre del archivo.")]
        public string Name { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Archivo", Prompt = "Ingresar Archivo.")]
        public FormFileWrapper File { get; set; }
    }

    public class FormFileWrapper
    {
        public IFormFile FileWrapper { get; set; }
    }
}
