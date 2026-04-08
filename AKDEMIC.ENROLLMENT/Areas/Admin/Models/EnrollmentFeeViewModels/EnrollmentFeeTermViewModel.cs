using System.ComponentModel.DataAnnotations;
using System;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentFeeViewModels
{
    public class EnrollmentFeeTermViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Escala del Estudiante")]
        public Guid StudentScaleId { get; set; }

        [Display(Name = "Escuela Profesional")]
        public Guid CareerId { get; set; }

        [Display(Name = "Periodo Académico")]
        public Guid TermId { get; set; }

        [Display(Name = "Concepto")]
        public Guid ConceptId { get; set; }

        [Display(Name = "Sede")]
        public Guid CampusId { get; set; }

        [Display(Name = "Monto Total")]
        public decimal Total { get; set; }

        [Display(Name = "Costo por Crédito (casos especiales)")]
        public decimal CreditCost { get; set; }

        [Display(Name = "Concepto Costo por Crédito")]
        public Guid CreditCostConceptId { get; set; }
    }
}
