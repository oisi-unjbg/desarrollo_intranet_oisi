using System;
using System.Collections.Generic;

namespace AKDEMIC.ADMISSION.ViewModels.PdfViewModels
{
    public class InscriptionReportViewModel
    {
        public string ApplicationTerm { get; set; }
        public Guid Id { get; set; }
        public DateTime RegisterDate { get; set; }
        public string Code { get; set; }
        public string BookRegisterNumber { get; set; }
        public string FolderNumber { get; set; }
        public string FacultyName { get; set; }
        public string CareerName { get; set; }
        public DateTime TestDate { get; set; }
        public string Name { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
        public int Sex { get; set; }
        public int MaritalStatus { get; set; }
        public string MilitarCardNumber { get; set; }
        public DateTime BirthDate { get; set; }
        public string BirthCountryName { get; set; }
        public string BirthDepartmentName { get; set; }
        public string BirthProvinceName { get; set; }
        public string BirthDistrictName { get; set; }
        public string Address { get; set; }
        public string DepartmentName { get; set; }
        public string ProvinceName { get; set; }
        public string DistrictName { get; set; }
        public string PhoneNumber { get; set; }
        public string PhoneNumber2 { get; set; }
        public string SecondaryEducationName { get; set; }
        public int SecondaryEducationType { get; set; }
        public string SecondaryEducationEndsYear { get; set; }
        public string SecondaryEducationDistrictName { get; set; }
        public string SecondaryEducationDepartmentName { get; set; }
        public string SecondaryEducationProvinceName { get; set; }
        public DateTime CurrentDate { get; set; }
        public string ImagePathLogo { get; set; }
        public Guid PostulantType { get; set; }
        public string OME { get; set; }
        public string OMG { get; set; }
        public string IncomeProofNumber { get; set; }
        public DateTime ProofDate { get; set; }
        public List<Tuple<Guid, string>> AdmissionTypes { get; set; }

        public int AdmissionTypesCount { get; set; }
        public int AdmissionTypesMiddlePoint { get; set; }
        public int MaritalStatusCount { get; set; }
        public int MaritalStatusMiddlePoint { get; set; }
        public string DocumentType { get;  set; }
        public string Document { get;  set; }
        public int Age { get; set; }
        public string CivilStatus { get; set; }
        public string Email { get; set; }
        public string Representative { get; set; }
        public string AdmissionType { get; set; }
        public string BroadcastMedium { get;  set; }
    }
}
