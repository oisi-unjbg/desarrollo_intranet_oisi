using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Services.ElectronicIssuance.Models
{
    public class CreditNote
    {
        public Customer Customer { get; set; }
        public string Serie { get; set; }
        public int Number { get; set; }
        public string CreditNoteCode { get; set; }
        public string Description { get; set; }
        public string ReferencedDocumentSerie { get; set; }
        public int ReferencedDocumentNumber { get; set; }
        public string ReferencedDocumentType { get; set; }
        public IEnumerable<CreditNoteDetail> Details { get; set; }
    }
}