using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TUTORING.Areas.SupportOfficeUser.ViewModels.AttendedTutoringStudentViewModels
{
    public class AttendedTutoringStudentViewModel
    {
        public string Day { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
        public string Term { get; set; }
        public string Logo { get; set; }
        public string JsPath { get; set; }
        public string Time { get; set; }
        public string Career { get; set; }
        public string AcademicYear { get; set; }
        public DateTime Today { get; set; }
        public List<StudentViewModel> Result { get; set; }

        public AttendedTutoringStudentViewModel()
        {
            Result = new List<StudentViewModel> { };
        }
    }

    public class StudentViewModel
    {
        public Guid Id { get; set; }
        public Guid SessionId { get; set; }
        public Guid StudentId { get; set; }
        public string NameStudent { get; set; }
        public int CurrentAcademicYear { get; set; }
        public string Dni { get; set; }
        public string UserName { get; set; }
        public string Campus { get; set; }
        public string Career { get; set; }
        public string AdmissionTerm { get; set; }
        public string Session { get; set; }
        public string location { get; set; }
        public string TutorName { get; set; }
        public string DateTime { get; set; }

    }
}
