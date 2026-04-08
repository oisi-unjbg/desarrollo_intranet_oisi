using AKDEMIC.CORE.Overrides;
using AKDEMIC.ENROLLMENT.Helpers;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admission.Models.PostulantViewModels
{
    public class InscriptionViewModel
    {
        [Display(Name = "Periodo de Admisión")]
        public string ApplicationTerm { get; set; }

        public Guid Id { get; set; }

        /* STEP 1: GENERAL */

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombres * ")]
        public string Name { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Apellido Paterno * ")]
        public string PaternalLastName { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Apellido Materno * ")]
        public string MaternalLastName { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [StringLength(8)]
        [Display(Name = "DNI * ")]
        public string DNI { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Sexo * ")]
        public int Sex { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fecha de nacimiento * ")]
        public string BirthDate { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Edad * ")]
        public int Age { get; set; }
        
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(1, 4, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.NOT_VALID)]
        [Display(Name = "Estado Civil * ")]
        public int MaritalStatus { get; set; }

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
        public Guid? BirthDepartmentId { get; set; }

        [Display(Name = "Provincia")]
        public Guid? BirthProvinceId { get; set; }

        [Display(Name = "Distrito")]
        public Guid? BirthDistrictId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(0, int.MaxValue, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.NOT_VALID)]
        [Display(Name = "N° de Hijos *")]
        public int Childrens { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Procedencia *")]
        public string NationalityCountryCode { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "País *")]
        public String BirthCountryCode { get; set; }

        /* STEP 2: FAMILY AND OCUPATIONAL INFORMATION */

        [Display(Name = "Departamento *")]
        public Guid DepartmentId { get; set; }

        [Display(Name = "Provincia *")]
        public Guid ProvinceId { get; set; }

        [Display(Name = "Distrito *")]
        public Guid DistrictId { get; set; }

        [Display(Name = "¿Se encuentra trabajando actualmente?")]
        public bool WorkingCurrently { get; set; }

        [Display(Name = "Ocupación")]
        public string Occupation { get; set; }

        [Display(Name = "Condición laboral")]
        public string EmploymentStatus { get; set; }

        [Display(Name = "Intitución o Empresa")]
        public string Business { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(1, 4, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.NOT_VALID)]
        [Display(Name = "Apoderado *")]
        public int Representative { get; set; }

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

        /* STEP 3: EDUCATIONAL INFORMATION */

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre de Institución *")]
        public string SecondaryEducationName { get; set; }

        [Display(Name = "Dirección")]
        public string SecondaryEducationAddress { get; set; }

        [Display(Name = "Departamento")]
        public Guid? SecondaryEducationDepartmentId { get; set; }

        [Display(Name = "Provincia")]
        public Guid? SecondaryEducationProvinceId { get; set; }

        [Display(Name = "Distrito")]
        public Guid? SecondaryEducationDistrictId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Periodo de Estudio *")]
        public string SecondaryEducationStarts { get; set; }

        [Display(Name = "Periodo de Estudio *")]
        public string SecondaryEducationEnds { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(1, 4, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.NOT_VALID)]
        [Display(Name = "Tipo de educación *")]
        public int SecondaryEducationType { get; set; }

        public string SecondaryEducationTypeOther { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(1, 3, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.NOT_VALID)]
        [Display(Name = "Estudios concluidos")]
        public int SecondaryEducationFinished { get; set; }

        public string SecondaryEducationFinishedOther { get; set; }
        
        public bool HasOtherSuperiorEducation { get; set; }

        [Display(Name = "Institución Educativa")]
        public string SuperiorEducationInstitution1 { get; set; }

        public bool SuperiorEducationFinished1 { get; set; }

        [Display(Name = "Periodo de Estudio")]
        public string SuperiorEducationStarts1 { get; set; }

        [Display(Name = "Periodo de Estudio")]
        public string SuperiorEducationEnds1 { get; set; }

        [Display(Name = "Estudios Realizados")]
        public string SuperiorEducationCareer1 { get; set; }

        [Display(Name = "Grado Obtenido")]
        public string SuperiorEducationObtainedDegree1 { get; set; }
        
        public bool HasTwoSuperiorEducations { get; set; }

        [Display(Name = "Institución Educativa")]
        public string SuperiorEducationInstitution2 { get; set; }

        public bool SuperiorEducationFinished2 { get; set; }

        [Display(Name = "Periodo de Estudio")]
        public string SuperiorEducationStarts2 { get; set; }

        [Display(Name = "Periodo de Estudio")]
        public string SuperiorEducationEnds2 { get; set; }

        [Display(Name = "Estudios Realizados")]
        public string SuperiorEducationCareer2 { get; set; }

        [Display(Name = "Grado Obtenido")]
        public string SuperiorEducationObtainedDegree2 { get; set; }

        [DataType(DataType.Upload)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.IMAGES, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        [Display(Name = "Foto", Prompt = "Foto")]
        public IFormFile Picture { get; set; }

        public string PictureUrl { get; set; }

        /* STEP 4: POSTULATION DATA */

        [Display(Name = "Sede a postular")]
        public Guid CampusId { get; set; }

        [Display(Name = "Escuela a postular")]
        public Guid CareerId { get; set; } // Campus x Career Id


        [Display(Name = "Programa académico")]
        public Guid AcademicProgramId { get; set; }

        [Display(Name = "Tipo de postulación")]
        public Guid PostulationTypeId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(1, 4, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.NOT_VALID)]
        [Display(Name = "Medio de difusión por el cual te enteraste *")]
        public int BroadcastMedium { get; set; }

        public string BroadcastMediumOther { get; set; }
    }
}
