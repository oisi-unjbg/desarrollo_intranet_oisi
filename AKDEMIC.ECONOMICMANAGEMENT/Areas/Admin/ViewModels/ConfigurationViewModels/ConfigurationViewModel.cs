using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Helpers;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.ConfigurationViewModels
{
    public class ConfigurationViewModel
    {
        [Display(Name = "Código de la entidad en el batch")]
        public string EntityCode { get; set; }

        [Display(Name = "Permitir pagos parciales")]
        public bool HasPartialPayment { get; set; }

        [Display(Name = "Asignar Tramites a Conceptos")]
        public bool ConceptToDocumentaryProcedure { get; set; }

        [Display(Name = "Permitir la edición de boletas de una caja abierta")]
        public bool CanEditTicket { get; set; }

        [Display(Name = "Permitir el pago conjunto de múltiples deudas")]
        public bool MultiplePayments { get; set; }

        [Display(Name = "Tipo de documento ha usar en ventas internas")]
        public int InterSaleDocumentType { get; set; } = ConstantHelpers.Treasury.DocumentType.INTERNAL_TICKET;

        [Display(Name = "Incluir firma digital en los documentos")]
        public bool IncludeSignature { get; set; }

        [Display(Name = "Adjuntar documento de la firma")]
        public IFormFile SignatureFile { get; set; }

        [Display(Name = "Documento actual")]
        public string SignatureCurrentFile { get; set; }

        [Display(Name = "Validar solo deudas del periodo actual ('Pagos Por Validar')")]
        public bool ValidatePayments { get; set; }

        [Display(Name = "Concepto para pagos por asociar del banco")]
        public string BankFileDummieConcept { get; set; }

        public string EconomicManagementLoginBackgroundImagePath { get; set; }

        [Display(Name = "Imagen de fondo del Login")]
        public IFormFile EconomicManagementLoginBackgroundImage { get; set; }

        [Display(Name = "Título en boleta interna")]
        public string InternalTicketTitle { get; set; }

        [Display(Name = "Título a mostrar en la impresión de Ticket")]
        public string TicketHeader { get; set; }

        [Display(Name = "Tamaño de letra a usar en el Ticket")]
        public decimal TicketFontSize { get; set; }

        [Display(Name = "Permitir la selección de centro de costo en la venta")]
        public bool AllowDependencySelection { get; set; }
    }
}
