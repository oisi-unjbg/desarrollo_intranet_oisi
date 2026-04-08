using System;

namespace AKDEMIC.ADMISSION.Areas.Admission.ViewModels.ResultsViewModels
{
    public class ResultsViewModel
    {
        //public string Name { get; set; }

        public bool WasPublished { get; set; }
    }
    public class PostulantResultViewModel
    {
        //datos generales
        public string Name { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
        public string Document { get; set; }
        public string DocumentType { get; set; }
        public string NationalityCountry { get; set; }
        public string Sex { get; set; }
        public string BirthDate { get; set; }
        public string MaritalStatus { get; set; }
        public string Phone1 { get; set; }
        public string Email { get; set; }
        public string FullName => $"{(string.IsNullOrEmpty(PaternalSurname) ? "" : $"{PaternalSurname} ")}{(string.IsNullOrEmpty(MaternalSurname) ? "" : $"{MaternalSurname}")}, {(string.IsNullOrEmpty(Name) ? "" : $"{Name}")}";
        public string Image { get; set; }


        //postulacion
        public string AdmissionType { get; set; }
        public string ApplicationTerm { get; set; }
        public string Career { get; set; }
        public string AdmissionState { get; set; } //0 Pendiente , 1 Admitido , 2 No admitido
        public string PaidAdmission { get; set; }
        public string IsVerified { get; set; }

        //examen
        public string ClassRoom { get; set; }
        public string Campus { get; set; }
        public string AdmissionExamDate { get; set; }

        //resultados
        public bool ShowPaymentOrder { get; set; }
        public bool ShowDeclaration { get; set; }
        public bool ResultPublished { get; set; }
        public decimal FinalScore { get; set; }
        public string OrderMerit { get; set; }
        public string Condition { get; set; }
        public Guid Id { get; set; }
        public bool ShowReinscription { get; set; }
    }
}
