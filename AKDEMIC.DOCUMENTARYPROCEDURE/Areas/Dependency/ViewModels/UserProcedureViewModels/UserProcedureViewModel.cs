using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.UserProcedureViewModels
{
    public class UserProcedureViewModel
    {
        public Guid Id { get; set; }
        public bool HasDependency { get; set; }
        public Guid? DependencyId { get; set; }
        public Guid? PaymentId { get; set; }
        public Guid ProcedureId { get; set; }
        public Guid UserDependencyId { get; set; }
        public Guid? TermId { get; set; }
        public string UserId { get; set; }
        public string UrlImage { get; set; }
        public bool HasPicture { get; set; }
        public Guid? FirstDependencyId { get; set; }
        public Guid? LastDependencyId { get; set; }
        public Guid? Next { get; set; }
        public Guid? Previous { get; set; }

        [MaxLength(8)]
        [RegularExpression("[^0-9]")]
        public string DNI { get; set; }

        [Required]
        public int Status { get; set; } = 1;
        public string Comment { get; set; }
        public string Observation { get; set; }

        public int GeneratedId { get; set; }

        public int ProcedurePending { get; set; }
        public int ProcedurePass { get; set; }
        public int CompletedProcedures { get; set; }

        public string LastTaskDescription { get; set; }
        public ProcedureTaskViewModel ProcedureTask { get; set; }
        public DependencyViewModel DependencyViewModel { get; set; }
        public List<RequirementViewModel> RequirementViewModel { get; set; }
        public DependencyViewModel FirstDependencyViewModel { get; set; }
        public DependencyViewModel LastDependencyViewModel { get; set; }
        public PaymentViewModel PaymentViewModel { get; set; }
        public ProcedureViewModel ProcedureViewModel { get; set; }
        public TermViewModel TermViewModel { get; set; }
        public UITViewModel UITViewModel { get; set; }
        public UserViewModel UserViewModel { get; set; }
        public UserProcedureDerivationViewModel UserProcedureDerivationViewModel { get; set; }
        public Dictionary<string, int> ProcedureStaticTypeIndices { get; set; }
        public Dictionary<string, int> UserProcedureStatusIndices { get; set; }
        public Dictionary<string, string> UserProcedureStatusValues { get; set; }
        public Dictionary<string, int> UserProcedureObservationStatusIndices { get; set; }
        public Dictionary<string, string> UserProcedureObservationStatusValues { get; set; }

        public bool TaskBachelor { get; set; }
        public bool TaskJobTitle { get; set; }
    }

    public class ProcedureTaskViewModel
    {
        public string Career { get; set; }
        public string Faculty { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string HtmlContent { get; set; }
        public string AdmissionTerm { get; set; }
        public Guid? RecordHistoryId { get; set; }
        public byte? RecordHistoryType { get; set; }
    }
    public class RequirementViewModel
    {
        public Guid Id { get; set; }
        public string RequirementCode { get; set; }
        public string RequirementName { get; set; }
        public string FileName { get; set; }
        public string Path { get; set; }
        public string Size { get; set; }
        public string Status { get; set; }
        public string Dependency { get; set; }
        public int Type { get; set; }
        public string Title { get; set; }
    }
}
