using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Spreadsheet;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.ViewModels.FamilyReport
{
    public class FamilyDetails
    {
        public string User { get; set; }
        public string UserId { get; set; }
        public byte? CivilStatus { get; set; }

        //Casado
        public string SpouseBirthDate { get; set; }
        public string SpouseEmail { get; set; }
        public string SpouseLeDni { get; set; }
        public string SpouseMaternalName { get; set; }
        public string SpouseName { get; set; }
        public string SpouseOcupation { get; set; }
        public string SpousePaternalName { get; set; }
        public string SpousePhoneNumber { get; set; }
        public string SpouseWorkPlace { get; set; }
        public string MarriageCertificateNumber { get; set; }
        public string MarriageDate { get; set; }

        public string BeneficiaryStatementFile { get; set; }
        public string BeneficiaryStatementDescription { get; set; }

        //Hijos
        public List<FamilyInformation> FamilyInformations { get; set; }
    }

    public class FamilyInformation
    {
        public string Name { get; set; }
        public string PaternalName { get; set; }
        public string MaternalName { get; set; }
        public string SexText { get; set; }
        public string RelationshipText { get; set; }
        public string BirthDate { get; set; }
        public bool HasDiscapacity { get; set; }
        public bool IsAlive { get; set; }
        public string DniOtherDoc { get; set; }
    }
}
