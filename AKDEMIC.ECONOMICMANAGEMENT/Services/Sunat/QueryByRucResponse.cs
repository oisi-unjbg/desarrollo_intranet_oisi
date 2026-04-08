using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.Services.Sunat
{
    public class QueryByRucResponse
    {
        public string Ruc { get; set; }
        public string NaturalOptional { get; set; }
        public string RazSoc { get; set; }
        public string Domicilio { get; set; }
        public string Estado { get; set; }
        public string Condicion { get; set; }
        public Guid? UbigeoId { get; set; }
    }
}
