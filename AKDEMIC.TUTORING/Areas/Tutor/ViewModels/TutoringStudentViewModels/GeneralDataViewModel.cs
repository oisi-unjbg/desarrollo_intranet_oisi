using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.TUTORING.Areas.Tutor.ViewModels.TutoringStudentViewModels
{
    public class GeneralDataViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Nombres", Prompt = "Nombres")]
        public string Name { get; set; }

        [Display(Name = "Apellido Paterno", Prompt = "Apellido Paterno")]
        public string PaternalSurname { get; set; }

        [Display(Name = "Apellido Materno", Prompt = "Apellido Materno")]
        public string MaternalSurname { get; set; }

        [Display(Name = "Correo Inst.", Prompt = "Correo Inst.")]
        public string Email { get; set; }

        [Display(Name = "Correo personal", Prompt = "Correo personal")]
        public string PersonalEmail { get; set; }

        [Display(Name = "Teléfono", Prompt = "Teléfono")]
        public string PhoneNumber { get; set; }

        [Display(Name = "Usuario", Prompt = "Usuario")]
        public string UserName { get; set; }

        [Display(Name = "Fecha de Nacimiento", Prompt = "Fecha de Nacimiento")]
        public string BirthDate { get; set; }

        [Display(Name = "Edad", Prompt = "Edad")]
        public int Age { get; set; }

        [Display(Name = "Documento", Prompt = "Documento")]
        public string Dni { get; set; }

        [Display(Name = "Sexo", Prompt = "Sexo")]
        public int Sex { get; set; }

        [Display(Name = "Facultad", Prompt = "Facultad")]
        public Guid FacultyId { get; set; }

        [Display(Name = "Escuela", Prompt = "Escuela")]
        public Guid SelectedCareer { get; set; }

        [Display(Name = "Programa Academico", Prompt = "Programa Academico")]
        public string AcademicProgramName { get; set; }
    }
}
