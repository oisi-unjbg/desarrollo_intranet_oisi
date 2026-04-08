using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.UserProcedureDegreeViewModels
{
    public class StudentRequirementDegreeViewModel
    {
        public string StudentFullName { get; set; }
        public Guid StudentId { get; set; }
        public string Career { get; set; }
        public string Email { get; set; }
        public string ProcedureDegree { get; set; }
        public Guid UserProcedureDegreeId { get; set; }
        public List<DegreeRequirementViewModel> DegreeRequirements { get; set; }
    }

    public class DegreeRequirementViewModel
    {
        public Guid Id { get; set; }
        public Guid DegreeRequirementId { get; set; }
        public Guid UserProcedureId { get; set; }
        public IFormFile File { get; set; }
        public string Path { get; set; }
        public string Name { get; set; }
        public string ProcedureName { get; set; }
        public bool Procedure{ get; set; }
    }
}
