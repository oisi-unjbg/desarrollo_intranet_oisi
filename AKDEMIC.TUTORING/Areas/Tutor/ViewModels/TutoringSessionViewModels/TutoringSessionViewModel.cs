using AKDEMIC.TUTORING.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TUTORING.Areas.Tutor.ViewModels.TutoringSessionViewModels
{
    public class TutoringSessionViewModel
    {
        [Display(Name = "Id")]
        public Guid? Id { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Sede")]
        public Guid CampusId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Pabellón")]
        public Guid BuildingId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Aula")]
        public Guid ClassroomId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Empieza")]
        [DataType(DataType.Time)]
        public string Start { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Termina")]
        [DataType(DataType.Time)]
        public string End { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Tema")]
        public string Topic { get; set; } //Tema, asunto

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fecha")]
        [DataType(DataType.Date)]
        public string Date { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Tutorados")]
        public IEnumerable<Guid> TutoringStudentIds { get; set; }

        [Display(Name = "Enlace Video Conferencia")]
        public string UrlConference { get; set; }
        public bool? EditableLink { get; set; }
    }
}
