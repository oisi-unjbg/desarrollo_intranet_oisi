using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.UserInternalProcedureViewModels
{
    public class UserInternalProcedureViewModel
    {
        public Guid Id { get; set; }
        public Guid DependencyId { get; set; }
        public Guid InternalProcedureId { get; set; }
        public string UserId { get; set; }
        public int? Tab { get; set; }
        public int DurationInternalProcedure { get; set; }
        public bool DocumentReceptionVirtual { get; set; }
        public int IncreasedDuration { get; set; }
        public string Observation { get; set; }
        public int Page { get; set; }
        public bool IsExternal { get; set; }
        [Required]
        public int Status { get; set; } = 1;
        public DateTime CreatedAt { get; set; }
        public bool CanAccept { get; set; }

        public DependencyViewModel DependencyViewModel { get; set; }
        public InternalProcedureViewModel InternalProcedureViewModel { get; set; }
        public UserViewModel UserViewModel { get; set; }

        public Dictionary<string, int> InternalProcedurePriorityIndices { get; set; }
        public Dictionary<string, string> InternalProcedurePriorityValues { get; set; }
        public Dictionary<string, int> UserInternalProcedureStatusIndices { get; set; }
        public Dictionary<string, string> UserInternalProcedureStatusValues { get; set; }
        public Dictionary<string, string> UserInternalProcedureTypeAnswerValues { get; set; }

        public IFormFile FinishFile { get; set; }
        public string FinishFileUrl { get; set; }

        public Dictionary<string, int> UserInternalProcedureByDepedencies { get; set; }

        public int DocumentaryPendiing { get; set; }
        //despachados en la tabla es pendientes
        public int DocumentaryDerived { get; set; }
        //
        //archivados
        public int DocumentaryArchived { get; set; }
        public Guid FolderId { get; set; }
        //finalizados
        public int DocumentaryFinalized { get; set; }
        //Vencidos
        public int DocumentaryPass { get; set; }
        public int DocumentaryTotality { get; set; }
    }
}
