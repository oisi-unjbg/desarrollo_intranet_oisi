using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.CORE.Models.PeruFirma
{
    public class PeruFirmaArguments
    {
        public string SignatureFormat { get; set; }
        public string SignatureLevel { get; set; }
        public string SignaturePackaging { get; set; }
        public string DocumentToSign { get; set; }
        public string CertificateFilter { get; set; }
        public string WebTsa { get; set; }
        public string UserTsa { get; set; }
        public string PasswordTsa { get; set; }
        public string Theme { get; set; }
        public bool VisiblePosition { get; set; }
        public string ContactInfo { get; set; }
        public string SignatureReason { get; set; }
        public bool BachtOperation { get; set; }
        public bool OneByOne { get; set; }
        public int SignatureStyle { get; set; }
        public string ImageToStamp { get; set; }
        public int StampTextSize { get; set; }
        public int StampWordWrap { get; set; }
        public string Role { get; set; }
        public int StampPage { get; set; }
        public int Positionx { get; set; }
        public int Positiony { get; set; }
        public string UploadDocumentSigned { get; set; }
        public string Token { get; set; }
    }
}
