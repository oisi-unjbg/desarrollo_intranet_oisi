using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.SessionRecordViewModels
{
    public class SessionRecordViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Título a mostrar")]
        public string Name { get; set; }

        [Display(Name = "Contenido de la página")]
        public string Content { get; set; }
        public bool EnabledFaculty { get; set; }
        public Guid? FacultyId { get; set; }
    }
}
