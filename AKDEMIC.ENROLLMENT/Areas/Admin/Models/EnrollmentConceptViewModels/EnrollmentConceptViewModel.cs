using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentConceptViewModels
{
    public class EnrollmentConceptViewModel
    {
        [Display(Name = "Seleccione un concepto")]
        public Guid ConceptId { get; set; }

        [Display(Name = "Modalidad de admisión")]
        public Guid? AdmissionTypeId { get; set; }

        [Display(Name = "Seleccione una escuela")]
        public Guid? CareerId { get; set; }

        [Display(Name = "Tipo de matrícula")]
        public byte Type { get; set; }

        [Display(Name = "Condición del estudiante")]
        public byte? Condition { get; set; }

        [Display(Name = "Concepto a reemplazar")]
        public Guid? ConceptToReplaceId { get; set; }
    }
}
