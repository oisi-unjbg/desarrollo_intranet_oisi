using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.ViewModels.PostulantViewModels
{
    public class InscriptionViewModel
    {
        [Required]
        [Display(Name = "Nombres * ")]
        public string Name { get; set; }

        [Required]
        [Display(Name = "Apellido Paterno * ")]
        public string PaternalLastName { get; set; }

        [Required]
        [Display(Name = "Apellido Materno * ")]
        public string MaternalLastName { get; set; }

        [Required]
        [StringLength(8)]
        [Display(Name = "DNI * ")]
        public string DNI { get; set; }

        [Required]
        [Display(Name = "Sexo * ")]
        public string Sex { get; set; }

        [Required]
        [Display(Name = "Fecha de nacimiento * ")]
        public string BirthDate { get; set; }

        [Required]
        [Display(Name = "Estado Civil * ")]
        public string MaritalStatus { get; set; }

        [Display(Name = "Dirección * ")]
        public string Address { get; set; }

        [Phone]
        [Display(Name = "Teléfono 1")]
        public string Phone1 { get; set; }

        [Phone]
        [Display(Name = "Teléfono 2")]
        public string Phone2 { get; set; }

        [EmailAddress]
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; }

        [Display(Name = "Departamento")]
        public int BirthDepartmentId { get; set; }

        [Display(Name = "Provincia")]
        public int BirthProvinceId { get; set; }

        [Display(Name = "Distrito")]
        public int BirthDistrictId { get; set; }

        [Display(Name = "Departamento")]
        public int DepartmentId { get; set; }

        [Display(Name = "Provincia")]
        public int ProvinceId { get; set; }

        [Display(Name = "Distrito")]
        public int DistrictId { get; set; }

        [Display(Name = "¿Se encuentra trabajando actualmente?")]
        public bool WorkingCurrently { get; set; }

        [Display(Name = "Ocupación")]
        public string Occupation { get; set; }

        [Display(Name = "Condición laboral")]
        public string EmploymentStatus { get; set; }

        [Display(Name = "Intitución o Empresa")]
        public string Business { get; set; }
        public int Representative { get; set; }

        [Display(Name = "Nombre completo")]
        public string FatherName { get; set; }

        [Display(Name = "Ocupación")]
        public string FatherOccupation { get; set; }

        [Display(Name = "Centro laboral")]
        public string FatherBusiness { get; set; }

        [Display(Name = "Teléfono")]
        public string FatherPhone { get; set; }

        [Display(Name = "Correo electrónico")]
        public string FatherEmail { get; set; }

        [Display(Name = "Nombre completo")]
        public string MotherName { get; set; }

        [Display(Name = "Ocupación")]
        public string MotherOccupation { get; set; }

        [Display(Name = "Centro laboral")]
        public string MotherBusiness { get; set; }

        [Display(Name = "Teléfono")]
        public string MotherPhone { get; set; }

        [Display(Name = "Correo electrónico")]
        public string MotherEmail { get; set; }

        [Display(Name = "Relación")]
        public string RepresentativeRelation { get; set; }

        [Display(Name = "Nombre completo")]
        public string RepresentativeName { get; set; }

        [Display(Name = "Ocupación")]
        public string RepresentativeOccupation { get; set; }

        [Display(Name = "Centro laboral")]
        public string RepresentativeBusiness { get; set; }

        [Display(Name = "Teléfono")]
        public string RepresentativePhone { get; set; }

        [Display(Name = "Correo electrónico")]
        public string RepresentativeEmail { get; set; }

        [Display(Name = "Carrera a postular")]
        public string SecondaryEducationName { get; set; }

        [Display(Name = "Dirección")]
        public string SecondaryEducationAddress { get; set; }

        [Display(Name = "Departamento")]
        public int SecondaryEducationDepartmentId { get; set; }

        [Display(Name = "Provincia")]
        public int SecondaryEducationProvinceId { get; set; }

        [Display(Name = "Distrito")]
        public int SecondaryEducationDistrictId { get; set; }

        [Display(Name = "Promoción")]
        public int SecondaryEducationYear { get; set; }

        [Display(Name = "Tipo de educación")]
        public int SecondaryEducationType { get; set; }
        public string SecondaryEducationTypeOther { get; set; }

        [Display(Name = "Estudios concluidos")]
        public int SecondaryEducationFinished { get; set; }
        public string SecondaryEducationFinishedOther { get; set; }

        [Display(Name = "Escuela a postular")]
        public int CareerId { get; set; }

        [Display(Name = "Tipo de postulación")]
        public int PostulationTypeId { get; set; }
    }
}
