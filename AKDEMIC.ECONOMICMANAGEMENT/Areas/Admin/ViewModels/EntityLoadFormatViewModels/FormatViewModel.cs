using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.EntityLoadFormatViewModels
{
    public class FormatViewModel
    {
        public byte DocumentType { get; set; } = 1;

        public Guid Id { get; set; }
        [Display(Name = "Nombre del formato batch")]
        public string Description { get; set; }

        [Display(Name = "Código de entidad", Prompt = "Posición inicial")]
        public int? EntityCodeStartIndex { get; set; }
        [Display(Prompt = "Longitud")]
        public int? EntityCodeLength { get; set; }

        [Display(Name = "Dato a usar como código identificador del alumno")]
        public byte UserIdentifier { get; set; }

        [Display(Name = "Código de alumno", Prompt = "Posición inicial")]
        public int UserNameStartIndex { get; set; }
        [Display(Prompt = "Longitud")]
        public int UserNameLength { get; set; }


        [Display(Name = "Código de secuencia", Prompt = "Posición inicial")]
        public int SecuenceCodeStartIndex { get; set; }
        [Display(Prompt = "Longitud")]
        public int SecuenceCodeLength { get; set; }

        [Display(Name = "Código bancario del concepto", Prompt = "Posición inicial")]
        public int? ConceptBankCodeStartIndex { get; set; }
        [Display(Prompt = "Longitud")]
        public int? ConceptBankCodeLength { get; set; }

        [Display(Name = "¿El monto está separado en dos campos?")]
        public bool IsAmountSeparated { get; set; }
        [Display(Name = "Monto total", Prompt = "Posición inicial")]
        public int TotalAmountStartIndex { get; set; }
        [Display(Prompt = "Longitud")]
        public int TotalAmountLength { get; set; }
        [Display(Name = "Monto total - parte entera", Prompt = "Posición inicial")]
        public int IntegerPartAmountStartIndex { get; set; }
        [Display(Prompt = "Longitud")]
        public int IntegerPartAmountLength { get; set; }
        [Display(Name = "Monto total - parte decimal", Prompt = "Posición inicial")]
        public int DecimalPartAmountStartIndex { get; set; }
        [Display(Prompt = "Longitud")]
        public int DecimalPartAmountLength { get; set; }

        [Display(Name = "Fecha de la transacción", Prompt = "Posición inicial")]
        public int DateStartIndex { get; set; }
        [Display(Prompt = "Longitud")]
        public int DateLength { get; set; }
        [Display(Name = "Hora de la transacción", Prompt = "Posición inicial")]
        public int TimeStartIndex { get; set; }
        [Display(Prompt = "Longitud")]
        public int TimeLength { get; set; }

        [Display(Name = "Código de cajero", Prompt = "Posición inicial")]
        public int? CashierCodeStartIndex { get; set; }
        [Display(Prompt = "Longitud")]
        public int? CashierCodeLength { get; set; }
        [Display(Name = "Código de agente", Prompt = "Posición inicial")]
        public int? AgentCodeStartIndex { get; set; }
        [Display(Prompt = "Longitud")]
        public int? AgentCodeLength { get; set; }
        [Display(Name = "Condición del banco", Prompt = "Posición inicial")]
        public int? BankConditionStartIndex { get; set; }
        [Display(Prompt = "Longitud")]
        public int? BankConditionLength { get; set; }

        [Display(Name = "Nro. documento del cliente", Prompt = "Posición inicial")]
        public int ClientDocumentStartIndex { get; set; }
        [Display(Prompt = "Longitud")]
        public int ClientDocumentLength { get; set; }

        [Display(Name = "Nombre del cliente", Prompt = "Posición inicial")]
        public int ClientNameStartIndex { get; set; }
        [Display(Prompt = "Longitud")]
        public int ClientNameLength { get; set; }

        [Display(Name = "Cuenta corriente relacionada", Prompt = "Posición inicial")]
        public int? CurrentAccountStartIndex { get; set; }
        [Display(Prompt = "Longitud")]
        public int? CurrentAccountLength { get; set; }

        [Display(Name = "Comisión por transacción en banco")]
        public Guid? TransactionConceptId { get; set; }
        [Display(Name = "Comisión por transacción asumida por la institución")]
        public decimal TransactionFee { get; set; }

        [Display(Name = "Formato de Fecha")]
        public string DateStartFormat { get; set; }
    }
}
