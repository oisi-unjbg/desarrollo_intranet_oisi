using AKDEMIC.ENROLLMENT.ViewModels.HomeViewModels;
using AKDEMIC.ENTITIES.Models.Generals;
using System;
using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.Areas.Student.Models
{
    public class EnrollmentViewModel
    {
        public Guid Id { get; set; }
        public Guid CurriculumId { get; set; }
        public string Curriculum { get; set; }
        public string FullName { get; set; }
        public string Document { get; set; }
        public string StudentCode { get; set; }
        public Guid CareerId { get; set; }
        public Guid? AcademicProgramId { get; set; }
        public string Career { get; set; }
        public string Term { get; set; }
        public int AcademicYear { get; set; }
        public decimal WeightedGrade { get; set; } = 15.6M;
        public decimal MaxCredits { get; set; } = 0;
        public bool IsConfirmed { get; set; } = false;
        public bool IsReceived { get; set; } = false;
        public bool WereProceduresPaid { get; set; } = false;

        public string Base64Img { get; set; }
        public string Address { get; set; }
        public List<CourseViewModel> AvailableCourses { get; set; }
        public List<GroupViewModel> Groups { get; set; }
        public string UserId { get; set; }

        public string ErrorMessage { get; set; }
        //home
        //public BeginningAnnouncement BeginningAnnouncement { get; set; }
        public List<BeginningAnnouncement> BeginningAnnouncements { get; set; }
        public UserAnnouncement UserAnnouncement { get; set; }
        public ProfileViewModel Profile { get; set; }
        public bool HasDirectedCourses { get; set; }
        public bool AllowEnrollmentReset { get; set; }
        public bool NoEnrollmentPayments { get; set; }
    }

    public class UpdateinformationViewModel
    {
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }

    }

    public class CourseViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public decimal Credits { get; set; }
        public int Time { get; set; }
        public int AcademicYear { get; set; }
        public bool IsElective { get; set; } = false;
        public bool HasSections { get; set; } = false;
        public bool IsSelected { get; set; } = false;
        public string AcademicProgram { get; set; } = "00";
        public string Curriculum { get; set; }
    }

    public class GroupViewModel
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public int Vacancies { get; set; }
        public bool Active { get; set; }
        public Guid AcademicYearId { get; set; }
    }

    public class EnrollmentErrowViewModel
    {
        public ProfileViewModel Profile { get; set; }
        //public BeginningAnnouncement BeginningAnnouncement { get; set; }
        public List<BeginningAnnouncement> BeginningAnnouncements { get; set; }

        public UserAnnouncement UserAnnouncement { get; set; }
        public string Message { get; set; }
        public string Time { get; set; }
        public bool HasPendingPayments { get; set; } = false;
        public string FullName { get; set; }
        public string StudentCode { get; set; }
    }
}
